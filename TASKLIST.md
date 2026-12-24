# TASKLIST

Work items still open for this repository. Any person may put in a new
item; the person who does the work marks it done (`+ [x]`) and puts the
change in as a commit.

<!-- format: v1 | fields: status, id, title, phase -->

+ [ ] TASK-001 [PHASE-01]: Make all code pass the checks of the family
+ [ ] TASK-002 [PHASE-01]: Move the first tests from MSTest to NUnit
+ [ ] TASK-003 [PHASE-01]: Take all projects to the same dotnet version

## Detail

### TASK-001

`Tests~/ConventionTests` was put in before the code was changed. So 9 of its
tests fail, and they are to fail till this task is done. The numbers are in
`README.md`. The spec of the change comes first, and the master says GO to it.

### TASK-002

`TextureTest` is made with MSTest. The family has NUnit. Each test is to say
the same thing after the move. The tests need `System.Drawing`, so they run on
Windows only.

### TASK-003

`Texture`, `Texture.Draw`, `Texture.Win64` and `TextureTest` are on .NET 6.
`Texture.CLI` and its tests are on .NET 8. The window has to be looked at on
Windows after the change.
