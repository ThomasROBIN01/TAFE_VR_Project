using UnityEngine;

public class PhysicalUIButton : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision is detected with: " + other.name + " - Tag: " + other.tag);

        if (other.CompareTag("Sword"))
        {
            Debug.Log("Button pressed");
        }
    }
}
