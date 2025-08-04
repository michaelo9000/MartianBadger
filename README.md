# Architecture
This is a simple C# console app which 
1. Takes input data in a <i>prescribed format</i> (see below), 
2. Processes the data according to the rules of how our Robots move, and
3. Displays the output - the Robots' final positions and their 'Lost' status.

# Running
1. Edit the `input.txt` file to provide input data
    - alternatively, don't - the sample data is already included.
1. Open the .sln in VS Code or Visual Studio
1. Run it

# Data format
The app naively assumes that all data will be entered in the following format, all together:

```sql
X Y   -- the grid maximum  

X Y O -- the first robot's starting position and orientation
III   -- the first robot's instructions

X Y O -- second robot
III   -- etc.
```
`X` and `Y` must be integers  
`O` must be one of `N, E, S, W`  
`I` must be one of `R, L, F`