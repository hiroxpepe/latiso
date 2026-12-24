# TASKLIST

Work items still open for this repository. Any person may put in a new
item; the person who does the work marks it done (`+ [x]`) and puts the
change in as a commit.

<!-- format: v1 | fields: status, id, title, phase -->

+ [x] TASK-001 [PHASE-01]: Make all code pass the checks of the family
+ [ ] TASK-002 [PHASE-01]: Run the first tests on Windows with NUnit
+ [ ] TASK-003 [PHASE-01]: Look at the window on Windows with .NET 8

## Detail

### TASK-001

All tests of `Tests~/ConventionTests` pass. The numbers are in `README.md`.

### TASK-002

`Tests~/CoreTests` is on NUnit now. It has the same 57 tests as before, and
each one says the same thing. The ones that make a picture need Windows, and
they write `blcb_basic.png` on the desktop.

### TASK-003

All projects are on .NET 8. The names of the parts behind the window were
changed too, so the window has to be looked at on Windows: it opens, each
value can be changed, and the button makes a picture.
