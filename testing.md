

# Testing

## How?

In an incremental way. Start from 0, and slowly add new states/features/stuff.

## Levels

### Level 1 - Testing without predator and without sentinel state, just meerkats base behaviour without threat/danger behaviour
- \+ meerkat agent(s)
- \+ moving state
- \+ foraging state
- \+ voting state

### Level 2 - Meerkats with sentinel state
- \+ sentinel state

### Level 3 - Simulated sighting of predator
- \+ run state
- \+ simulating sighting of predator with a mouse click

### Level 4 - Simple Predator
- \+ predator agent
- \+ explore state (predator)
- \+ chase state (predator)

### Level 4.5
- \+ meerkat sensing the speed of predator
    - using the last 2 sightings and the difference of position and time in between

### Level 5 - Mobbing
- \+ recruit state (meerkat)
- \+ mob state (meerkat)
- \+ state(s) for predator in reaction to mobs