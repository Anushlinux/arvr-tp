# SafeRoute AR Evaluator Demo Script

1. Start the app and explain that it is an AR emergency evacuation planner.
2. Point the phone at a flat table or floor until ARCore detects a horizontal surface.
3. Tap the surface to place the 10x10 tabletop building grid.
4. Tap `Load Demo Layout` to create the office-like layout with walls, corridors, two exits, people, smoke, and a starting fire.
5. Tap `Run Simulation`.
6. Point out that each person gets a separate cyan route line to the safest reachable exit.
7. Tap `Step Fire` or wait for automatic fire spread.
8. Explain that fire and walls block movement, smoke is allowed but costly, and cells beside fire become risky.
9. Show that the route recalculates after fire spreads.
10. Toggle `Show Heat Map` to show risky cells near smoke/fire.
11. Tap `Pause Simulation`, then manually edit a wall, exit, smoke, or fire cell to show dynamic replanning.
12. Tap `Reposition Grid` to demonstrate that the grid can be placed again in AR.
13. Mention that the Unity Editor fallback works with `G` or `Spawn Editor Grid`, so the pathfinding and fire logic can be tested without a phone.

Short explanation to say during the demo:

SafeRoute AR turns a detected tabletop into an editable evacuation grid. People route to the lowest-risk reachable exit using A* pathfinding. Walls and fire block movement, smoke increases cost, and cells near fire become dangerous. As fire spreads every two seconds, the app recalculates routes and warns when no safe route exists.
