using System.Collections.Generic;
using DiscoverHumanBody.Audio;
using DiscoverHumanBody.Core;
using DiscoverHumanBody.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiscoverHumanBody.UI.Screens
{
    public class QuizScreen : AppScreen
    {
        readonly List<QuizQuestion> _questions = new List<QuizQuestion>();
        readonly List<Image> _optionBackgrounds = new List<Image>();
        readonly List<TextMeshProUGUI> _optionLabels = new List<TextMeshProUGUI>();
        readonly List<Button> _optionButtons = new List<Button>();

        RectTransform _quizBody;
        RectTransform _resultBody;
        TextMeshProUGUI _progress;
        TextMeshProUGUI _question;
        TextMeshProUGUI _feedback;
        TextMeshProUGUI _nextLabel;
        TextMeshProUGUI _scoreLabel;
        TextMeshProUGUI _resultTitle;
        TextMeshProUGUI _resultDetail;
        RectTransform _options;

        int _index;
        int _score;
        bool _answered;

        const int QuestionCount = 8;
        const int TimeLimit = 0;

        protected override void Build()
        {
            UIFactory.Background(Root, UITheme.BackgroundTop, UITheme.Background);

            var header = UIFactory.Rect(Root, "Header");
            header.anchorMin = new Vector2(0f, 1f);
            header.anchorMax = new Vector2(1f, 1f);
            header.pivot = new Vector2(0.5f, 1f);
            header.sizeDelta = new Vector2(0f, 170f);

            var row = UIFactory.Rect(header, "Row");
            UIFactory.Stretch(row, 40f, 40f, 24f, 40f);
            UIFactory.HLayout(row, UITheme.Space2, null, TextAnchor.MiddleLeft);
            UIFactory.IconButton(row, "\u2039", () => Shell.Back(), 88f);

            var titles = UIFactory.Rect(row, "Titles");
            UIFactory.VLayout(titles, 0f);
            UIFactory.Flexible(titles, 1f, 1f);
            UIFactory.Text(titles, "Anatomy Quiz", 44f, UITheme.TextPrimary,
                TextAlignmentOptions.Left, FontStyles.Bold);
            _scoreLabel = UIFactory.Text(titles, "8 questions", 24f, UITheme.TextSecondary);

            // ------------------------------------------------ quiz body
            _quizBody = UIFactory.Rect(Root, "QuizBody");
            UIFactory.Stretch(_quizBody, 40f, 40f, 190f, 40f);
            UIFactory.VLayout(_quizBody, UITheme.Space3);

            _progress = UIFactory.Text(_quizBody, "Question 1 of 6", 22f, UITheme.AccentDim,
                TextAlignmentOptions.Left, FontStyles.Bold);
            _progress.characterSpacing = 8f;
            UIFactory.Size(_progress, height: 32f);

            var questionCard = UIFactory.Card(_quizBody, UITheme.RadiusLarge);
            UIFactory.Size(questionCard.transform.parent, height: 340f);
            _question = UIFactory.Text(questionCard.rectTransform, "", 36f, UITheme.TextPrimary,
                TextAlignmentOptions.TopLeft, FontStyles.Bold);
            UIFactory.Stretch(_question.rectTransform, 32f, 32f, 28f, 28f);
            _question.textWrappingMode = TextWrappingModes.Normal;
            _question.lineSpacing = 6f;

            _options = UIFactory.Rect(_quizBody, "Options");
            UIFactory.VLayout(_options, UITheme.Space2);
            UIFactory.Flexible(_options, 1f);

            _feedback = UIFactory.Text(_quizBody, "", 26f, UITheme.TextSecondary);
            _feedback.textWrappingMode = TextWrappingModes.Normal;
            UIFactory.Flexible(_feedback, 0f);

            var next = UIFactory.Button(_quizBody, "Next", OnNext, 92f, true, 30f);
            _nextLabel = next.label;

            // ------------------------------------------------ results body
            _resultBody = UIFactory.Rect(Root, "ResultBody");
            UIFactory.Stretch(_resultBody, 56f, 56f, 240f, 120f);
            UIFactory.VLayout(_resultBody, UITheme.Space3, null, TextAnchor.UpperCenter);

            _resultTitle = UIFactory.Text(_resultBody, "Nice work", 60f, UITheme.TextPrimary,
                TextAlignmentOptions.Center, FontStyles.Bold);
            UIFactory.Flexible(_resultTitle, 0f);

            _resultDetail = UIFactory.Text(_resultBody, "", 30f, UITheme.TextSecondary, TextAlignmentOptions.Center);
            UIFactory.Flexible(_resultDetail, 0f);

            UIFactory.Spacer(_resultBody, UITheme.Space4);
            UIFactory.Button(_resultBody, "Play again", StartQuiz);
            UIFactory.Button(_resultBody, "Back to menu", () => Shell.GoTo("menu", false), primary: false);

            _resultBody.gameObject.SetActive(false);
        }

        public override void OnShow()
        {
            StartQuiz();
        }

        void StartQuiz()
        {
            _questions.Clear();
            var pool = new List<QuizQuestion>(Shell.Database.quiz);
            Shuffle(pool);

            int wanted = Mathf.Min(QuestionCount, pool.Count);
            for (int i = 0; i < wanted; i++) _questions.Add(pool[i]);

            _index = 0;
            _score = 0;
            _quizBody.gameObject.SetActive(true);
            _resultBody.gameObject.SetActive(false);

            if (_questions.Count == 0)
            {
                _progress.text = "NO QUESTIONS";
                _question.text = "Quiz content is missing. Check Resources/Data/anatomy_data.json.";
                _feedback.text = "";
                _nextLabel.text = "Back";
                return;
            }

            ShowQuestion();
        }

        static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        void ShowQuestion()
        {
            _answered = false;
            QuizQuestion q = _questions[_index];

            _progress.text = "QUESTION " + (_index + 1) + " OF " + _questions.Count;
            _question.text = q.question;
            _feedback.text = "";
            _nextLabel.text = _index == _questions.Count - 1 ? "See results" : "Next";
            _scoreLabel.text = "Score " + _score + " \u2022 best " + AppSettings.BestQuizScore;
            _nextLabel.transform.parent.gameObject.SetActive(false);

            BuildOptions(q);
        }

        void BuildOptions(QuizQuestion q)
        {            for (int i = _options.childCount - 1; i >= 0; i--)
                Object.Destroy(_options.GetChild(i).gameObject);

            _optionBackgrounds.Clear();
            _optionLabels.Clear();
            _optionButtons.Clear();

            for (int i = 0; i < q.options.Count; i++)
            {
                int captured = i;
                var btn = UIFactory.Button(_options, q.options[i], () => Answer(captured), 104f, false, 28f);
                btn.label.alignment = TextAlignmentOptions.Left;
                _optionBackgrounds.Add(btn.background);
                _optionLabels.Add(btn.label);
                _optionButtons.Add(btn.button);
            }
        }

        void Answer(int index)
        {
            if (_answered) return;
            _answered = true;

            QuizQuestion q = _questions[_index];
            bool correct = index == q.correctIndex;
            if (correct) _score++;

            for (int i = 0; i < _optionBackgrounds.Count; i++)
            {
                if (_optionBackgrounds[i] == null) continue;
                if (i == q.correctIndex)
                    _optionBackgrounds[i].color = UITheme.Success;
                else if (i == index)
                    _optionBackgrounds[i].color = UITheme.Danger;
                else
                    _optionBackgrounds[i].color = new Color(1f, 1f, 1f, 0.05f);

                if (_optionButtons[i] != null) _optionButtons[i].interactable = false;
                if (_optionLabels[i] != null) _optionLabels[i].color = UITheme.TextPrimary;
            }

            AudioManager.Instance?.PlaySfx(correct ? SfxId.Correct : SfxId.Incorrect);

            _feedback.text = (correct ? "Correct. " : "Not quite. ") + q.explanation;
            _feedback.color = correct ? UITheme.Success : UITheme.TextSecondary;
            _nextLabel.transform.parent.gameObject.SetActive(true);
        }

        void OnNext()
        {
            if (!_answered) return;
            _index++;
            if (_index >= _questions.Count) ShowResults();
            else ShowQuestion();
        }

        void ShowResults()
        {
            _quizBody.gameObject.SetActive(false);
            _resultBody.gameObject.SetActive(true);

            AppSettings.BestQuizScore = _score;
            int total = _questions.Count;
            float ratio = total > 0 ? _score / (float)total : 0f;

            _resultTitle.text = ratio >= 0.8f ? "Anatomy expert" : ratio >= 0.5f ? "Good going" : "Keep exploring";
            _resultDetail.text = "You scored " + _score + " out of " + total +
                                 "\nBest score: " + AppSettings.BestQuizScore +
                                 "\n\nEvery chapter you open in AR adds new questions to this pool.";
            _scoreLabel.text = "Score " + _score + " \u2022 best " + AppSettings.BestQuizScore;

            if (ratio >= 0.8f)
            {
                for (int i = 0; i < Shell.Database.chapters.Count; i++)
                    Shell.MarkChapterComplete(Shell.Database.chapters[i].id);
            }
        }
    }
}
