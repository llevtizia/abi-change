using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class DialogueScreen : MMSingleton<DialogueScreen>
{
    [SerializeField] TMP_Text subjectText;
    [SerializeField] TMP_Text dialogueText;
    [SerializeField] GameObject endDialogueFeedback;
    [SerializeField] Transform answerContainer;
    [SerializeField] AnswerButton answerButtonPrefab;
    [SerializeField] GameObject subjectPanel;

    [SerializeField] CanvasGroup mainLineGroup;
    [SerializeField] CanvasGroup answerGroup;

    Coroutine _dialogueAnimation;
    CanvasGroup _canvasGroup;

    DialogueSM _dialogueSM;

    List<AnswerButton> _answers = new List<AnswerButton>();

    protected override void Awake()
    {
        base.Awake();
        if (_instance != this) return;

        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.Hide();
    }

    public void StartDialogue(DialogueSM dialogueSM)
    {
        _dialogueSM = dialogueSM;
        InputManager.Instance.ChangePlayerInput(false);
        MMTimeScaleEvent.Trigger(MMTimeScaleMethods.For, 0f, 0, false, 0, true);
        _canvasGroup.Show();

        ContinueDialogue();
    }

    void ContinueDialogue()
    {
        if (_answers.Count > 0) return;

        if (_dialogueSM.WaitingForAnswer)
        {
            ShowAnswers(_dialogueSM.LastBlock.answers);
            return;
        }

        if (_dialogueSM.TryContinue(out var line))
        {
            ShowDialogueLine(line);
        }
        else
        {
            EndDialogue();
        }
    }

    void ShowAnswers(List<DialogueAnswer> answers)
    {
        mainLineGroup.Hide();
        answerGroup.Show();

        foreach (var answer in answers)
        {
            var button = Instantiate(answerButtonPrefab, answerContainer);
            button.SetAnswer(answer.text);
            _answers.Add(button);
        }
    }

    public void SelectAnswer(int index)
    {
        mainLineGroup.Show();
        answerGroup.Hide();

        foreach (var answer in _answers)
        {
            Destroy(answer.gameObject);
        }

        _answers.Clear();

        // if (!_dialogueSM.WaitingForAnswer)
        // {
        //     ShowAnswers(_dialogueSM.LastBlock.answers);
        // }

        if (_dialogueSM.Answer(index, out var line))
        {
            ShowDialogueLine(line);
        }
        else
        {
            EndDialogue();
        }
    }


    void ShowDialogueLine(DialogueLine line)
    {
        mainLineGroup.Show();
        answerGroup.Hide();
        _dialogueAnimation = StartCoroutine(ShowDialogueLineCo(line.text));
        subjectPanel.SetActive(!string.IsNullOrEmpty(line.speaker));
        subjectText.text = line.speaker;
        dialogueText.text = line.text;
        dialogueText.maxVisibleCharacters = 0;
        endDialogueFeedback.SetActive(false);
    }

    IEnumerator ShowDialogueLineCo(string dialogue)
    {
        for (int i = 0; i <= dialogue.Length; i++)
        {
            dialogueText.maxVisibleCharacters = i;
            yield return new WaitForSecondsRealtime(0.05f);
        }

        yield return new WaitForSecondsRealtime(0.5f);
        _dialogueAnimation = null;
        endDialogueFeedback.SetActive(true);
    }

    public void Interact()
    {
        if (_dialogueAnimation != null)
        {
            StopCoroutine(_dialogueAnimation);
            dialogueText.maxVisibleCharacters = int.MaxValue;
            endDialogueFeedback.SetActive(true);
            _dialogueAnimation = null;
            return;
        }

        ContinueDialogue();
    }

    void EndDialogue()
    {
        _canvasGroup.Hide();
        endDialogueFeedback.SetActive(false);
        InputManager.Instance.SetPreviousPlayerInput();
        MMTimeScaleEvent.Unfreeze();
    }
}
