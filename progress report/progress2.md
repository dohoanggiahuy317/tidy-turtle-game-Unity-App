# Progress Report 2

## Summarize proposed goals and prior feedback
1. What goals did you originally plan to meet by this deadline? How did you delegate tasks to meet those goals?

Referring back to our first Progress Report, these are tasks we wanted to finish by the second sprint:

| Task Description                                                                           | Assigned To  |
| ------------------------------------------------------------------------------------------ | ------------ |
| Look for assets for oil spill, whirlwind, colored boxes and put on the right kind of trash | Lam          |
| Implement the main menu and level menu scenes that lead up to gameplay scene in Unity      | Lam          |
| Find sound effects for turtle moving, boxes being pushed, sound of waves                   | Lam, Khoa    |
| Implement the reset button and the pause button in Unity                                   | Khoa         |
| Implement all tutorials levels and at least one complete level in Unity                    | Khoa, JaWeee |
| Implement colored boxes, powerups and teleportation gates (previously whirlpools)          | JaWeee       |
| Compose music for the game                                                                 | JaWeee       |
| Finish level design                                                                        | Tomer        |
| Playtest and iterate level design to make sure puzzles are fun                             | Tomer        |
| Apply tilemap assets onto grid in Unity                                                    | Tomer        |

2. What feedback did you receive on your last progress report? How did you incorporate that feedback?

We identified the following feedback as being relevant to our project and progress this sprint:
- Think about what you want to get feedback on in the demo -- if you want feedback on the different types of tiles, it might make sense to focus on getting level 3 ready for the demo even if levels 1 and 2 are not complete yet, for example.

How we adressed this feedback:

**Think about what you want to get feedback on in the demo**
We decided to incorporate this feedback into our sprint by designing one level with every mechanic available (can be selected from level 5 of the level menu). This also meant that we had to finish developing all mechanics code-wise. We had 5 levels designed before this but decided to implement this specific level because we thought it showcases the unique mechanics and the collaboration aspect of the game well.

**It might make sense to focus on getting level 3 ready for the demo even if levels 1 and 2 are not complete yet, for example.**
We also decided that we wanted feedback on the way we implement tutorials, since that was a frequent topic of contention for our team during sprint meetings. We decided that we would provide one example of a tutorial implementation to give playtesters a sense of how the tutorial should look like/

## Evaluate progress made since last progress report
1. Which of the goals you outlined for this point in your last progress report have been met? Which have you made progress toward but not yet met?

| **Task Description**                                                                       | **Assigned To**   | **Status**     |
|--------------------------------------------------------------------------------------------|-------------------|----------------|
| Look for assets for oil spill, whirlwind, colored boxes and put on the right kind of trash | Lam               | 🟢 Done        |
| Implement the main menu and level menu scenes that lead up to gameplay scene in Unity      | Lam               | 🟢 Done        |
| Find sound effects for turtle moving, boxes being pushed, sound of waves                   | Lam, Khoa         | 🟡 Delayed     |
| Implement the reset button and the pause button in Unity                                   | Khoa              | 🟢 Done        |
| Implement all tutorial levels and at least one complete level in Unity                     | Khoa, JaWeee      | 🟢 Done        |
| Implement colored boxes, powerups and teleportation gates (previously whirlpools)          | JaWeee            | 🟢 Done        |
| Compose music for the game                                                                 | JaWeee            | 🟡 Delayed     |
| Finish level design (Levels 1-5)                                                           | Tomer             | 🟢 Done        |
| Playtest and iterate level design to make sure puzzles are fun                             | Tomer             | 🟠 In Progress |
| Apply tilemap assets onto grid in Unity                                                    | Tomer             | 🟢 Done        |

We continued to exceed our expectations for most tasks. We clarified all edge cases for mechanics, making it so that level design is clearer and level designers would understand clearly interactions of game mechanics. General mechanic rules and edge cases were also documented within the ReadMe.

We also met our expectations for levels in Unity. We were able to implement all tutorial levels because we wanted feedback on the implementation of the tutorial. However, we were unable to make a designated tutorial menu that would lead to the tutorial levels, since the focus on the tutorial was a last minute change after our last meeting sprint. We decided to leave these in the main menu for the time being.

As for the game's UI designs, we were able to create a main menu and were able to program navigation that led from the menu to the game's main levels. We also found free spritemaps on Itch.io that had many different types of tiles and animations for turtles. We were able to leverage Unity to slice these sprite maps for use within our game. We also have a sprite map ready for turtle animation, though the code for animation has not been implemented.

For other assets in the game (e.g trash box, oil spills), we found art from Itch.io that would serve our purpose. We then used Adobe Photoshop and Piskel to make changes as needed to these sprites as needed. For example, we created different box types (recycling, landfill) by joining two sprites (trash sprites and box sprite) in Adobe Photoshop. We then had to change overlay types in photoshop to completely blend in our sprites because they came from different sources. We also used Piskel to draw the trash can and recycling bin for our game from scratch. A lot of work was put into the aesthetic because we wanted to maintain a coherent theme for the player, as we believe the aesthetics of a relaxing game contributes heavily to its essential experience.

We also decided to delay sound effects and music for the game as Jaweee wanted to focus on the game mechanics for this sprint and not the 

3. What strategies have been working well for your group? What successes have you had? Are you ready for your demo?

We have been working well as a whole. We have weekly sprint meetings every Tuesday and team members communicate regularly through Google Chat to see if there were any problems that may arise. We also updated our Trello board regularly with updates, and also put our meeting notes into Trello for easy reference. This was especially useful as Jawee developed game mechanics, we he was able to look back at things we discussed and remember how the team decided to handle edge cases. This was also useful to Khoa and Tomer when designing levels for the same reason. Besides these new updates, we continued our practices detailed in progress report 1, and were able to communicate often and clearly.

We are completely ready for the Game Demo, besides from the actual presentation itself which we are rehearsing for next Tuesday.


4. Did you run into any issues in this part of this project? What were those issues? What have you done to try to address them?

We ran into multiple issues while implementing the mechanics for the project. Unity and C# is new to us, and so figuring out the best ways to do things is still one of our struggles. We realized late that designing levels on a built in Unity tile map is better than generating tiles by themselves because it was easier for us to visualize what the map would look like. However, we already had the majority of our code for that part done, and so found it difficult to change as it would involve refactoring the entire code base. This does not affect the performance of the game, however, so did not require a solution but implementing levels and having correct aesthetic patterns in place would take more time.

Besides that, we also ran into problems relating to level menu navigation within Unity. We used Unity version 6000, but could not perform a web build. When we downgraded to Unity version 2022, the previous way we did navigation within the main menu did not work in the web build and the menu no longer linked with the levels. We were able to change the code to better match the version of Unity we are using and will now develop with Unity version 2022.

## Set/refine goals for next checkpoint
1. What were your original goals for the next checkpoint?
Referring back to our game proposal, our original goals were:

Overarching goal: Game is fully functional, polished and ready for showcase

| Task                                                | Assigned To |
| --------------------------------------------------- | ----------- |
| Additional mechanics: Colored boxes, Power ups, etc | JaWeee, Lam |
| At least two playable levels in Unity               | Khoa, Tomer |
| Animation for player and graphics for game elements | Tomer       |
| UI elements and main menu in Unity                  | Lam         |
| Working web build                                   | Everyone    |


2. Do you need to modify those original goals? If so, what are your new goals?

Based on our progress so far, we have a different set of goals ready. We have already finished implementing all game mechanics, so the focus would be on polishing the game's aesthetics, level design and playability testing. Our new set of goals reflects this.

### UI
- Finalize the main menu, level selection, and HUD elements.
- Implement instructions and zooming for tutorial levels.*

### Assets
- Complete all necessary tile sprites (e.g., oil spills, teleportation gates, colored boxes).
- Integrate 2D sprite animations for turtles.
- Add sound effects and background music.

### Level Design
- Create all required levels, including tutorial and main stages.
- Refine level layout, pacing and aesthetic based on Demo Day feedback.

### Unity Implementation
- Implement all designed levels within Unity.
- Ensure working web build for game showcase.


## Outline plans to meet goals
**What tasks are required to meet the goals you have for your next checkpoint? How are you delegating those tasks? Who is responsible for what?**
| **Task**                                                              | **Assigned To** |
|-----------------------------------------------------------------------|-----------------|
| Test levels for playability and difficulty                            | Khoa, Huy       |
| Implement level 1,2,3,5 in Unity                                      | Khoa            |
| Integrate aesthetic sand background patterns in .txt (levels 1-5)     | Khoa            |
| Design and implement texts for tutorial (e.g use WASD to move)        | Tomer and Jaweee|
| Implement camera zooming on tutorial levels                           | Tomer and Jaweee|
| Design level 6-10 on paper                                            | Tomer           |
| Implement level 6-10 in Unity                                         | Tomer           |
| Integrate aesthetic sand background patterns in .txt (levels 6-10)    | Tomer           |
| Design in-game background                                             | Lam             |
| Finalize menu background (possible tutorial button)                   | Lam             |
| Integrate 2D turtle animations                                        | Lam             |
| Remake levels menu to allow for 5 more levels                         | Lam             |
| Sound effects and background music integration                        | JaWeee          |
| Web build                                                             | Everyone        |
| Prepare demo showcase presentation                                    | Everyone        |


*We will have a meeting to discuss how we should implement our tutorial levels after Demo Day (because our Demo Day question is on the best way to implement a tutorial) and add more specific goals regarding this.
