# Detecting Scientific Conflicts with Prompting

Engineering with Generative AI – Assignment 1

This project tests whether an LLM can find a scientific disagreement between two papers. I used three pairs and compared zero-shot prompting with structured prompting. Both prompts received the same source texts. The model did not receive the gold labels.

## Run the program

I used Python 3.12 and Google Gemini (`gemini-3.1-flash-lite`). No extra Python packages are needed. Python 3.10 or later should work.

The included results are from the experiment on 6 December 2026. The pair IDs have already been set to `mazari-pair1`, `mazari-pair2` and `mazari-pair3`. To check the files:

```powershell
python prepare.py --lastname mazari
```

To repeat the experiment, create a Gemini API key in [Google AI Studio](https://aistudio.google.com/apikey). Set the key in the same PowerShell window where you run the program:

```powershell
$env:OPENAI_API_KEY = Read-Host "Enter Gemini API key" -MaskInput
```

`-MaskInput` needs PowerShell 7 or later. For Windows PowerShell 5.1, use this instead:

```powershell
$secret = Read-Host "Enter Gemini API key" -AsSecureString
$env:OPENAI_API_KEY = [System.Net.NetworkCredential]::new('', $secret).Password
```

Run the experiment in a new results folder so the original six answers are kept:

```powershell
python main.py --model gemini-3.1-flash-lite --base-url https://generativelanguage.googleapis.com/v1beta/openai/ --results results_new --resume
```

The program uses temperature 0 and requests JSON answers. It saves the original text, parsed JSON and model details for each request. If the API stops responding, the program retries. Running the same command with `--resume` skips completed requests if the model, inputs and prompts match.

Other OpenAI-compatible endpoints and model IDs can be supplied using `--base-url` and `--model`. The selected model must support the requested JSON response format. New answers may differ from the saved ones.

## Evaluate the answers

```powershell
python evaluate.py --results results_new
```

The program checks the conflict type against the reference answer. The claim and explanation are scored manually. The explanation score ranges from 1 (wrong) to 5 (as good as the reference). The scores and reasons are saved in `evaluation.csv` and `evaluation_table.md`.

## Results from the first experiment

| Strategy | Conflict type | Claim | Mean explanation score |
|---|---:|---:|---:|
| Zero-shot | 1/3 | 3/3 | 4.67/5 |
| Structured | 2/3 | 3/3 | 4.67/5 |

Structured prompting classified the third pair correctly, but neither strategy matched the reference category for the second pair. With only three pairs, these results are not enough to conclude that one method is always better.

## Project files

- `papers/`: the six PDFs and paper links.
- `inputs/`: five abstracts and the opening paragraphs of Ranehill et al. (2015), which has no separate abstract.
- `gold_labels/`: reference answers with evidence from the papers.
- `prompts/`: the exact instructions used in the experiment.
- `prepare.py`: checks the files and sets the pair IDs.
- `main.py`: sends the requests and saves the answers.
- `evaluate.py`: compares answers and records the scores.
- `results/`: original experiment answers and evaluation.
- `Assignment_1_Report.pdf`: two-page report.

Run the software tests without an API key:

```powershell
python -m unittest discover -s tests -v
```

## AI use and notes

ChatGPT assisted with preparing the reports, prompts, debugging code, evaluation and report writing. I supplied the papers, reviewed the labels, ran the experiment and entered the scores. Gemini produced the six model answers. 

