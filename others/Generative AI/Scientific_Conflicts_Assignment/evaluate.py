import argparse
import csv
import json
from pathlib import Path
from main import STRATEGIES

ROOT = Path(__file__).resolve().parent


def ask(question, choices):
    while True:
        answer = input(question).strip().lower()
        if answer in choices:
            return answer
        print('Choose one of:', ', '.join(choices))


def evaluate(gold, prediction, strategy):
    print('\n' + '=' * 60, '\n', gold['pair_id'], strategy)
    print('GOLD LABEL:\n' + json.dumps(gold, ensure_ascii=False, indent=2))
    print('MODEL OUTPUT:\n' + json.dumps(prediction, ensure_ascii=False, indent=2))

    if 'invalid_json' in prediction:
        correct_type = 'no'
        correct_claim = 'no'
        score = 1
        reason = 'Model failed to return valid required JSON. ' + input('Additional observation: ')
    else:
        correct_type = 'yes' if prediction['conflict_type'] == gold['conflict_type'] else 'no'
        print('Conflict type exact match:', correct_type)
        correct_claim = ask('Actual point of disagreement correct? (yes/no): ', ('yes', 'no'))
        score = int(ask('Explanation score (1–5): ', ('1', '2', '3', '4', '5')))
        reason = input('Reason for score / what was missing or mistaken: ').strip()
        while not reason:
            reason = input('Please record a reason: ').strip()

    return {
        'pair_id': gold['pair_id'],
        'strategy': strategy,
        'type_correct': correct_type,
        'claim_correct': correct_claim,
        'explanation_score': score,
        'reason': reason
    }


def save_evaluation(rows, folder):
    with (folder / 'evaluation.csv').open('w', encoding='utf-8', newline='') as file:
        writer = csv.DictWriter(file, fieldnames=list(rows[0]))
        writer.writeheader()
        writer.writerows(rows)

    lines = [
        '| Pair | Strategy | Type correct? | Claim correct? | Explanation /5 |',
        '|---|---|---|---|---|'
    ]
    for row in rows:
        lines.append('| {pair_id} | {strategy} | {type_correct} | {claim_correct} | {explanation_score} |'.format(**row))
    lines.extend(['', '### Notes from manual evaluation', ''])
    for row in rows:
        lines.append(f'- {row["pair_id"]}, {row["strategy"]}: {row["reason"]}')
    (folder / 'evaluation_table.md').write_text('\n'.join(lines) + '\n', encoding='utf-8')


def main():
    parser = argparse.ArgumentParser(description='Compare the model answers with the gold labels.')
    parser.add_argument('--results', type=Path, default=ROOT / 'results')
    args = parser.parse_args()
    rows = []
    for i in range(1, 4):
        gold = json.loads((ROOT / 'gold_labels' / f'pair{i}.json').read_text(encoding='utf-8'))
        for strategy in STRATEGIES:
            path = args.results / f'pair{i}_{strategy}.json'
            raw = path.with_suffix('.raw.txt')
            if path.exists():
                prediction = json.loads(path.read_text(encoding='utf-8'))
            elif raw.exists():
                prediction = {'invalid_json': raw.read_text(encoding='utf-8')}
            else:
                raise SystemExit('Run main.py before evaluating.')
            rows.append(evaluate(gold, prediction, strategy))
    save_evaluation(rows, args.results)
    print('Saved evaluation.csv and evaluation_table.md. Use these in the report.')


if __name__ == '__main__':
    main()
