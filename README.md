Game Title: Grappling Game

Description: 3D platformer where the player utilizes a grappling gun to climb a dangerous tower and defeat the king of the hill.

Team Members: Dylan, Hazel, Jeremy

Roles: 
- Jeremy: Lead Gameplay Programmer
- Lucas: Lead Animator and Level Design
- Dylan: Concept Artist and UI Design

Current Status:
Foundation of the game has begun, we are currently organizing base project and preparing to integrate the required scripts, materials, UI, designs, animations, mechanics, etc.

How to play
Extract the Windows build, launch the game's executable, and select Play Game. Climb the tower, collect all five coins to reach 50 points and win, fight the final boss to collect the final coin. If you lose, select Retry. To open the source project, use Unity 6000.0.62f1 and open Assets/Scenes/Final Project.unity.
Controls
| WASD or arrow keys | Move |
| Mouse | Look and aim |
| Space | Jump |
| Left Shift (hold) | Sprint |
| E | Dash |
| Right mouse button | Fire grapple |
| Left mouse button | Throw / attack |
| Esc | Pause / resume |

| Pattern | Scripts | What it does | Built by |

| Singleton | GameManager.cs | Keeps one shared game manager across scene loads and destroys duplicates. | Jeremy |
| Observer | Coin.cs, GameManager.cs, ScoreUI.cs, GameUI.cs | Coin collection raises an event. The manager broadcasts score and game-state changes to the UI. Subscribers unsubscribe in OnDisable. | Jeremy |
| State Machine | GameState.cs, GameManager.cs, PlayerController.cs | The submitted-code snapshot uses enum-based transitions for playing, pause, and game outcomes, and for player movement, attack, hurt, and death. | Jeremy |
| Object Pool | Throwing.cs, ProjectileAddon.cs | Pre-creates 24 projectiles, reactivates them for throws, and deactivates them on collision or timeout so they can be reused. | Jeremy |

Credits:
Sound - [Royalty](https://pixabay.com/) Cutscene sounds from Avengers: Age Of Ultron

Models - Tower, Rock, Half Crescent Moon platform all made by Lucas

Mechanic reference videos - 
https://youtu.be/7fdSYc8WElo?si=4viTPhjGZcfhoHQC
https://youtu.be/QRYGrCWumFw?si=pMxIDuTTEwuGjpjD
https://youtu.be/8nENcDnxeVE?si=WkSw2wimXmyHN0XC
https://youtu.be/TYzZsBl3OI0?si=irXKKxDbc9VXwbmk
https://youtu.be/F20Sr5FlUlE?si=4Ma_6_VnshF-wkud
https://youtu.be/w6lc8svzBms?si=aJS4Ipd9COHbYmWs
https://www.youtube.com/watch?v=ztJPnBpae_0
https://www.youtube.com/watch?v=UDY0edZZSdo


What worked: Grappling and dashing gave players two ways to cross the level, and the projectile pool let them keep throwing without creating a new object for every shot.
What didn't: The boss entrance animation and the camera initially moved together, which made the shot drift. Separating the low-angle camera from the boss's moving parent fixed the framing.
What we'd add next: More enemy variety, clearer cues for grappleable surfaces, and more time to balance the level with first-time players. Jim will return in 2.0.
