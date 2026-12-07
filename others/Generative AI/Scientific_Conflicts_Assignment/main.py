import argparse
import hashlib
import json
import os
import time
from datetime import datetime, timezone
from pathlib import Path
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen

ROOT = Path(__file__).resolve().parent
STRATEGIES = ('zero_shot', 'structured')
CATEGORIES = {
    'contradictory_results', 'methodological_disagreement',
    'replication_failure', 'definition_scope_mismatch',
    'effect_size_disagreement', 'outdated_information'
}
FIELDS = {'conflicting_claim', 'conflict_type', 'explanation'}


def read_json(path):
    return json.loads(path.read_text(encoding='utf-8'))


def write_json(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n',
                    encoding='utf-8')


def make_prompt(pair, strategy):
    instruction = (ROOT / 'prompts' / f'{strategy}.txt').read_text(encoding='utf-8').strip()
    categories = (ROOT / 'prompts/categories.txt').read_text(encoding='utf-8').strip()
    parts = [instruction, categories]

    for letter, key in [('A', 'paper_a'), ('B', 'paper_b')]:
        paper = pair[key]
        parts.append(f'Paper {letter}\nTitle: {paper["title"]}\n'
                     f'Source: {paper["source_section"]}\n{paper["text"]}')
    return '\n\n'.join(parts)


def validate(answer):
    if not isinstance(answer, dict) or set(answer) != FIELDS:
        raise ValueError('Expected exactly the three specified JSON fields.')
    for value in answer.values():
        if not isinstance(value, str) or not value.strip():
            raise ValueError('All fields must be nonempty strings.')
    if answer['conflict_type'] not in CATEGORIES:
        raise ValueError('Unknown conflict category.')
    return answer


def call_llm(prompt, model, base_url, key):
    payload = {
        'model': model,
        'messages': [{'role': 'user', 'content': prompt}],
        'temperature': 0,
        'response_format': {'type': 'json_object'}
    }
    headers = {'Content-Type': 'application/json'}
    if key:
        headers['Authorization'] = 'Bearer ' + key

    request = Request(base_url.rstrip('/') + '/chat/completions',
                      data=json.dumps(payload).encode('utf-8'),
                      headers=headers, method='POST')

    for attempt in range(6):
        delay = min(60, 5 * 2 ** attempt)
        try:
            with urlopen(request, timeout=180) as response:
                data = json.load(response)
            break
        except HTTPError as error:
            detail = error.read().decode(errors='replace')
            if error.code not in (429, 500, 502, 503, 504) or attempt == 5:
                raise RuntimeError(f'API error {error.code}: {detail}') from error
            try:
                delay = max(delay, min(120, int(error.headers.get('Retry-After', '0'))))
            except (TypeError, ValueError, AttributeError):
                pass
            print(f'API temporarily unavailable ({error.code}). Retrying in {delay} seconds.', flush=True)
        except (TimeoutError, URLError) as error:
            if attempt == 5:
                raise
            print(f'Connection error. Retrying in {delay} seconds.', flush=True)
        time.sleep(delay)

    content = data['choices'][0]['message']['content']
    return content, data.get('model', model)


def save_answer(raw, path):
    try:
        answer = validate(json.loads(raw))
    except (ValueError, TypeError) as error:
        if path.exists():
            path.unlink()
        print('Invalid model output; see raw file:', error)
    else:
        write_json(path, answer)


def run(model, base_url, key, results_dir, resume=False):
    pairs = [read_json(ROOT / 'inputs' / f'pair{i}.json') for i in range(1, 4)]
    for pair in pairs:
        for paper in ('paper_a', 'paper_b'):
            if not isinstance(pair[paper]['text'], str) or not pair[paper]['text'].strip():
                raise SystemExit('Incomplete inputs. Run prepare.py first.')
        if pair['pair_id'].startswith('lastname-'):
            raise SystemExit('Set your actual surname with prepare.py first.')

    results_dir.mkdir(parents=True, exist_ok=True)
    for i, pair in enumerate(pairs, 1):
        for strategy in STRATEGIES:
            prefix = f'pair{i}_{strategy}'
            prompt = make_prompt(pair, strategy)
            raw_path = results_dir / f'{prefix}.raw.txt'
            meta_path = results_dir / f'{prefix}.meta.json'
            answer_path = results_dir / f'{prefix}.json'
            input_text = json.dumps(pair, sort_keys=True, ensure_ascii=False)
            metadata = {
                'pair_id': pair['pair_id'],
                'strategy': strategy,
                'model_requested': model,
                'temperature': 0,
                'input_sha256': hashlib.sha256(input_text.encode()).hexdigest(),
                'prompt_sha256': hashlib.sha256(prompt.encode()).hexdigest()
            }

            if resume and raw_path.exists() and meta_path.exists():
                try:
                    old = read_json(meta_path)
                    raw = raw_path.read_text(encoding='utf-8')
                    matches = all(old.get(k) == v for k, v in metadata.items())
                except (OSError, ValueError, TypeError, AttributeError):
                    matches = False
                if matches:
                    save_answer(raw, answer_path)
                    print('Skipping completed', prefix, flush=True)
                    continue

            print('Running', prefix, flush=True)
            raw, actual_model = call_llm(prompt, model, base_url, key)
            raw_path.write_text(raw, encoding='utf-8')
            metadata['model_returned'] = actual_model
            metadata['timestamp_utc'] = datetime.now(timezone.utc).isoformat()
            write_json(meta_path, metadata)
            save_answer(raw, answer_path)
    print('Experiment finished. Check results and run evaluate.py.')


def main():
    parser = argparse.ArgumentParser(description='Run the two prompting strategies.')
    parser.add_argument('--model', default=os.getenv('LLM_MODEL'))
    parser.add_argument('--base-url', default=os.getenv('LLM_BASE_URL', 'https://api.openai.com/v1'))
    parser.add_argument('--results', type=Path, default=ROOT / 'results')
    parser.add_argument('--resume', action='store_true', help='Skip completed requests with matching inputs.')
    args = parser.parse_args()

    if not args.model:
        parser.error('Set --model to an available model ID.')
    key = os.getenv('OPENAI_API_KEY', '')
    if ('api.openai.com' in args.base_url or 'generativelanguage.googleapis.com' in args.base_url) and not key:
        parser.error('Set OPENAI_API_KEY in your terminal first.')
    run(args.model, args.base_url, key, args.results, args.resume)


if __name__ == '__main__':
    main()
