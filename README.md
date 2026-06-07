# Anyu2cool - Fighting Game

A 2D fighting game built with Unity featuring iconic characters with special abilities.

## Features

### Game Mechanics
- Movement and jumping
- Damage system with knockback
- Health tracking
- Damage accumulation (affects knockback strength)

### Characters
- **Iron Man**: Repulsor, Missiles, Jet Boost, Arc Burst
- **Miles Morales**: Venom Punch, Web Dash, Web Swing, Camouflage
- **Pikachu**: Thunder Jolt, Quick Attack, Thunder, Electro Shield
- **Mickey Mouse**: Magic Bolt, Cartoon Dash, Balloon Float, Magic Shield
- **Hulk**: Clap, Charge, Leap, Ground Slam
- **Thor**: Lightning, Hammer Throw, Hammer Flight, Thunder Slam
- **LEGO Minifigure**: Brick Shot, Build Ram, Brick Tower, Brick Wall
- **Red Ranger**: Blaster, Sword Slash, Power Jump, Block

## Project Structure

```
Assets/
├── Scripts/
│   ├── FighterController.cs      # Base fighter class
│   ├── Attack.cs                 # Attack system
│   ├── SmashBall.cs              # Ultimate item
│   ├── GameManager.cs            # Game state management
│   ├── UIManager.cs              # UI handling
│   └── Characters/
│       ├── IronMan.cs
│       └── Pikachu.cs
├── Prefabs/                      # Character and item prefabs
├── Scenes/                       # Game scenes
└── Assets/                       # Sprites, animations, etc.
```

## How to Build

1. Clone the repository
2. Open with Unity (2022.3 LTS or later recommended)
3. Open the main scene
4. Press Play to test

## Controls

- **Arrow Keys**: Move left/right
- **Space**: Jump
- **E**: Special ability

## Next Steps

- [ ] Implement character abilities
- [ ] Add animations
- [ ] Create UI menus
- [ ] Add sound effects
- [ ] Implement AI opponents
- [ ] Add more characters
