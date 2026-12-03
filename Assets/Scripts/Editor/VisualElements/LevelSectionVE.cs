using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class LevelSectionVE : ScrollView
{
    public LevelSectionVE(SerializedObject settings, System.Action navMeshUpdateCallback)
    {
        this.AddSpace(10);

        this.AddSpace(10);
        Add(VisualElementUtils.GenerateFieldWithBinding(settings, "levelDescription"));

        this.AddSpace(40);

        Add(new Label("EndCondition"));
        this.AddSpace(10);
        Add(VisualElementUtils.GenerateFieldWithBinding(settings, "endCondition"));

        this.AddSpace(40);

        Add(new Label("Level Switches"));
        this.AddSpace(10);
        Add(VisualElementUtils.GenerateFieldWithBinding(settings, "levelSwitches"));

        this.AddSpace(40);

        Add(new Label("Starting Inventory"));
        this.AddSpace(10);
        Add(VisualElementUtils.GenerateFieldWithBinding(settings, "startingInventory"));

        this.AddSpace(40);

        Add(new Label("Navigation"));
        this.AddSpace(10);
        Button updateNavMeshButton = new Button(new Background(), navMeshUpdateCallback)
        {
            text = "Update NavMesh"
        };
        Add(updateNavMeshButton);


    }
}
