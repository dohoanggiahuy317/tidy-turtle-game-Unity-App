# Game Proposal - Turtle Cleanup Crew

**Team Scooby Doo**  
Tomer Osmo, Khoa Nguyen, Lam Do, JaWeee Do  
**Course:** CS314 - Game Design – Dr. Flannery Currin  
**Date:** March 12, 2025  

---

### Table of Contents


- [Game Proposal - Turtle Cleanup Crew](#game-proposal---turtle-cleanup-crew)
    - [Table of Contents](#table-of-contents)
    - [Images](#images)
    - [Game Summary](#game-summary)
    - [Similar games](#similar-games)
    - [Essential Experience and Theme](#essential-experience-and-theme)
    - [Innovative Mechanics](#innovative-mechanics)
    - [Four Tetrads](#four-tetrads)
    - [Potential balance issues and Solutions](#potential-balance-issues-and-solutions)
    - [Motivation](#motivation)
    - [Level Design](#level-design)

### Images

Below are images from the `md_assets` folder used for illustration and reference:

![Screenshot 2025-05-22 at 10.56.17 AM](md_assets/Screenshot%202025-05-22%20at%2010.56.17%E2%80%AFAM.png)

![Screenshot 2025-05-22 at 10.56.23 AM](md_assets/Screenshot%202025-05-22%20at%2010.56.23%E2%80%AFAM.png)

![Screenshot 2025-05-22 at 10.56.40 AM](md_assets/Screenshot%202025-05-22%20at%2010.56.40%E2%80%AFAM.png)

### Game Summary
A cooperative 2D puzzle game where two turtles team up to clean the ocean by sorting trash into the correct bins. The game takes place on a grid-based map (discrete spaces) with multiple levels. To win a level, players must solve puzzles by pushing waste boxes into the appropriate recycle or trash bins, clearing the area from trash. Alongside waste boxes, additional elements like oil spills and whirlpool squares introduce challenges, adding variety and excitement to the gameplay.



### Similar games

Our game is most similar to the game named “Sokoban”, which is a classic puzzle game where players push boxes to designated spots in a grid-based environment. However, “Sokoban” is not a cooperative game so in this aspect our game is different. Another game that is very similar to ours is “Fireboy and Watergirl” as both are cooperative puzzle games where players control two characters with distinct roles which require teamwork to solve challenges. Both games feature interactive environments that demand strategic movement and coordination to reach the goal. However, our game focuses on sorting trash into bins while “Fireboy and Watergirl” navigate elemental hazards. In terms of game perspective, Turtle Cleanup Crew is a top-down puzzle game whereas Fireboy and Watergirl is a 2D side-scrolling platformer. In addition, our game introduces unique mechanics like oil spills and whirlpool squares which is something that the two similar games do not have.


### Essential Experience and Theme

The essential experience of our game is being a turtle living in the ocean, working with a fellow turtle to clean up the environment. We want players to feel deep in the role of these turtles, navigate their world and face the challenges that pollution creates. The experience is mainly about teamwork as players must communicate, plan, and move strategically to push trash into the correct bins. Each level encourages players to think like turtles, considering their limited movement options and finding clever ways to overcome obstacles like oil spills and tornado squares. By creating moments where players succeed (winning a level and clearing the ocean from trash) through cooperation and smart decision-making, we want the essential experience to provide a sense of accomplishment and connection to the turtle world. 

The theme of our game is environmental responsibility and the impact of human actions on the creator's life, especially turtles. Through the experience of being turtles in the game, the users understand the importance of protecting the environment. The presence of waste boxes, oil spills, and other elements reflects the difficulties animals face in polluted environments. By solving these puzzles and cleaning the ocean in each level, players experience how small actions like sorting trash correctly can make a meaningful difference for the creatures living there (and also for human beings). In our game, this theme will be conveyed through the main idea of the game, which is two turtles that work together to clean all the waste from their world by sorting it into the right bins. (recycle bins or trash bins)

### Innovative Mechanics

Puzzle games often involve different mechanics that define the game. For example, Portal 2’s mechanics revolve completely around using portals in creative ways to get objects to places to complete the level. 

**Colored, Labeled Boxes:** Looking to collaborative games for inspiration, we see that Fireboy and Watergirl include pressure plates that only Fireboy or Watergirl can step on to open the door for the other player. We felt like this would improve communication between players, and encourage collaboration, so we took inspiration from this and designed mechanics that only one player can do and not the other. We decided to implement this mechanic in our boxes, using 2 dimensions: colors and symbols.

- **Color:** Boxes are colored either green or blue. This means that only one player is still able to push the boxes, and if the boxes are lined up in a line (blue green blue, for example), the player in control of the blue turtle will have to move the blue box first before the other player can move the green box. This encourages collaboration.
Symbols: We also plan on putting symbols on top of each box. For example, a box would have a picture of a plastic bottle on it. Since most plastic is not recyclable, this would go under landfill. We would then have a box with a picture of cardboard on it. Since cardboard is recyclable, this would go into the recycling bin. This is a mechanic that we think really defines the game, as besides solving puzzles, players also learn about which product belongs in which bin.

- **Whirlpool Squares:** Taking inspiration from games like chutes and ladders, we think adding whirlpool squares will add a new layer to the traditional puzzle game. This allows us to design squares that cannot be reached through normal means of moving, but can only be accessed by launching themselves into a tornado. This allows for more creative level design (maybe one turtle has to launch themselves and get trapped on purpose between boxes to win the level). 
Oil Spills: Continuing our theme of raising awareness about environmental issues, we have oil spill squares. Oil spills only let turtles move in one direction. Like tornado squares, this allows for more interesting movement patterns and the creation of more interesting puzzles. Because oil spills are “annoying” to work with, this will also reinforce the negative environmental impacts of oil spills for players.

- **Consumable Power up:** In conjunction with our boxes, we decided to add humans as a consumable power up. Humans (symbolized by cartoonish smiling faces) can be “picked up” by any turtle, and can help the turtle push a row of boxes of any color by 1 square in a desired position (with the caveat that the first square has to match that turtle’s color). Because it is a one-time-use consumable and because of the color restraint, players have to be deliberate with when to use their powerup, and decide whether it is better for the player controlling the blue, or the green turtle, to pick up the power-up. 

### Four Tetrads

1. Mechanics

    The core mechanic of our game is cooperative puzzle-solving within a grid-based environment. Players control two turtles, each able to move independently using WASD (Player 1) and arrow keys (Player 2). Both players must strategically push trash boxes into the correct disposal bins (e.g., recycling or regular trash) to complete each level. Boxes follow simple pushing physics, and turtles can only push one box at a time into empty spaces. More details on mechanics are included in the Innovative Mechanics section above.
2. Story
   
    The narrative revolves around two turtles confronted with an increasingly polluted ocean environment. Driven by the urgent need to reclaim their natural habitat, the turtles set out on a mission to clean the ocean by correctly sorting waste into recycling and trash bins. This narrative not only provides an engaging context for gameplay but also conveys the importance of environmental responsibility. As players progress through the levels, the story emphasizes how collective actions significantly improve the health of the oceanic ecosystem.
    
    To further highlight the environmental message, the game will feature dialogue interactions between the turtles. These conversations will reinforce the significance of cleaning the ocean, educating players on pollution’s effects and encouraging sustainable actions. Dialogue may include reactions to obstacles, motivational exchanges between the turtles, or facts about ocean pollution to deepen player engagement with the game’s theme.
3. Aesthetics

    Our main theme for the game is beach and turtles. There is a reasonable number of game assets on this theme on itch.io. The platform has a lot of game elements and clear licensing conditions. Since this is a two-player game, it should be easy to distinguish which turtle is controlled by whom. For now, we have one green turtle and one blue turtle, although this may change if we find a better approach. The color palette should reflect the theme of the beach: blue (ocean), beige (sand), white (bright!), and green (turtle). Then, game objects must be clear: which turtle can move which boxes (defined by color), where boxes should go (defined by signs on boxes), timer, collectibles, hazards, etc. All in all, our general design will be bubbly and fun!

4. Technology

    The game will be developed using the Unity engine, chosen for its flexibility in handling 2D grid-based puzzles and its strong support for rapid prototyping. Controls are tailored for local multiplayer, supporting cooperative gameplay through intuitive keyboard inputs (WASD and Arrow Keys). We believe that this game's architecture can also allow for potential expansions like online multiplayer.

### Potential balance issues and Solutions

1. Fairness
    
    Potential balance issue: Since our game involves cooperation between two players, there’s a risk that one player may have an easier role while the other has a harder one. For example, one turtle may have to deal with more obstacles like oil spills or tornado squares.

    Solution: We can design the game so that both turtles face different but equally challenging tasks. For example, the two turtles will have different colors and they will be able to push only the waste boxes that match their color.

2. Challenge vs. Success

    Potential balance issue: If the puzzles are too easy, players might get bored. If they’re too hard, players might feel frustrated and give up.

    Solution: We can gradually increase the difficulty with each level. Early levels will introduce the core mechanics in a simple way, while later levels will add more complex obstacles that will make the puzzle harder to solve.

3. Head vs. Hands

    Potential balance issue: our game is mostly focused on thinking through puzzles and it may feel slow and less exciting since no physical skills needed.

    Solution: We can have a good balance by combining strategic thinking with manageable movement-based tasks. For example, the players will need to react quickly to some obstacles and since it’s a two player game it will require coordination between the users in regard to moving around and using the keyboard efficiently.

4. Competition vs. Cooperation
    
    Potential balance issue: Since our game is co-op, players may feel like they have no way to compete or measure their individual performance.

    Solution: While the main focus is teamwork, we could add a scoring system that tracks individual contributions. This can add a light competitive element while still encouraging cooperation. However, the competition is built into the game as both players compete against a shared enemy, so we might decide that there is no need to add an extra feature.

5. Game Length
    
    Potential balance issue: If levels are too short, players might not feel challenged. If they are too long, players may lose interest.

    Solution: We can design each level to last about 3 to 5 minutes, with increasing difficulty to keep players engaged. Higher levels might take more time since we plan on making them difficult.


6. Rewards and Punishments

    Potential balance issue: If we don’t reward players properly, they may feel less motivated. Similarly, if punishments are too harsh players may become frustrated.

    Solution: We can reward players with praise messages, points, and possibly unlockable cosmetic features for the turtles. We should also increase the rewards as the challenge increases. Punishments could be something like losing points for pushing boxes into the wrong bin. Those should be fair and within the control of the player so they can fix their mistakes and avoid punishments. 

### Motivation

We structure our game around three mental needs: competence (the player wants to feel good about themselves), autonomy (the player wants to feel free to do things their own way), and relatedness (the player feels connected to others). 

Firstly, when players engage intellectually with a puzzle, they will likely naturally feel a sense of competence. The puzzle nature of our game provides intrinsic motivation for those who enjoy problem solving. There are two possible approaches that we can incorporate in the game for extrinsic motivation: a star(fish) system or a progressively cleaner (less trash) interface. Star systems are quite common in games involving multiple levels. If a player is playing for fun, they can just ignore the stars. Otherwise, if they want to complete the game to the fullest, they can try to solve puzzles in the shortest amount of time and earn more stars. There is a lot of satisfaction in opening a level menu and seeing all three stars. Thinking ahead to the showcase, we might need a way to reset progress when a player leaves and another comes. One more fun way to promote extrinsic motivation is when a player completes a level, trash in the background starts to clear up. We anticipate this will be reflected in the level menu. So when the player first starts the game, there is a lot of trash in the background and gradually the trash gets cleared up as the player gets through levels. Accompanied with the right animation and sound effects, this will be very satisfying!

Secondly, autonomy, the player should feel like they are free to approach the problem and come up with their own solution. We anticipate there would be many ways to solve a puzzle, and will take note of it throughout designing and playtesting. At the showcase, if a solo player shows up and one of us should play with them, it is important that we do not dominate the gameplay experience. We might nudge them gently in the right direction if they are stuck, but mainly we will focus on encouragement and following their lead, or ideally pair new players together. This way, the sense of autonomy is preserved.

Lastly, the nature of our two-player cooperative game is great for relatedness. Those coming with friends, which is very likely in Slayter where people meet up and hang out, will be intrinsically motivated to play a two-player game to share quality time with their friends. This might be optimistic, but we can hope that when we pair strangers together, they will be extrinsically motivated to work well together through the game, and hopefully make a new friend by the end of the game!

### Level Design

The core challenge in the game is solving increasingly complex puzzles that require critical thinking and teamwork. As the game progresses, the difficulty ramps up by introducing more obstacles and hazards, demanding better communication and problem-solving skills from players.




