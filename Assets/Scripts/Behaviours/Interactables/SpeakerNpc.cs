using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[AddComponentMenu("Hero Blocks/Dialogue/SpeakerNpc")]
public class SpeakerNpc : Interactable
{
    [SerializeField] List<DialogueBlock> defaultDialogue;
    [SerializeField] OptionalDialogue[] optionalDialogues;

    Dictionary<string, List<DialogueBlock>> _optionalDialogues;

    protected override void Start()
    {
        base.Start();
        _optionalDialogues = optionalDialogues.ToDictionary(x => x.ID, x => x.dialogue);

    }

    public override void Interact()
    {
        DialogueScreen.Instance.StartDialogue(new DialogueSM(defaultDialogue, _optionalDialogues));
    }
}

[Serializable]
public class OptionalDialogue
{
    public string ID;
    public List<DialogueBlock> dialogue;
}
