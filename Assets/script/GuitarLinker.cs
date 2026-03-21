using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class GuitarLinker : MonoBehaviour
{
    [Tooltip("The root ancestor of the character (e.g., the Prefab root).")]
    public Transform characterRoot;

    [Tooltip("The Guitar prefab or object to attach.")]
    public GameObject guitarPrefab;

    [Header("Adjustments")]
    public Vector3 positionOffset;
    public Vector3 rotationOffset;

    void Start()
    {
        if (characterRoot == null || guitarPrefab == null)
        {
            Debug.LogError("GuitarLinker: Character Root or Guitar Prefab is not assigned.");
            return;
        }

        // Find the Upper Chest bone
        Transform chest = characterRoot.GetComponentsInChildren<Transform>()
            .FirstOrDefault(t => t.name == "J_Bip_C_UpperChest");

        if (chest == null)
        {
            Debug.LogError("GuitarLinker: Could not find 'J_Bip_C_UpperChest' bone in character hierarchy.");
            return;
        }

        // Instantiate the guitar
        GameObject guitarInstance = Instantiate(guitarPrefab, chest);
        
        // Reset transform to be relative to the chest
        guitarInstance.transform.localPosition = positionOffset;
        guitarInstance.transform.localRotation = Quaternion.Euler(rotationOffset);

        Debug.Log("GuitarLinker: Guitar attached to " + chest.name);
    }
}
