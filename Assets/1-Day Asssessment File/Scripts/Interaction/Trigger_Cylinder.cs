using UnityEngine;

public class Trigger_Cylinder : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.instance.cylinderPlaced)
            return;

        if (other.gameObject.name == "Cylinder_Grab")
        {
            GameManager.instance.PlaceCylinder();
        }
        else if (other.gameObject.name == "Cube_Grab" || other.gameObject.name == "Sphere_Grab")
        {
            GameManager.instance.ShowIncorrectPlacement("Incorrect Placement! Put the Cylinder here.");
        }
    }
}
