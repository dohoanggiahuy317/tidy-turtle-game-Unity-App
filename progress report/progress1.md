# Progress Report 1

## Summarize proposed goals and prior feedback

1. **What goals did you originally plan to meet by this deadline? How did you delegate tasks to meet those goals?**

Referring back to our Game Proposal (3/14), these are tasks we wanted to finish by the first sprint (4/4):

| Task                                        | Assigned To |
| ------------------------------------------- | ----------- |
| Basic player movement (WASD & arrow keys)   | JaWeee      |
| Basic box pushing mechanic                  | JaWeee      |
| UI Wireframe & HUD elements in Figma        | Lam         |
| Game environment and menu screen sketches   | Lam         |
| 2D sprites and background assets            | Lam, Tomer  |
| Level design on paper                       | Khoa, Tomer |
| Unity scene implementation for level design | Khoa, Tomer |
| Background music & sound effects            | JaWeee      |

2. **What feedback did you receive on your proposal? How did you incorporate that feedback?**

This is the feedback we received on the proposal:

> **Completeness of description: 20/20**
>
> Theme/essential experience is communicated clearly.
>
> Very good, comprehensive descriptions of mechanics and other elements in the tetrad. Good thought into balance and players' motivations, clearly connecting to the reading. Small note about artwork: generally, I support paying artists for their work, but in this class, I want to make sure groups have equitable access to assets. If a friend is willing to volunteer work for credit on your game, that is fantastic. But I would not want anyone to feel that their game is disadvantaged because they cannot pay to commission custom artwork.
>
> As you think about balancing your game and ensuring puzzles are not too one-sided, you might think about whether/how much random generation might help make the game more replayable/add more levels. This can get tricky because ideally you would want to be able to verify that a puzzle can be solved and have some idea of how difficult it will be which can limit how much control you are willing to give up, but having some variety might be worth playing with at least a little bit.
>
> **Timeline & responsibilities: 10/10**
>
> It's great that you delegated specific responsibilities for each member for each sprint. It makes a lot of sense to have more specific, concrete goals for the earlier sprints and a general sense of goals for the later sprints at this point.
>
> **Sketch: 10/10**
>
> You include some sketches that help illustrate what the core of the game will look like. I have some questions about the tutorial levels, which I will get into a bit in the level/mode design section.
>
> **Level/mode design: 9/10**
>
> I like the idea of the tutorial levels, but this seems to conflict a little bit with the idea of allowing players to choose any level to start -- what if a player starts at level 5 but then does not know how any of the mechanics work?
>
> It was also not entirely clear to me whether the tutorial levels are levels 1-4 or separate. If there is only one "real" level, that may feel pretty limiting. But if there are brief tutorials introducing new hazards/powerups followed by a level that uses that + previously introduced mechanics, that seems like more of a fleshed out game.

**How we address feedback received:**

- **Ensure all assets are free. No paid assets in the course.**

  We put a filter on itch.io to only look at free assets. We consider options lean more towards creating our own graphics when possible: recreate assets on Piskel, draw our own menu and level background in Procreate.

- **Think about how to balance the game and make it more replayable with tactics like random generation or adding more levels.**

  As for the initial stage of development, we are focusing more on building 5 concrete rounds, each consisting of a tutorial followed by a carefully designed puzzle. We are putting a lot of thoughts into creating fun puzzles that is challenging enough to solve and also allow for multiple ways to solve. For now, we want to maintain control over the player's experience. Random generation is a possibility we will put at the back of our mind, but for now, it's not a priority. As for adding levels, that is an amazing idea. After we get to a minimum playable version at the end of the next sprint, if there are not major problems, it would be great to add more levels to expand the game.

- **Address the conflict between allowing the player to choose any level and introducing new mechanics (oil spill, whirlwind, teleport portal, power-up). The concern is that if a player jumps straight to level 5, they might miss tutorials on how elements work.**

  We decide to go with the traditional way of locking higher levels, only allowing access to those after the player has completed all levels that come before. After the player finishes one round, our flow now is that we move the player back out to the level selection screen, show the animation that trash is disappearing from the background, and let the player clicks on the next round. When the player selects a round, the tutorial will pop up first, with an option to skip (sometimes tutorials can be annoying), and then the real puzzle will begin. In the proposal, our sketches were for the tutorials that precede each actual round. In this sprint, we have completed the designs for three actual puzzles on paper. We have also polished the designs of the tutorial levels.

## Evaluate progress made since proposal

**1. Which of the goals you outlined for this point in your initial proposal have been met? Which have you made progress toward but not yet met?**

The task list from the last section is copied here, with the status of those tasks:

| Task                                        | Assigned To | Status                       |
| ------------------------------------------- | ----------- | ---------------------------- |
| Basic player movement (WASD & arrow keys)   | JaWeee      | 🟢 Done                      |
| Basic box pushing mechanic                  | JaWeee      | 🟢 Done                      |
| UI Wireframe & HUD elements in Figma        | Lam         | 🟢 Done                      |
| Game environment and menu screen sketches   | Lam         | 🟢 Done                      |
| 2D sprites and background assets            | Lam, Tomer  | 🟠 Progress made             |
| Level design on paper                       | Khoa, Tomer | 🟢 Done                      |
| Unity scene implementation for level design | Khoa, Tomer | 🟠 Progress made             |
| Background music & sound effects            | JaWeee      | 🟡 Delayed until next sprint |

While working on the project, we have made some modifications to the tasks above. Changes include fleshing out the tasks into smaller actionable steps, adding more tasks, some switch-ups in responsibility. The table below reflects the tasks as they appear on our Trello board:

| Task ID | Task Description                                                     | Assigned To  | Status   |
| ------: | -------------------------------------------------------------------- | ------------ | -------- |
|      #1 | Basic player movement (WASD & arrow keys)                            | JaWeee       | 🟢 Done  |
|      #2 | Basic box pushing mechanic                                           | JaWeee       | 🟢 Done  |
|      #4 | Sketch menu and game screen                                          | Lam          | 🟢 Done  |
|      #5 | Find character, box, UI button, and tilemap asset                    | Lam          | 🟢 Done  |
|      #8 | Level 1, 2, 3 design on paper                                        | Tomer        | 🟢 Done  |
|      #9 | Clean up the Assets folder                                           | Khoa         | 🟢 Done  |
|     #10 | Create Programmable and Customizable Grid + template class for tiles | Khoa, JaWeee | 🟢 Done  |
|     #12 | Slice Tilemap                                                        | Khoa         | 🟢 Done  |
|     #13 | Finish Character Animation                                           | JaWeee       | 🟢 Done  |
|     #14 | Initialize grid objects from txt files                               | JaWeee       | 🟢 Done  |
|      #6 | Level 5 design on paper and Unity Implementation                     | Khoa         | 🟠 To Do |
|      #7 | Background music & sound effects                                     | JaWeee       | 🟠 To Do |

We exceeded our expectations in some tasks. For example, we improvised a quick way to transfer our level designs into Unity using .txt files. This sprint sets a strong foundation for our project by getting basic mechanics and materials into place. Next steps in development would be more manageable thanks to this strong foundation.

3. **What strategies have been working well for your group? What successes have you had?**

We have been communicating efficiently. We have a Google Chat that is very active, with team members pinging regularly when they are stuck or do not understand certain aspects of the game. The biggest difference-maker in terms of communication for our group has been our well-labeled Trello board. We have Task ID's, or "ticket numbers, for each task we have to do, no matter how small (e.g we had "clean up assets folder" as #9). The ticket number is referenced whenever someone has a problem with their task, or if someone wants to check in on the progress of a certain task. This made it very clear to what someone was referring to, and also made wiring this report a lot easier as we could see all the progress we have completed throughout the sprint.

Because we all have different schedules, we all stay back after class for about 10-15 minutes to talk about our progress and clear up any miscommunications as well as talk about what we would do that night and the next day. Because we've done this after essentially every class, we have been having a lot of success with communication and everyone knows what their responsibilities are, as well as what other people are up to as well.

4. **Did you run into any issues in the first part of this project? What were those issues? What have you done to try to address them?**

One issue we frequently ran into for the first part of this project is the inner workings of our mechanics. We all had the same idea for the big picture, but when implementing and designing the levels, there were edge cases that came up that would make our previous conceptions of the mechanics ambiguous. For example, when Tomer was designing a level with whirlpools, he was confused on what would happen if there was an object (either turtle or box) on the whirlpool itself, and the other turtle tried to enter it. Would it displace the turtle/box that was originally on the whirlpool? Would they be on the same square? Or would the teleportation place the turtle in a different square?

Because this is a group game, this makes it more difficult, as different team members had different solutions to the problem. For example, Jawee thought about getting rid of whirlpools altogether, while Khoa said if you land on a tile with a box, you would destroy it, and if you land on a title with a turtle, you would displace it. This was not our only disagreement, and we had to sit down each time and realign our vision for these edge cases so the level design and the code implementation can be consistent with one another. We think this is a natural process for the development of a game and have been dealing with the issue pretty well.

## Set/refine goals for next checkpoint

1. **What were your original goals for the next checkpoint?**

Referring back to our Game Proposal (3/14), these are tasks we wanted to finish by the second sprint (4/14):

_Overarching goal: Get the game ready for a minimum playable version for in-class demo._

| Task                                                | Assigned To |
| --------------------------------------------------- | ----------- |
| Additional mechanics: Colored boxes, Power ups, etc | JaWeee, Lam |
| At least two playable levels in Unity               | Khoa, Tomer |
| Animation for player and graphics for game elements | Tomer       |
| UI elements and main menu in Unity                  | Lam         |
| Working web build                                   | Everyone    |

2. **Do you need to modify those original goals? If so, what are your new goals?**

Based on our progress so far, we can now propose a more detailed set of tasks:

UI:

- Complete the main menu and level menu scenes that lead up to gameplay scene.
- Implement HUDs and UI buttons in-game (reset button, possibly settings for music volume)

Assets:

- Finish sprites for all tile types (oil spill, teleporation gate, colored boxes, bin sorting)
- Have sound effects for actions and background music completed
- Have animations for turtle moving and boxes pushing completed

Level Design:

- Complete level design for all levels
- Refine level design (we think more iterations will lead to better design, then user gameplay experience)

Unity Implementation:

- Have all tutorial levels and at least one complete level implemented in Unity
- Implement all game mechanics: colored boxes, trash sorting, powerups, teleporation gates (previously whirlpools)

## Outline plans to meet goals

**What tasks are required to meet the goals you have for your next checkpoint? How are you delegating those tasks? Who is responsible for what?**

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
