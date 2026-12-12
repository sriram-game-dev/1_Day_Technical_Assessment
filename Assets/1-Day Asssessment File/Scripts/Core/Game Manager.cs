using System.Collections;
using Oculus.Interaction;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Puzzle Progress")]
    public bool cubePlaced = false;
    public bool cylinderPlaced = false;
    public bool spherePlaced = false;

    //Reference
    public static GameManager instance;

    void Awake()
    {
        if (instance == null)
            instance = this;
    }

    public void PlaceCube()
    {
        cubePlaced = true;
        SnapAndLock(ResourceManager.instance.cube_Grab, ResourceManager.instance.cube_Trigger);
    }

    public void PlaceCylinder()
    {
        cylinderPlaced = true;
        SnapAndLock(ResourceManager.instance.cylinder_Grab, ResourceManager.instance.cylinder_Trigger);
    }

    public void PlaceSphere()
    {
        spherePlaced = true;
        SnapAndLock(ResourceManager.instance.sphere_Grab, ResourceManager.instance.sphere_Trigger);
    }

    private void SnapAndLock(GameObject grabObj, GameObject triggerObj)
    {
        // 1. Snap object into place
        grabObj.transform.position = triggerObj.transform.position;
        grabObj.transform.rotation = triggerObj.transform.rotation;

        // 2. Disable further grabbing
        Grabbable grabbable = grabObj.GetComponent<Grabbable>();
        if (grabbable != null)
            grabbable.enabled = false;

        Rigidbody rb = grabObj.GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;

        // 3. Play success audio cue
        if (ResourceManager.instance.audioSource != null && ResourceManager.instance.successSound != null)
            ResourceManager.instance.audioSource.PlayOneShot(ResourceManager.instance.successSound);

        // 4. Change socket color to green
        Renderer socketRenderer = triggerObj.GetComponent<Renderer>();
        if (socketRenderer != null)
            socketRenderer.material.color = Color.green;

        // 5. Clear any old error message
        if (ResourceManager.instance.messageText != null)
            ResourceManager.instance.messageText.text = "";

        // 6. Check if all 3 shapes are placed
        if (cubePlaced && cylinderPlaced && spherePlaced)
        {
            StartCoroutine(TaskCompletion());
        }
    }

    public void ShowIncorrectPlacement(string errorMessage)
    {
        Debug.LogWarning(errorMessage);

        if (ResourceManager.instance != null && ResourceManager.instance.messageText != null)
        {
            ResourceManager.instance.messageText.text = errorMessage;
            ResourceManager.instance.messageText.color = Color.red;
        }
    }

    //Task Completion Logic
    IEnumerator TaskCompletion()
    {
        yield return new WaitForSeconds(1f);

        Debug.Log("Task Completed");

        if (ResourceManager.instance != null && ResourceManager.instance.messageText != null)
        {
            ResourceManager.instance.messageText.text = "Task Completed";
            ResourceManager.instance.messageText.color = Color.green;
        }

        // Trigger door opening animation
        if (ResourceManager.instance != null && ResourceManager.instance.doorAnimator != null)
        {
            ResourceManager.instance.doorAnimator.SetTrigger("Open");
        }
        else if (ResourceManager.instance != null && ResourceManager.instance.door != null)
        {
            StartCoroutine(OpenDoor(ResourceManager.instance.door));
        }
    }

    IEnumerator OpenDoor(GameObject doorObj)
    {
        Quaternion startRot = doorObj.transform.rotation;
        Quaternion endRot = Quaternion.AngleAxis(90f, Vector3.up) * startRot;
        float time = 0f;

        while (time < 1.5f)
        {
            time += Time.deltaTime;
            doorObj.transform.rotation = Quaternion.Slerp(startRot, endRot, time / 1.5f);
            yield return null;
        }

        doorObj.transform.rotation = endRot;
    }
}
