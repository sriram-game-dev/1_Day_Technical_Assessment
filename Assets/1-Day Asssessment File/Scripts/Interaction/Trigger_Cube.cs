using UnityEngine;

public class Trigger_Cube : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.instance.cubePlaced)
            return;

        if (other.gameObject.name == "Cube_Grab")
        {
            GameManager.instance.PlaceCube();
        }
        else if (other.gameObject.name == "Cylinder_Grab" || other.gameObject.name == "Sphere_Grab")
        {
            GameManager.instance.ShowIncorrectPlacement("Incorrect Placement! Put the Cube here.");
        }
    }
}
