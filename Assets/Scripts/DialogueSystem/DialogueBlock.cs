using System;
using System.Collections.Generic;
using MoreMountains.Tools;
using UnityEngine;

public enum BlockType
{
    Condition,
    Line,
    Action
}

[Serializable]
public struct DialogueBlock
{
    public BlockType type;

    //LINE

    public DialogueLine line;
    public bool hasAnswers;
    public List<DialogueAnswer> answers;

    //CONDITION

    [SerializeReference]
    public Condition condition;
    public bool changeDialogueTrue;
    public string nextDialogueTrue;
    public bool changeDialogueFalse;
    public string nextDialogueFalse;

    //ACTION
    [SerializeReference]
    public Action action;
}

[Serializable]
public struct DialogueLine
{
    public string speaker;
    [TextArea(3, 10)]
    public string text;
}

[Serializable]
public struct DialogueAnswer
{
    public string text;
    public bool changeDialogue;

    [MMCondition("changeDialogue")]
    public string nextDialogueID;
}