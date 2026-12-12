# 1-Day Technical Assessment — VR Placement Puzzle

A Unity VR placement puzzle built with **Unity 6 (`6000.3.24f1`)**, **Universal Render Pipeline (URP)**, and the **Meta XR SDK (`com.meta.xr.sdk.all`)**.

## Overview

The player grabs three 3D shapes (**Cube**, **Cylinder**, and **Sphere**) and places each one into its matching target socket. Once all three shapes are correctly placed, the puzzle completes, displays a completion message, and opens the room door.

## Implemented Features

- **Three Distinct Target Sockets**:
  - `Cube_Trigger` (`Trigger_Cube.cs`) — accepts `Cube_Grab`
  - `Cylinder_Trigger` (`Trigger_Cylinder.cs`) — accepts `Cylinder_Grab`
  - `Sphere_Trigger` (`Trigger_Sphere.cs`) — accepts `Sphere_Grab`
- **Object-to-Socket Validation**:
  - Prevents incorrect objects from snapping into non-matching sockets.
  - **On Incorrect Placement**: Logs a warning and displays an explicit red error message on `messageText` (e.g., `"Incorrect Placement! Put the Cube here."`).
- **On Correct Placement**:
  - Snaps the grabbable object to the socket's position and rotation.
  - Disables further grabbing (`Oculus.Interaction.Grabbable.enabled = false`) and locks physics (`Rigidbody.isKinematic = true`).
  - Plays `successSound` via `AudioSource`.
  - Changes the socket's material color to green (`Color.green`).
- **On Puzzle Completion (All 3 Shapes Placed)**:
  - Logs and displays `"Task Completed"` in green on `messageText`.
  - Triggers the door opening animation (`doorAnimator.SetTrigger("Open")` if an `Animator` is assigned, or smoothly rotates `Door-01` open by 90 degrees via `OpenDoor`).

## Project Structure

- **Scene**: `Assets/1-Day Asssessment File/Scene/1-Day_Assessment_Scene.unity`
- **Core Scripts**:
  - `Assets/1-Day Asssessment File/Scripts/Core/Game Manager.cs` (`GameManager`) — Tracks placement state (`cubePlaced`, `cylinderPlaced`, `spherePlaced`), snapping/locking, audio/UI feedback, and door opening on completion.
  - `Assets/1-Day Asssessment File/Scripts/Core/ResourceManager.cs` (`ResourceManager`) — Holds scene references (`cube_Grab`, `cylinder_Grab`, `sphere_Grab`, `cube_Trigger`, `cylinder_Trigger`, `sphere_Trigger`, `door`, `audioSource`, `successSound`, `messageText`, `doorAnimator`) with `GameObject.Find` fallbacks in `Awake()`.
- **Interaction Scripts**:
  - `Assets/1-Day Asssessment File/Scripts/Interaction/Trigger_Cube.cs`
  - `Assets/1-Day Asssessment File/Scripts/Interaction/Trigger_Cylinder.cs`
  - `Assets/1-Day Asssessment File/Scripts/Interaction/Trigger_Sphere.cs`

## Setup & Usage

1. Open the project in **Unity `6000.3.24f1`** and load `Assets/1-Day Asssessment File/Scene/1-Day_Assessment_Scene.unity`.
2. Select `Resource_Manager` in the scene Hierarchy and optionally assign:
   - **Audio**: `Audio Source` and `Success Sound` (`AudioClip`)
   - **UI Message**: `Message Text` (`TMP_Text`)
   - **Animation**: `Door Animator` (`Animator` with an `"Open"` trigger, or leave empty to use the built-in `Door-01` rotation coroutine)
3. Enter **Play Mode** and place all three shapes into their matching sockets in any order.
