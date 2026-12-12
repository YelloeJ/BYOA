# BYOA

This project uses Unity 6.2 (6000.2.8f1)

**Navigation**
</br>
The main working scene will be under **Assets/Scenes/StadiumPeople**.
The current scene looks empty as the scene will be spouted out to reso with alpha on, and players will be spawned into the scene eventually.
</br>
</br>
<img width="435" height="253" alt="Screenshot 2026-12-12 104755" src="https://github.com/user-attachments/assets/04d4674c-9868-4835-8c78-80ddf4fb1b7a" />
</br>
</br>
To test if it is working, you can drag the "wall avatars" folder under "Assets" and drag it into your own Desktop folder and click run. If it works fine, there should be players running around in a blank screen.
</br>
</br>
<img width="500" height="257" alt="Screenshot 2026-12-12 104838" src="https://github.com/user-attachments/assets/51a13485-04a0-4d43-b68f-d58aab323a26" />
</br>
</br>
**Game Objects in the scene**
</br>
</br>
<img width="383" height="305" alt="Screenshot 2026-12-12 100634" src="https://github.com/user-attachments/assets/7a5162cc-4787-4ae5-909d-2cfed69466d8" />
</br>
Main Camera
- Contains the spout sender script. Can edit the spout name if needed.

Game Manager
- Contains the spawning behaviours of the players, where whenever there is a new png added in to the specified folder, a new player will spawn. 
- The specified folder that the script watches is the "wall_avatars" you placed inside the Desktop folder. Get the avatar creator app/webpage to send the pngs to this folder. Or, if needed, you can edit the name or target destination of the pngs in this script too.
- Handles the main game sequence, resetting the player's positions whenever a goal is scored etc.
- Contains references to the player and spectator prefab. Double click on it to edit their settings or their behaviour scripts.

Stadium
- Contains the navmesh surface for the player agents to move around on
- Contains a rough 3d reference of the stadium background (hidden)

Boundaries
- Contains the box colliders to prevent the players or the soccer ball from going out of the field

Positions
- Contains the spawn positions of the players
- After adding or deleting new objects here, remember to add it's reference back to the GameManager as it uses their transform to determine the player spawn positions

Canvas
- Contains the Goal UI animation

**The player/spectator chracters**

</br>
<img width="970" height="453" alt="Screenshot 2026-12-12 104421" src="https://github.com/user-attachments/assets/c4f860ef-7fa7-464e-bdf0-5ae7c2a67058" />
</br>

You can find the player prefabs under "Assets/Prefabs" for the soccer player and spectator respectively. The prefabs contain the script for the movement behaviours and their meshes which you can edit or replace.

Also FYI, the player objects are 3d planes that are rigged and animated in blender. I'm not sure how different the new avatars will look like from this one but if it is really different you might need to import the Avatar.fbx under "Assets/3D Object" and edit the mesh and the UVs in Blender to match the new look. (ps. can ask zheng yew abt this part hahaha)
