using System.Collections.Generic;
using UnityEngine;

public class DialogueSM
{
    int _index = 0;
    List<DialogueBlock> _defaultDialogue;
    Dictionary<string, List<DialogueBlock>> _optionalDialogues;

    List<DialogueBlock> _currentDialogue;

    public bool IsDone => _index >= _currentDialogue.Count;
    // vero anche quando la battuta con le risposte e' l'ultima del dialogo
    // (prima con !IsDone le risposte non comparivano e il dialogo si chiudeva)
    public bool WaitingForAnswer => _index > 0 && _index <= _currentDialogue.Count && LastBlock.hasAnswers;

    public DialogueBlock LastBlock => _index == 0 || _index > _currentDialogue.Count ? default : _currentDialogue[_index - 1];


    public DialogueSM(List<DialogueBlock> dialogueBlocks)
    {
        _defaultDialogue = dialogueBlocks;
        _optionalDialogues = null;
        Reset();
    }

    public DialogueSM(List<DialogueBlock> dialogueBlocks, Dictionary<string, List<DialogueBlock>> optionalDialogues)
    {
        _defaultDialogue = dialogueBlocks;
        _optionalDialogues = optionalDialogues;
        Reset();
    }

    public void Reset()
    {
        _currentDialogue = _defaultDialogue;
        _index = 0;
    }

    public bool TryContinue(out DialogueLine nextLine)
    {
        if (IsDone)
        {
            nextLine = new DialogueLine();
            return false;
        }

        while (_index < _currentDialogue.Count && _currentDialogue[_index].type != BlockType.Line)
        {
            switch (_currentDialogue[_index].type)
            {
                case BlockType.Condition:
                    HandleCondition(_currentDialogue[_index]);
                    break;
                case BlockType.Action:
                    _currentDialogue[_index].action.Execute();
                    _index++;
                    break;
                default:
                    _index++;
                    break;
            }

        }

        if (_index >= _currentDialogue.Count)
        {
            nextLine = new DialogueLine();
            return false;
        }

        nextLine = _currentDialogue[_index].line;

        _index++;
        return true;
    }

    public bool Answer(int index, out DialogueLine nextLine)
    {
        if (!WaitingForAnswer)
        {
            nextLine = new DialogueLine();
            return false;
        }

        DialogueAnswer answer = _currentDialogue[_index - 1].answers[index];

        if (answer.changeDialogue)
        {
            ChangeDialogue(answer.nextDialogueID);
        }

        return TryContinue(out nextLine);
    }

    void ChangeDialogue(string dialogueID)
    {
        if (!_optionalDialogues.ContainsKey(dialogueID))
        {
            Debug.LogError("No optional dialogue with ID: " + dialogueID);
            return;
        }

        _currentDialogue = _optionalDialogues[dialogueID];
        _index = 0;
    }

    void HandleCondition(DialogueBlock block)
    {
        if (_optionalDialogues == null)
        {
            Debug.LogError("No optional dialogues");
            return;
        }

        if (block.condition.Evaluate())
        {
            if (block.changeDialogueTrue) ChangeDialogue(block.nextDialogueTrue);
            else _index++;
        }
        else
        {
            if (block.changeDialogueFalse) ChangeDialogue(block.nextDialogueFalse);
            else _index++;
        }
    }
}
