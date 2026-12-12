using UnityEngine;
using TMPro;

public class ResourceManager : MonoBehaviour
{
    [Header("GrabObjects")]
    public GameObject cube_Grab;
    public GameObject cylinder_Grab;
    public GameObject sphere_Grab;

    [Header("Trigger Area")]
    public GameObject cube_Trigger;
    public GameObject cylinder_Trigger;
    public GameObject sphere_Trigger;

    [Header("Door")]
    public GameObject door;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip successSound;

    [Header("UI Message")]
    public TMP_Text messageText;

    [Header("Animation")]
    public Animator doorAnimator;

    //Reference
    public static ResourceManager instance;

    void Awake()
    {
        if (instance == null)
            instance = this;

        if (cube_Grab == null) cube_Grab = GameObject.Find("Cube_Grab");
        if (cylinder_Grab == null) cylinder_Grab = GameObject.Find("Cylinder_Grab");
        if (sphere_Grab == null) sphere_Grab = GameObject.Find("Sphere_Grab");

        if (cube_Trigger == null) cube_Trigger = GameObject.Find("Cube_Trigger");
        if (cylinder_Trigger == null) cylinder_Trigger = GameObject.Find("Cylinder_Trigger");
        if (sphere_Trigger == null) sphere_Trigger = GameObject.Find("Sphere_Trigger");

        if (door == null) door = GameObject.Find("Door-01");
    }
}
