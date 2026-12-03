using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class GameSettingsVE : ScrollView
{
    public GameSettingsVE(SerializedObject settings)
    {
        Add(new Label("Game Settings"));
        this.AddSpace(10);
        Add(VisualElementUtils.GenerateFieldWithBinding(settings, "gameSettings"));

        this.AddSpace(40);

        Add(new Label("Game Switches"));
        this.AddSpace(10);
        Add(VisualElementUtils.GenerateFieldWithBinding(settings, "gameSwitches"));

        this.AddSpace(40);

        Add(new Label("Levels"));
        this.AddSpace(10);
        Add(VisualElementUtils.GenerateFieldWithBinding(settings, "levels"));
    }
}
