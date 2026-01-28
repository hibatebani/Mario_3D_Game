# How to Replace Assets in Unity (Blender to Unity Workflow)

This guide explains how to replace the obstacles, player, and environment ("serpent" road) with your own 3D models created in Blender.

## 1. Exporting from Blender

1.  **Select Objects**: In Blender, select the object(s) you want to export (e.g., your new character).
2.  **File -> Export -> FBX (.fbx)**.
3.  **Export Settings** (IMPORTANT):
    *   **Limit to:** Check `Selected Objects` (so you don't export cameras/lights).
    *   **Transform:** Set `Apply Scalings` to `FBX All`.
    *   **Forward:** `-Z Forward`.
    *   **Up:** `Y Up`.
    *   *Uncheck* `Leaf Bones` if exporting a rig (unless you need them).
    *   *Check* `Bake Animation` if it has animations.
4.  Click **Export FBX**.

## 2. Importing to Unity

1.  Open your **Project** window in Unity.
2.  Create a folder named `Models` inside `Assets`.
3.  Drag and drop your `.fbx` file into this folder.
4.  **Material Setup**:
    *   Select the model in the Project window.
    *   Go to the **Materials** tab in the Inspector.
    *   Click `Extract Materials` if you want to edit them in Unity.

## 3. Replacing the Player

1.  **Find the Player**: Select the `Player` GameObject in your Hierarchy.
2.  **Visuals**:
    *   The Player object likely has a child object (like a Cylinder or capsule) representing the visuals.
    *   Drag your new character model (from Project) *under* the `Player` parent object.
    *   **Disable/Delete** the old visual object (Mesh Renderer).
3.  **Animator** (If animated):
    *   If your new model has animations, ensure the `Animator` component is on the Model or the Parent, and assign your Controller.
4.  **Colliders**:
    *   The `Player` root object has a `Rigidbody` and `Capsule Collider`.
    *   Adjust the `Capsule Collider` height and radius to fit your new model.

## 4. Replacing Obstacles / Students

1.  **Find the Prefab**:
    *   If obstacles are prefabs, select one in the scene.
    *   Click "Open Prefab Asset" in the Inspector.
2.  **Swap Visuals**:
    *   Drag your new Obstacle model into the Prefab.
    *   Delete the old generic shape.
3.  **Tags & Collision**:
    *   **CRITICAL**: Ensure your new obstacle object (or its parent) has the correct **Tag**.
        *   **Obstacles**: Tag should be `obs` (or whatever specific tag the script checks, e.g., `Student`).
        *   **Water/Hole**: Tag should remain `Water` or `Hole`.
    *   **Collider**: Add a `Box Collider` or `Mesh Collider` to your new model.
        *   If using `Mesh Collider`, check `Convex` if it needs to collide with the player physically (Rigidbody).
        *   Generally, a simple `Box Collider` is best for performance.

## 5. The "Serpent" Road (Constraining Movement)

You mentioned you want the player unable to leave the road (serpent).

1.  **Replace Road**: Drag your Serpent Road model into the scene.
2.  **Collider**:
    *   Add a `Mesh Collider` to the road so the player can walk on it.
3.  **Invisible Walls (The Solution)**:
    *   Since the road is curved ("serpent"), you cannot just clamp the X position in code.
    *   **Create Walls**:
        *   In Blender, create simple "walls" that follow the edge of your road exactly.
        *   Export these walls as a separate object (e.g., `Road_Walls`).
    *   **In Unity**:
        *   Drag `Road_Walls` into the scene, align it with the road.
        *   Add a `Mesh Collider`.
        *   **Hide it**: Uncheck the `Mesh Renderer` component. Now they are invisible physical barriers!
    *   **Alternative (Unity Primitives)**:
        *   Create rough Cube primitive shapes along the edges of the road.


## 7. Mario Animation Setup (Final Step)

To animate Mario (Idle to Run), follow these exact steps:

1.  **Select your Player** object in the Scene.
2.  **Add Script**: Drag the new `MarioAnimator.cs` script onto the Player.
3.  **Animator Controller**:
    *   Find the `Animator` component on your model (it might be on the child "Mario_Model" object).
    *   Create a new **Animator Controller** (Right-Click Project -> Create -> Animator Controller) naming it `MarioController`.
    *   Assign this controller to the Animator component.
    *   **Double-Click** `MarioController` to open the grid.
4.  **Setup States**:
    *   **Parameters**: Click the **Parameters** tab (top left of Animator window).
        *   Click `+` -> Float. Name it `Speed`.
        *   Click `+` -> Bool. Name it `IsinAir`.
    *   **Drag Animations**: Drag your `Idle` and `Run` animation clips into the grid.
    *   **Transitions**:
        *   Right-Click `Idle` -> Make Transition -> Click `Run`.
        *   Click the white arrow (transition line). 
        *   Uncheck `Has Exit Time`.
        *   Under **Conditions**, add: `Speed` -> `Greater` -> `0.1`.
        *   Right-Click `Run` -> Make Transition -> Click `Idle`.
        *   Uncheck `Has Exit Time`.
        *   Condition: `Speed` -> `Less` -> `0.1`.


### A. Missing Colors (Materials)
Blender materials (Nodes) are **not compatible** with Unity directly. You must transfer the data manually:

**Method 1: Simple Colors (No Textures)**
1.  In Unity, select your imported FBX model.
2.  Go to the **Materials** tab in the Inspector.
3.  Click **Extract Materials**. Choose a folder (e.g., `Assets/Materials`).
4.  Unity will create new Material files. Click on them and change the **Albedo** color to match what you had in Blender.

**Method 2: Textures (Images)**
1.  **In Blender**: File -> External Data -> Unpack Resources (to ensure you have the image files).
2.  **Export**: drag your `.png` or `.jpg` texture files into Unity (in a `Textures` folder).
3.  **In Unity**:
    *   Extract Materials (as above).
    *   Select the extracted Material.
    *   Drag your texture image into the **Albedo** (or **Base Map**) slot of the material.

### B. Missing Animations
If your character creates the T-Pose but doesn't move:

1.  **Check Blender Export**:
    *   Ensure **Bake Animation** is CHECKED in the export settings.
    *   Ensure NLA Strips and All Actions are unchecked if you just want the current timeline, OR keep them checked if you organized your animations in Blender's NLA editor.

2.  **Unity Import Settings (CRITICAL)**:
    *   Select the FBX in Unity.
    *   **Tab 1: Rig**:
        *   **Animation Type**: Change from `None` (or Generic) to **Humanoid** (if it's a person) or **Generic** (if it's an object).
        *   **Avatar Definition**: `Create From This Model`.
        *   Click **Apply**.
    *   **Tab 2: Animation**:
        *   Check **Import Animations**.
        *   Look at the list of clips below. Do you see "Armature|Mixamo.com" or your animation name?
        *   If the list is empty, click `+` to add a new clip.
        *   **Loop Time**: Check this if it's a Run or Idle animation.
        *   Click **Apply**.

3.  **Using the Animation**:
    *   Your Player GameObject needs an **Animator** component.
    *   Right-click in Project -> Create -> **Animator Controller**.
    *   Double-click it to open the Animator window.
    *   Drag your animation clip (expand the FBX triangle to see the small triangle icon) into the Animator grid.
    *   Assign this Controller to the Player's Animator component.

