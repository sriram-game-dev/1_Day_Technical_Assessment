using UnityEngine;

public class Trigger_Sphere : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.instance.spherePlaced)
            return;

        if (other.gameObject.name == "Sphere_Grab")
        {
            GameManager.instance.PlaceSphere();
        }
        else if (other.gameObject.name == "Cube_Grab" || other.gameObject.name == "Cylinder_Grab")
        {
            GameManager.instance.ShowIncorrectPlacement("Incorrect Placement! Put the Sphere here.");
        }
    }
}
