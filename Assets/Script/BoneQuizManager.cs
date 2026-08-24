using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class BoneQuizQuestion
{
    public string question;
    public string[] options;
    public int correctAnswerIndex;
    public string feedback;
}

public class BoneQuizManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text questionText;
    public TMP_Text feedbackText;
    public TMP_Text scoreText;

    public Button[] optionButtons;
    public TMP_Text[] optionTexts;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip finishSound;

    [Header("Settings")]
    public float nextQuestionDelay = 2f;

    private int currentQuestionIndex = 0;
    private int score = 0;
    private bool answered = false;

    private BoneQuizQuestion[] questions;

    private void OnEnable()
    {
        ResetQuiz();
    }

    private void Start()
    {
        LoadQuestions();

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i;
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => SelectAnswer(index));
        }

        ResetQuiz();
    }

    private void LoadQuestions()
    {
        questions = new BoneQuizQuestion[]
        {
            new BoneQuizQuestion
            {
                question = "1. Which is the largest and strongest bone in the human body?",
                options = new string[] { "Humerus", "Femur", "Tibia", "Radius" },
                correctAnswerIndex = 1,
                feedback = "Correct. The femur is the largest and strongest bone."
            },

            new BoneQuizQuestion
            {
                question = "2. How many cervical vertebrae are present in the neck?",
                options = new string[] { "5", "7", "12", "24" },
                correctAnswerIndex = 1,
                feedback = "Correct. There are 7 cervical vertebrae."
            },

            new BoneQuizQuestion
            {
                question = "3. Which bone is called the breastbone?",
                options = new string[] { "Sternum", "Scapula", "Clavicle", "Sacrum" },
                correctAnswerIndex = 0,
                feedback = "Correct. The sternum is called the breastbone."
            },

            new BoneQuizQuestion
            {
                question = "4. Which bone is known as the sitting bone?",
                options = new string[] { "Ilium", "Pubis", "Ischium", "Sacrum" },
                correctAnswerIndex = 2,
                feedback = "Correct. The ischium supports the body while sitting."
            },

            new BoneQuizQuestion
            {
                question = "5. Which bone is the kneecap?",
                options = new string[] { "Patella", "Tibia", "Fibula", "Tarsal" },
                correctAnswerIndex = 0,
                feedback = "Correct. The patella is the kneecap."
            },

            new BoneQuizQuestion
            {
                question = "6. Which is the thin outer bone of the lower leg?",
                options = new string[] { "Tibia", "Fibula", "Femur", "Ulna" },
                correctAnswerIndex = 1,
                feedback = "Correct. The fibula is the thin outer lower-leg bone."
            },

            new BoneQuizQuestion
            {
                question = "7. Which is the longest bone in the upper limb?",
                options = new string[] { "Radius", "Ulna", "Humerus", "Clavicle" },
                correctAnswerIndex = 2,
                feedback = "Correct. The humerus is the longest upper-limb bone."
            },

            new BoneQuizQuestion
            {
                question = "8. How many pairs of true ribs are present?",
                options = new string[] { "5", "7", "10", "12" },
                correctAnswerIndex = 1,
                feedback = "Correct. The first 7 pairs are true ribs."
            },

            new BoneQuizQuestion
            {
                question = "9. Which bone connects the shoulder to the chest?",
                options = new string[] { "Clavicle", "Scapula", "Humerus", "Radius" },
                correctAnswerIndex = 0,
                feedback = "Correct. The clavicle connects the shoulder to the chest."
            },

            new BoneQuizQuestion
            {
                question = "10. Which bones form the wrist?",
                options = new string[] { "Tarsals", "Carpals", "Metatarsals", "Metacarpals" },
                correctAnswerIndex = 1,
                feedback = "Correct. Carpals are the wrist bones."
            }
        };
    }

    private void ResetQuiz()
    {
        if (questions == null || questions.Length == 0)
            LoadQuestions();

        currentQuestionIndex = 0;
        score = 0;
        answered = false;

        foreach (Button button in optionButtons)
            button.gameObject.SetActive(true);

        ShowQuestion();
    }

    private void ShowQuestion()
    {
        answered = false;
        feedbackText.text = "";

        BoneQuizQuestion q = questions[currentQuestionIndex];

        questionText.text = q.question;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].gameObject.SetActive(true);
            optionButtons[i].interactable = true;
            optionTexts[i].text = q.options[i];

            SetButtonColor(optionButtons[i], Color.white);
        }

        scoreText.text = "Question " + (currentQuestionIndex + 1) + " / " + questions.Length;
    }

    public void SelectAnswer(int selectedIndex)
    {
        if (answered)
            return;

        answered = true;

        BoneQuizQuestion q = questions[currentQuestionIndex];
        int correctIndex = q.correctAnswerIndex;

        foreach (Button button in optionButtons)
            button.interactable = false;

        if (selectedIndex == correctIndex)
        {
            score++;
            SetButtonColor(optionButtons[selectedIndex], Color.green);
            feedbackText.text = q.feedback;

            if (audioSource != null && correctSound != null)
                audioSource.PlayOneShot(correctSound);
        }
        else
        {
            SetButtonColor(optionButtons[selectedIndex], Color.red);
            SetButtonColor(optionButtons[correctIndex], Color.green);

            feedbackText.text = "Wrong. Correct answer: " + q.options[correctIndex];

            if (audioSource != null && wrongSound != null)
                audioSource.PlayOneShot(wrongSound);
        }

        Invoke(nameof(GoToNextQuestion), nextQuestionDelay);
    }

    private void GoToNextQuestion()
    {
        currentQuestionIndex++;

        if (currentQuestionIndex < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            ShowFinalScore();
        }
    }

    private void ShowFinalScore()
    {
        questionText.text = "Quiz Completed";
        feedbackText.text = GetFinalFeedback();
        scoreText.text = "Final Score: " + score + " / " + questions.Length;

        foreach (Button button in optionButtons)
            button.gameObject.SetActive(false);

        if (audioSource != null && finishSound != null)
            audioSource.PlayOneShot(finishSound);
    }

    private string GetFinalFeedback()
    {
        if (score >= 9)
            return "Excellent. You have strong knowledge of the skeletal system.";

        if (score >= 7)
            return "Good work. You understood most of the bone concepts.";

        if (score >= 5)
            return "Fair attempt. Revise the major bones once again.";

        return "Needs improvement. Review the skeletal learning section again.";
    }

    private void SetButtonColor(Button button, Color color)
    {
        ColorBlock colors = button.colors;

        colors.normalColor = color;
        colors.highlightedColor = color;
        colors.selectedColor = color;
        colors.pressedColor = color;

        button.colors = colors;

        Image image = button.GetComponent<Image>();
        if (image != null)
            image.color = color;
    }
}