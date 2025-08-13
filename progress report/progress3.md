# Progress Report 3

## Summarize proposed goals and prior feedback

1. **What goals did you originally plan to meet by this deadline? How did you delegate tasks to meet those goals?**

Referring back to our second Progress Report, these are tasks we wanted to finish by the third sprint:

| **Task**                                                           | **Assigned To**  |
| ------------------------------------------------------------------ | ---------------- |
| Test levels for playability and difficulty                         | Khoa, Huy        |
| Implement level 1,2,3,5 in Unity                                   | Khoa             |
| Integrate aesthetic sand background patterns in .txt (levels 1-5)  | Khoa             |
| Design and implement texts for tutorial (e.g use WASD to move)     | Tomer and Jaweee |
| Implement camera zooming on tutorial levels                        | Tomer and Jaweee |
| Design level 6-10 on paper                                         | Tomer            |
| Implement level 6-10 in Unity                                      | Tomer            |
| Integrate aesthetic sand background patterns in .txt (levels 6-10) | Tomer            |
| Design in-game background                                          | Lam              |
| Finalize menu background (possible tutorial button)                | Lam              |
| Integrate 2D turtle animations                                     | Lam              |
| Remake levels menu to allow for 5 more levels                      | Lam              |
| Sound effects and background music integration                     | JaWeee           |
| Web build                                                          | Everyone         |
| Prepare demo showcase presentation                                 | Everyone         |

2. **What feedback did you receive on your last progress report? How did you incorporate that feedback?**

- Spencer Brooks:
  - Color should not be the sole indicator of the two different turtles
  - Make trash sorting more intuitive
- Dr. Currin:
  - Make sure to document the specific assets you use in an assets.md file as you go so you don't have to scramble to cite everything at the end (include links to the specific assets/bundles used)
  - Add something when sorting trash wrong  
  - Presenting tutorial levels in a couple different ways
- Classmates:
  - Add music to the game 
  - Add explanation to the tutorial
  - Instructions at the first page

How we address them:

Spencer Brooks:

1. Feedback on the turtle

We edited our turtles. Instead of having brown shell, and only the body of the turtles differ (one green and one blue),
now the whole turtle is blue / green (darker shade on the shell and lighter shade on the body). Also, there are patterns on the green turtle's shell. But the blue turtle's shell is plain. That incorporates Spencer Brooks' feedback that we can change the silhouette of the turtle as the second "dimension" of differentiation between the two characters.

2. Feedback on trash

We stand by our grounds that the essential experience of the game is making the players think about where to put the trash, recycling and non-recycling.

We make icon of the trash (foam cup, ceramic mug, paper bag, glass bottle) stand out more on the trash background. We do that by no longer blending the colors of the turltes of these trash icons to the box background color. Those trash icons keep their colors as their original items.

Then on the tutorial level, we make it very clear what trash goes where in the instructions. Also, in all game levels, there is a "?" button (we call it an in-game cheat sheet) that reminds players of character controls and what trash goes where.

That should make sorting trash a bit easier for the player, with guidance, but they still have to think about it (exactly what we want).


Dr. Currin:

1. Feedback on documenting assets.md:

We filled up our assets.md with documentation of the specific assets we use and in addition as the feedback suggested we included links to  the specific assets/bundles used. We also discussed within the team this issue and decided based on Dr. Currin's feedback to document the use of the asset and attach a link to the asset/bundle as we go so we don't need to find everything at the end. We all agreed to that and we think it's a better practice.

2. Feedback on what happens when sorting trash in a wrong way:

We talked about this feedback in our meetings, and decided to stand by our ground that our game should not punish/stress our players by hurting their score or time to solve the puzzle. We believe that this is a relaxing game and should be as such. We don't really want our players to be shouting at their friends and getting frustrated when playing. In terms of printing something like "this is the wrong trash", we covered that in detail in our tutorial levels and have all the instructions there. We also think that the current indicator (the trash blocking the bin itself) is enough to reinforce the fact that it is the wrong trash, since the box is not behaving as expected. Since we forcing the players to play the tutorial levels, there wouldn't be a situation where players don't know where trash should go, and we also have the "?" in case they forget.

3. Feedback on presenting tutorial levels in a couple different ways:

We talked this feedback into account in a very serious way after the class demos, and decided to have one big tutorial level (which level 1 maps to), and have all the tutorial levels in one scene with all the necessary instructions for the players to figure out how to play our game. We think that this new way of presentng the tutorial levels is super useful and convenient, this enables the player to get the essential experience of collaboration and trash sorting from the get go, without them feeling like they are forced to play the game. 

Classmates:

1. Feedback on adding music to the game:

We incorperated this feedback right when we received it, and we could not agree more. We implemented a great background music that made the game feel much more lively as the feedback suggested. We think this also matches the theme of our game.

2. Feedback on adding explanation to the tutorial:

We took this feedback into account and talked about it extensively in our meetings. We know that the tutorial levels are crucial for our game and that is why we came up with a decision to have one big tutorial level that is detailed with instructions and developed gradually as the player have success in the tutorial. This feedback has been addressed and now our tutorial levels have a decent amount of instructions in the background as to not impede gameplay.

3. Feedback on adding instructions at the first page:

We thought about this feedback, and decided that it would be the best to have tutorials levels with good instructions rather than insturctions at the first page since the game is not too complex. It is easier for players to learn the game as the they go through playing the tutorial level rather than just reading the instructions.


## Evaluate progress made since last progress report

1. **Which of the goals you outlined for this point in your last progress report have been met? Which have you made progress toward but not yet met?**

| **Task**                                                           | **Assigned To**  | **Status**     |
| ------------------------------------------------------------------ | ---------------- | -------------- |
| Test levels for playability and difficulty                         | Khoa, Huy        | 🟢 Done        |
| Implement level 1,2,3,5 in Unity                                   | Khoa             | 🟢 Done        |
| Integrate aesthetic sand background patterns in .txt (levels 1-5)  | Khoa             | 🟢 Done        |
| Design and implement texts for tutorial (e.g use WASD to move)     | Tomer and Jaweee | 🟢 Done        |
| Implement camera zooming on tutorial levels                        | Tomer and Jaweee | 🟢 Done        |
| Design level 6-10 on paper                                         | Tomer            | 🟢 Done        |
| Implement level 6-10 in Unity                                      | Tomer            | 🟢 Done        |
| Integrate aesthetic sand background patterns in .txt (levels 6-10) | Tomer            | 🟢 Done        |
| Design in-game background                                          | Lam              | 🟢 Done        |
| Finalize menu background (possible tutorial button)                | Lam              | 🟢 Done        |
| Integrate 2D turtle animations                                     | Lam              | 🟢 Done        |
| Remake levels menu to allow for 5 more levels                      | Lam              | 🟢 Done        |
| Sound effects and background music integration                     | JaWeee           | 🟠 In Progress |
| Web build                                                          | Everyone         | 🟢 Done        |
| Prepare demo showcase presentation                                 | Everyone         | 🟢 Done        |

While working on the project, we fleshed out tasks and add more features to our game to prepare for the showcase. The table below reflects the tasks as they appear on our Trello board:

| Task ID | Task Description                                         | Assigned To   | Status     |
| ------: | -------------------------------------------------------- | ------------- | ---------- |
|      #1 | Polish all assets                                        | Lam           | 🟢 Done    |
|      #2 | Design the rest of the levels on paper                   | Tomer, JaWeee | 🟢 Done    |
|      #3 | Implement all levels in Unity                            | Khoa, Tomer   | 🟢 Done    |
|      #4 | Aesthetically arrange tiles for all levels               | Khoa          | 🟢 Done    |
|      #5 | Make space for different trash box assets                | JaWeee        | 🟢 Done    |
|      #6 | Power-up mechanics update (use once)                     | JaWeee        | 🟢 Done    |
|      #7 | In-game + Tutorial background                            | Lam           | 🟢 Done    |
|      #8 | Remake level menu for 9 levels and implement lock levels | Lam           | 🟢 Done    |
|      #9 | In-game cheat-sheet pop-up and win game pop-up           | Lam           | 🟢 Done    |
|     #10 | Tutorial implementation & route to Level 1               | Khoa          | 🟢 Done    |
|     #11 | Different colors for different teleport gates            | Khoa          | 🟢 Done    |
|     #12 | Add unlocking levels & reset progress in settings button | Lam           | 🟢 Done    |
|     #13 | Border for each tile                                     | Khoa          | 🟢 Done    |
|     #14 | Sound effects (delayed to Sprint 4)                      | Tomer         | 🟡 Delayed |
|     #15 | Background music                                         | JaWeee, Lam   | 🟢 Done    |
|     #16 | “Win” Gate implementation                                | JaWeee        | 🟢 Done    |

2. **What strategies have been working well for your group? What successes have you had? Are you ready for the showcase?**

 We have been following multiple strategies that are wroking very well for us:

 1. Having all the tasks for each sprint presented on Trello with delegation to group members. It helps us stay on top of things and be stay organized in terms of both communication, scheduling and commits to our individual branches.
 
 2. Communicating productively in Gmail chat. This way, every group member is involved in the overall process and can ask questions if needed. It helps us stay connected and prevents any confusion from bubbling up.

 3. Requoring pull requests when pushing to main. This way we barely run into merge conflicts as thigns are super organized in each branch and it's clearer before we push if there will be any problem. This also enables us to keep the main branch "clean".

 4. Having weekly meetings to discuss feedback and goals. This strategy is the best practice we have. That way we listen closely to each other, to the feedback, to our game, and addressing all of those. It adds to the team chemistry and makes us better designers because we LISTEN.

 We are feeling excited for the showcase. We have put in the time and effort to make our game look the way it looks and we are excited to test the first-time user experience in the showcase to also get feedback. We have also implemeneted several different "experimental" levels at the end of our game that plays a bit differently (see levels 8 and 9). We want to get feedback on those levels specifically, and if we should implement more of them.

3. **Did you run into any issues in this part of this project? What were those issues? What have you done to try to address them?**

We ran into three different issues in this part of the project:

- The first one was making the background swappable. The way we addressed that is by doing extra research on how this thing is possible and that way we managed to have the desired outcome.

- The second was adding background music. It was a bit of a struggle, but thanks to Huy and Lam we managed to come up with a great music and implement it into Unity.

- The third was adding sound effects. We decided to push it back to the next sprint and focous on the necessary tasks for now in order to come as prepared as possible for the showcase. We also think the background music makes up for the "lack" of sound effects. We also think adding frames make it clear whenever the turtle moves, so sound effects are a lower priority.

## Set/refine goals for next checkpoint

1. **What were your original goals for the next checkpoint?**

Referring back to our game proposal, our original goals were vaguely defined:

After the showcase:

| **Task**                       | **Assigned To** |
| ------------------------------ | --------------- |
| Analyze playtester feedback    | Everyone        |
| Discuss goals for final sprint | Everyone        |

Last working sprint:

| **Task**                                | **Assigned To** |
| --------------------------------------- | --------------- |
| Accomplish goals set in previous report | Everyone        |
| Bug fixing and final playtesting        | Everyone        |
| Prepare and submit final web build      | Everyone        |

2. **Do you need to modify those original goals? If so, what are your new goals?**

We needed to modify those original goals to make sure our game was ready for the showcase. Our new goals are:
- Analyze playtester feedback from all different prespective
- Discuss how to address the feedback in the short sprint we have until the end
- Add sounds effects
- Add more setting option (volume of music, volume of sound effects)
- Add some storytelling elements (i.e. you are a team of turtles cleaning up the ocean kind of narrative)
- Improve the aestethics in places we think it's needed
- Fix bugs that come up in the showcase if any
- Playtest by us, friends and classmates to ensure game experience is as desired
- Submit the final web build and ensure it works as desired

We also had a few ambitious goals as well, though they were lower priority as we were also waiting for feedback from the game showcase to see if they are necessary. We plan on asking tissue testers at the showcase on their opinions on these as well. They are:
- add a timer and scoring system (unlikely, but if playtesters at the showcase suggest it in their feedback we can look into it) 
- add “distant mountains” (Schell’s term) in the background so the game feels more like a complete world (low priority) 


## Outline plans to meet goals

1. **What tasks are required to meet the goals you have for your next checkpoint?**

2. **How are you delegating those tasks? Who is responsible for what?**

| **Task**                                                            | **Assigned To** |
|---------------------------------------------------------------------|-----------------|
| Analyze playtester feedback from all perspectives                   |Tomer            |
| Discuss how to address key feedback in the short sprint             |Everyone         |
| Add sound effects to key game events                                |Tomer            |
| Add settings menu with music and sound effect volume control        |Lam              |
| Add short story/narrative to introduce the turtle cleanup theme     |Khoa             |
| Improve aesthetics where needed (UI, visuals, consistency)          |Khoa, Lam        |
| Fix any bugs found during the final showcase                        |JaWeee           |
| Playtest internally and with classmates/friends                     |Everyone         |
| Submit final WebGL build and ensure the link works                  |Everyone         |
| (Ambitious) Add timer and scoring system if requested by feedback   |Everyone         |
| (Ambitious) Add distant background mountains for a complete world   |Everyone         |
