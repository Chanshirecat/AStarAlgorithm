# A* Algorithm and EaseInOutBack

This project is an exercise of the A* algorithm, a popular search algorithm that finds the shortest path between two points on a grid, and the EaseInOutBack curve, an animation curve that creates a smooth movement with an overshoot effect. It also shows how to convert an existing Unity project into a VR project using the XR Interaction Toolkit.

## Getting Started

To run this project, you need to have Unity 2019 LTS installed on your computer. You also need to add the right build targets for each platform you plan to deploy to. 

To open this project in Unity, follow these steps:

- Clone or download this repository to your local machine.
- Launch Unity and select Open Project from the welcome screen.
- Navigate to the folder where you cloned or downloaded this repository and select it.
- Wait for Unity to import the assets and compile the scripts.
- In the Project window, double-click on the Assets/Scenes/MainScene.unity file to open it in the Scene view.
- Press the Play button at the top of the editor window to run the project.

## Roadmap

### What has been implemented

The main features of this project are:

- A grid of nodes that can be set as start, goal, or walkable nodes by clicking on them.
- A UI panel that allows changing the speed and heuristic function of the A* algorithm, and finding the path between the start and goal nodes.
- A capsule game object that follows the path found by the A* algorithm using interpolation and rotation.
- An animation curve that controls the movement of the capsule using the EaseInOutBack curve.
- A VR rig that allows viewing and interacting with the scene using VR devices and controllers.

##### Challenges

Some of the challenges faced while implementing this script were:

- Choosing the appropriate heuristic function for different grid shapes and movement rules.
- Handling edge cases where vectors are zero or parallel.
- Optimizing the performance of mathematical operations.

### What has not been implemented

Some of the features that have not been implemented yet are:

- Different types of obstacles or terrain on the grid that affect the movement cost or walkability of nodes.
- Different types of animations or effects for visualizing the path or movement of the capsule.
- Different types of input devices or controllers for VR interaction.

## Contact

Nathalie Klinger
cc211040@fhstp.ac.at
FH St. Pölten
