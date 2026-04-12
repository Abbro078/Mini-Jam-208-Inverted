using UnityEngine;
using UnityEditor;

public class RandomPropSpawner : EditorWindow
{
    // Variables to hold our tool's settings
    public GameObject[] prefabsToSpawn;
    public int numberOfProps = 10;
    public Vector2 spawnArea = new Vector2(10f, 10f);
    public Vector3 centerPoint = Vector3.zero;
    public Transform parentObject;

    // Creates the menu item to open the window
    [MenuItem("Tools/Random Prop Spawner")]
    public static void ShowWindow()
    {
        GetWindow<RandomPropSpawner>("Prop Spawner");
    }

    // Draws the UI in the custom editor window
    private void OnGUI()
    {
        GUILayout.Label("Prop Setup", EditorStyles.boldLabel);

        // Using SerializedObject to easily display and edit the array in the editor
        ScriptableObject target = this;
        SerializedObject so = new SerializedObject(target);
        SerializedProperty prefabsProperty = so.FindProperty("prefabsToSpawn");

        EditorGUILayout.PropertyField(prefabsProperty, true);
        so.ApplyModifiedProperties();

        GUILayout.Space(10);
        GUILayout.Label("Spawn Settings", EditorStyles.boldLabel);

        numberOfProps = EditorGUILayout.IntSlider("Number of Props", numberOfProps, 1, 1000);
        spawnArea = EditorGUILayout.Vector2Field("Spawn Area (X, Z)", spawnArea);
        centerPoint = EditorGUILayout.Vector3Field("Center Point", centerPoint);
        parentObject = (Transform)EditorGUILayout.ObjectField("Parent Object (Optional)", parentObject, typeof(Transform), true);

        GUILayout.Space(20);

        // The spawn button
        if (GUILayout.Button("Spawn Props", GUILayout.Height(40)))
        {
            Spawn();
        }
    }

    private void Spawn()
    {
        // Safety check
        if (prefabsToSpawn == null || prefabsToSpawn.Length == 0)
        {
            Debug.LogWarning("Prop Spawner: Please assign at least one prefab to spawn.");
            return;
        }

        // Collapse the Undo operation into a single group so Ctrl+Z undoes the whole batch
        Undo.SetCurrentGroupName("Spawn Random Props");
        int undoGroup = Undo.GetCurrentGroup();

        // Create a parent object if none is assigned to keep the hierarchy organized
        Transform actualParent = parentObject;
        if (actualParent == null)
        {
            GameObject newParent = new GameObject("Spawned Props Group");
            newParent.transform.position = centerPoint;
            actualParent = newParent.transform;
            Undo.RegisterCreatedObjectUndo(newParent, "Create Spawn Group");
        }

        int successfullySpawned = 0;

        for (int i = 0; i < numberOfProps; i++)
        {
            // Pick a random prefab from the list
            GameObject prefab = prefabsToSpawn[Random.Range(0, prefabsToSpawn.Length)];
            if (prefab == null) continue;

            // Calculate random position within the defined X/Z area
            float randomX = Random.Range(-spawnArea.x / 2f, spawnArea.x / 2f);
            float randomZ = Random.Range(-spawnArea.y / 2f, spawnArea.y / 2f); 
            Vector3 spawnPos = centerPoint + new Vector3(randomX, 0f, randomZ);

            // Instantiate using PrefabUtility to maintain the prefab link
            GameObject spawnedObj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            spawnedObj.transform.position = spawnPos;

            // Add a random rotation on the Y-axis so props don't all face the exact same direction
            spawnedObj.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

            spawnedObj.transform.SetParent(actualParent);

            // Register the created object with the Undo system
            Undo.RegisterCreatedObjectUndo(spawnedObj, "Spawn Prop");
            successfullySpawned++;
        }

        // Group the undo operations
        Undo.CollapseUndoOperations(undoGroup);

        Debug.Log($"Successfully spawned {successfullySpawned} props!");
    }
}