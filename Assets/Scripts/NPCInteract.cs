using UnityEngine;

public class NPCInteract : MonoBehaviour
{
    void OnMouseDown()
    {
        Debug.Log("You interacted with " + gameObject.name);
    }
}
