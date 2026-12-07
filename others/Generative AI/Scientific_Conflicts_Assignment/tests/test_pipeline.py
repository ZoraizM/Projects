import json
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

import main


class PipelineTests(unittest.TestCase):
    def test_validate(self):
        with self.assertRaises(ValueError):
            main.validate({'conflict_type': 'bad'})

    def test_six_calls_and_saved_json(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            (root / 'inputs').mkdir()
            (root / 'prompts').mkdir()
            for i in range(1, 4):
                pair = {
                    'pair_id': f'test-pair{i}',
                    'paper_a': {'title': 'A', 'source_section': 'abstract', 'text': 'Synthetic input A'},
                    'paper_b': {'title': 'B', 'source_section': 'abstract', 'text': 'Synthetic input B'}
                }
                main.write_json(root / 'inputs' / f'pair{i}.json', pair)
            for path in (main.ROOT / 'prompts').glob('*.txt'):
                (root / 'prompts' / path.name).write_text(path.read_text(encoding='utf-8'), encoding='utf-8')

            response = json.dumps({
                'conflicting_claim': 'Synthetic test claim',
                'conflict_type': 'replication_failure',
                'explanation': 'Synthetic test answer. No scientific result.'
            })
            with patch.object(main, 'ROOT', root), patch.object(main, 'call_llm', return_value=(response, 'mock-model')) as api:
                main.run('mock-model', 'http://test.invalid', '', root / 'results')
                self.assertEqual(api.call_count, 6)
                for i in range(1, 4):
                    for strategy in main.STRATEGIES:
                        self.assertTrue((root / 'results' / f'pair{i}_{strategy}.json').exists())
                        self.assertTrue((root / 'results' / f'pair{i}_{strategy}.meta.json').exists())
                for call in api.call_args_list:
                    self.assertIn('Synthetic input A', call.args[0])
                    self.assertIn('Synthetic input B', call.args[0])
                    self.assertNotIn('gold_labels', call.args[0])
                main.run('mock-model', 'http://test.invalid', '', root / 'results', resume=True)
                self.assertEqual(api.call_count, 6)


if __name__ == '__main__':
    unittest.main()
