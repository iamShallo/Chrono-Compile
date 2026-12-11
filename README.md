# Chrono-Compile

![Unity](https://img.shields.io/badge/Unity-6000.3.23f1-black?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Unity-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Input System](https://img.shields.io/badge/Input%20System-1.20.1-blue?style=for-the-badge)

Chrono-Compile is an educational puzzle game developed as part of a Master's
thesis in Computer Science at the University of Camerino. The project examines
how the historical development of programming paradigms can be presented
through an interactive learning environment, with particular attention to
cognitive load during the acquisition of programming concepts.

The game presents four stages of computing history. Each stage uses a
different interaction model and focuses on a specific transition in the
relationship between programmers, programs, and machines.

## Game Structure

| Scene | Historical context | Main activity |
| --- | --- | --- |
| `LV1` | 1945–1949: Early electronic computing | Selecting exercise cards and exploring ENIAC-inspired configuration, stored-program memory, and manual repetition |
| `LV2` | 1960s-1970s: Structured programming | Rewriting programs based on line numbers, `GOTO`, conditional execution, and loops |
| `LV3` | 1990s: Virtual machines and visual programming | Assembling Java code blocks and observing a simulated multi-platform JVM test |
| `LV4` | 2020s: Artificial intelligence and prompt engineering | Writing prompts that specify operations, error handling, and bounded iteration |
| `Fine` | Final assessment | Reviewing game statistics, achievements, and the online leaderboard, with access to the thesis questionnaire |

Each level contains three progressively more demanding tasks. Contextual help,
explicit objectives, terminal output, error messages, and debriefing text are
used to support the learning process without removing the problem-solving
component.

Chrono-Compile was designed primarily for Italian secondary schools, so
Italian is the default language. I added English as a second interface option
because the thesis is written in English and the game needed to be clear
during its presentation and evaluation. Players can switch languages from
the main menu; their choice remains active across scene changes, and the menu
artwork changes to match it. The game also offers an optional OpenDyslexic
font setting.

## Game Structure and Progression

The game is structured as a linear progression through four historical
paradigms. The menu provides access to a new session, individual levels, the
achievement panel, and the thesis questionnaire. During a new session,
`GameAnalytics` resets the session data and the player begins with `LV1`.

Each level follows the same broad pattern:

1. an introductory transition presents the historical period;
2. three tasks increase in difficulty and introduce a related programming
   concept;
3. the player receives feedback through the interface, terminal output, and
   contextual help;
4. a debriefing summarizes the transition to the next period;
5. the temporal progress bar and level statistics are updated.

The levels use different interaction models rather than presenting the same
exercise in different visual settings. This is intended to make changes in
programming practice tangible: direct machine operation becomes structured
code, then abstracted execution through a virtual machine, and finally
natural-language specification.

### Level 1: Early computing and punched-card interaction

The Level 1 interface uses an ENIAC-inspired machine illustration. It is
visual design artwork, not a screenshot or a claim that the historical
computer had this exact appearance:

![Illustrative hardware-inspired interface artwork for Level 1](Assets/Scenes/LV1/Immage/Sfondo.jpeg)

Players browse the three exercise cards with the selector arrows and press
`INSERT` to load the displayed card; `REMOVE CARD` ejects it. The game checks
that the card matches the current task. An incorrect card produces reader
feedback and is automatically ejected. The image below shows an example of
an exercise card:

![Example of a Level 1 exercise card](Assets/Scenes/LV1/Immage/SchedaSomma.jpeg)

The tasks form a didactic comparison of developments from 1945 to 1949, rather
than a simulation of one specific computer:

1. **ENIAC-inspired configuration:** insert the exercise card identifying the
   addition and its operands (`A=12`, `B=5`), power the machine, load the
   values, process the operation, and produce the result on a punched output
   card. The card reader and controls are gameplay abstractions; the terminal
   clarifies that the physical wiring is not simulated.
2. **Stored program:** insert the exercise guide card, load the values, and
   process the mnemonic sequence `LOAD A`, `ADD B`, `STORE R`, `STOP`. The
   card is a gameplay aid; the instructions are a simplified representation
   of a program held in memory.
3. **Manual repetition:** insert the loop exercise card and repeat
   `LOAD CONT.`, `ADD 5`, `PROCESS`, and `OUTPUT` three times, producing
   partial totals of 5, 10, and 15. The game makes clear that the repetition
   is manual, not an automatically executed branch or a historical punched
   tape.

The terminal shows a checklist of the current task's steps and suggests the
next action. When a result is ready, an animated result card emerges from the
reader, turns to face the player, and displays it. In the stored-program task,
the card is a visual feedback device, not a claim about the Manchester Baby's
historical output. The objectives, operator messages, and contextual help
distinguish the historical ideas from the game's simplifications. The machine
display is likewise a feedback device, not an authentic text-terminal
interface from the period.

### Level 2: BASIC and structured control flow

The level uses numbered-line BASIC-style examples to introduce sequential
execution, `GOTO`, conditional branches, and loops. Players remove a
redundant jump, restructure a positive/negative decision into `IF/ELSE`, and
replace a line-number-based repetition with `FOR/NEXT`. The help panel notes
that BASIC syntax varied between dialects and that the structured examples
represent later BASIC forms, rather than claiming that every construct was
part of the original Dartmouth BASIC.

### Level 3: Java code blocks and a simulated virtual machine

Players assemble Java statements by filling visual block slots. A live code
preview reflects their choices; validation checks the required block order
for addition, a conditional, and a loop with its increment inside the loop
scope. A successful task displays its expected output and animates a
simulated JVM demonstration across Windows, macOS, and Linux. This is a
teaching simulation of cross-platform execution, not a call to a Java
compiler or actual virtual machines.

### Level 4: Python examples and prompt constraints

The player describes a task in natural language and receives a locally
generated teaching example: adding two numbers, dividing with explicit
zero-error handling, or running a loop with a numeric bound. The code appears
in the chat and code panel; the player uses the animated Copy and Paste
controls before the educational validator/interpreter reports output or an
error. The responses are generated by local game logic; prompts are not sent
to an external AI service. Ambiguous requests, missing error handling, and
unbounded loops produce feedback intended to help the player refine the
prompt. Enter submits a prompt; Ctrl/Cmd+C and Ctrl/Cmd+V activate the
in-game Copy and Paste controls when available and no text field is focused.

### Shared help and transitions

All levels use contextual help panels with consistent responsive layout,
accessibility-aware text styling, and animated opening/closing. Period
introductions present contextual text, an image, and its source attribution;
transition prompts let players continue when they are ready.

The game includes an Italian-English localization system. Its language
control updates interface text, including dynamically created messages,
objectives, help, and transition captions, and switches between the
corresponding menu backgrounds.

## Level Environments

The visual design of each level reflects its historical setting and
interaction model.

| LV1 — Early Computing | LV2 — Structured Programming |
| --- | --- |
| <img src="Assets/Scenes/LV1/Immage/Sfondo.jpeg" alt="Illustrative Level 1 hardware interface artwork" width="420"> | <img src="Assets/Scenes/LV2/Immage/LV2.jpg" alt="LV2 background" width="420"> |

| LV3 — Virtual Machines and Visual Programming | LV4 — Artificial Intelligence and Prompt Engineering |
| --- | --- |
| <img src="Assets/Scenes/LV3/Immage/LV3.jpg" alt="LV3 background" width="420"> | <img src="Assets/Scenes/LV4/Immage/SfondoLV4.jpeg" alt="LV4 background" width="420"> |

## Educational Framework

Chrono-Compile applies game-based learning to introductory programming
education. Its progression moves from direct machine control to increasingly
abstract forms of programming:

1. execution of operations through hardware-like controls;
2. control flow and the limitations of unstructured code;
3. abstraction, compilation, scope, and platform compatibility;
4. specification and error handling through natural-language prompts.

The design is informed by the cognitive load model described by Leppink. The
interface provides structured objectives and immediate feedback to limit
unnecessary cognitive demands, while the tasks retain the intrinsic difficulty
of sequencing, control flow, scope, platform constraints, and edge cases.

Achievements and the leaderboard are intended to encourage continued
participation and give players feedback on their progress. A
[meta-analysis by Sailer and Homner](https://doi.org/10.1007/s10648-019-09498-w)
found small positive average effects of gamification on motivational and
behavioral learning outcomes, with substantial variation between studies.
It does not establish that either mechanic guarantees long-term retention or
reduces cognitive load. Competitive comparison may also distract some learners;
the effect on engagement and perceived load in this game remains to be tested.

The final scene records the results of the session and provides a link to the
questionnaire used for the empirical component of the thesis.

## Achievements and Session Analytics

Achievements are integrated into the progression rather than being limited to
an external scoring system. They provide additional feedback on the player's
actions and encourage attention to both successful solutions and mistakes.
Achievements are grouped into the following categories:

- **Stage achievements:** one for each of the three tasks in every level.
- **Timed achievements:** awarded for completing a level within the defined
  time threshold.
- **Level-specific achievements:** tied to behaviours such as making an error,
  avoiding the help system, or completing a level after repeated failed
  attempts.
- **Global achievements:** awarded for events across the whole session, such
  as the first error, accumulating several errors, completing all levels
  without using help, or completing the game without errors.

`GameAnalytics.cs` records elapsed time, total errors, help requests, level
completion, and unlocked achievements. The final scene presents these data as
a session report. The statistics are session-based and are not intended to
replace the questionnaires or the learning-outcome measures used in the
research study.

## Online Leaderboard

Supabase was chosen for its ease of use: it provides a managed PostgreSQL
database, authentication, and HTTP APIs without a separate custom backend.
Its [Free plan](https://supabase.com/pricing) makes it suitable for a
small thesis prototype, subject to the plan's limits and possible changes.

The final scene automatically attempts to submit a result when all four
levels have been completed. Players can open the leaderboard to see the top
10 and their own best result, even if it is outside the top 10. The server
calculates a score out of 1,000 from errors (up to 350 points), help requests
(200), elapsed time (200), and eligible achievements (250). Of the 24
achievements, 19 are eligible for points; achievements obtained by making
errors are excluded. The panel shows the individual score components as well
as total and eligible achievement counts.

The leaderboard uses Supabase anonymous authentication and assigns a
server-generated nickname based on a computing pioneer; it does not ask for a
player's name. A refresh token is stored locally through Unity `PlayerPrefs`
to restore the anonymous account. Clearing the browser's stored data creates a
new account and nickname. The service stores the account identifier, nickname,
aggregate result and update time; these data are pseudonymous, not necessarily
anonymous. The leaderboard requires a network connection, and errors are
shown in the final scene with an option to retry by reopening the panel.
Gameplay and Level 4's simulated assistant remain local.

The leaderboard uses two tables in the `public` schema:

- `chrono_risultati` stores one best result per account. Its `utente` UUID
  is both the primary key and a foreign key to `auth.users.id`; the other
  columns hold the nickname, errors, help requests, elapsed seconds, total
  and eligible achievements, and update time.
- `chrono_contatori_nickname` stores each name and its latest assigned
  number, enabling unique, progressively numbered nicknames.

The database view also shows a separate `Chrono::Compile` table with `id` and
`created_at`; the leaderboard SQL in this repository does not reference it.
Row-level security is enabled on the two leaderboard tables, and the game
uses database functions to submit and retrieve results rather than direct
table access.

The server validates input ranges and retains the best result per account,
but receives client-reported statistics and cannot verify their authenticity.
Scores are not learning assessments. See
[`supabase/README.md`](supabase/README.md) for database setup and migration
warnings, including the destructive nickname migration.

## Thesis Study and Research Objectives

The educational objective is to connect the historical development of
programming tools with direct interaction. The game is designed to let
students experience how successive abstractions can reduce coding friction
while introducing new demands, such as control-flow reasoning, scope,
platform compatibility, error handling, and precise specification.

The planned study focuses on students following secondary-school computer
science curricula. It compares a game-based learning condition with a
traditional instructional condition and addresses three research questions:

- **RQ1 — Learning outcomes:** To what extent does the game-based prototype
  affect students' learning outcomes compared with traditional instruction?
- **RQ2 — Motivation and engagement:** How does the game-based condition
  affect intrinsic motivation and task engagement?
- **RQ3 — Cognitive load:** How does perceived cognitive load differ between
  the two learning conditions, and how does it relate to learning outcomes?

The evaluation uses learning-outcome measures together with standardized
engagement questionnaires and a cognitive-load instrument based on Leppink
et al. The study is intended to examine whether a playful learning approach
can reduce perceived mental fatigue without reducing the conceptual demands of
the activities.

The project is also motivated by a limitation identified in the related
literature: positive results from educational games do not necessarily explain
how individual mechanics create or reduce didactic friction and cognitive
overload. Chrono-Compile therefore makes the mechanics visible and records
in-game indicators such as errors, help requests, and completion time. These
indicators are complementary to, and not substitutes for, the formal
evaluation instruments.

## Use of AI-Generated Images

Gemini and ChatGPT were used to generate some of the visual assets included in
the project. This approach was adopted because of the limited development
time, the available budget, and the difficulty of finding suitable historical
assets online.

The generated images were selected, edited when necessary, and integrated into
the Unity scenes as part of the project development process. AI was used for
image generation only; it was not used to implement the game logic or to make
the design and evaluation decisions.

## Main Features

- Four chronological programming scenarios with different interaction models.
- Three difficulty stages in each level.
- Punched-card selection and historical context in Level 1.
- BASIC control-flow exercises and contextual historical notes in Level 2.
- Java code-block assembly, live previews, and a simulated multi-platform
  virtual-machine demonstration in Level 3.
- Python teaching examples, prompt validation, animated copy/paste controls,
  keyboard shortcuts, and execution/error feedback in Level 4.
- Consistent, responsive help panels and contextual objectives.
- Italian and English interface localization with language-specific menu
  backgrounds.
- Period introductions with image-source attribution, fade transitions,
  typewriter text, button animations, and screen-shake feedback.
- Accessibility support through an optional OpenDyslexic font for players with
  dyslexia.
- Session statistics, including elapsed time, errors, and help usage.
- Per-stage, per-level, timed, and global achievements.
- Final report with a summary of statistics and unlocked achievements.
- Online leaderboard with server-calculated scores and pseudonymous nicknames.
- Menu navigation for starting a new session, selecting levels, reviewing
  achievements, opening the thesis questionnaire, and exiting the application.

## Accessibility

The menu includes an accessibility option that replaces the default TextMesh
Pro font with **OpenDyslexic-Regular**. This option is intended to improve
readability for students with dyslexia and can be enabled or disabled during
the game.

When enabled, the setting is saved locally and applied across the menu,
levels, achievement panels, and dynamically generated interface text. Text
sizes are adjusted where necessary to preserve the layout. The font asset is
stored in [`Assets/Resources/OpenDyslexic-Regular.otf`](Assets/Resources/OpenDyslexic-Regular.otf).

## Requirements

- Unity **6000.3.23f1** (Unity 6)
- Unity Hub
- Git
- An operating system supported by the selected Unity version

The project uses Unity Input System, TextMesh Pro, UGUI, Timeline, Visual
Scripting, Unity AI Assistant, and Unity AI Inference. Package versions are
specified in [`Packages/manifest.json`](Packages/manifest.json).

## Getting Started

Clone the repository and open it with the required Unity version:

```bash
git clone https://github.com/iamShallo/Chrono-Compile.git
cd Chrono-Compile
```

Open the project through Unity Hub, then open the `Menu` scene and enter Play
Mode. The scenes used by the game are listed in
[`ProjectSettings/EditorBuildSettings.asset`](ProjectSettings/EditorBuildSettings.asset):

```text
Menu -> LV1 -> LV2 -> LV3 -> LV4 -> Fine
```

To create a build, confirm that these scenes are included in the build
configuration and appear in the order shown above. The `Library/` directory is
generated by Unity and is not required when cloning or restoring the project.

## Repository Layout

```text
Chrono-Compile/
├── Assets/
│   ├── Scenes/
│   │   ├── Menù/
│   │   │   ├── Menu.unity
│   │   │   └── Script/
│   │   │       ├── AchievementMenu.cs
│   │   │       ├── BottoneAnimato.cs
│   │   │       └── MenuManager.cs
│   │   ├── LV1/
│   │   │   ├── LV1.unity
│   │   │   └── Script/Livello1Manager.cs
│   │   ├── LV2/
│   │   │   ├── LV2.unity
│   │   │   └── Script/Livello2Manager.cs
│   │   ├── LV3/
│   │   │   ├── LV3.unity
│   │   │   └── Script/Livello3Manager.cs
│   │   ├── LV4/
│   │   │   ├── LV4.unity
│   │   │   └── Script/Livello4Manager.cs
│   │   └── Fine/
│   │       ├── Fine.unity
│   │       ├── GameAnalytics.cs
│   │       └── Livello5Manager.cs
│   ├── Resources/
│   │   └── OpenDyslexic-Regular.otf
├── Packages/
├── ProjectSettings/
├── supabase/
│   ├── README.md
│   └── classifica*.sql
└── README.md
```

### Core Scripts

- `MenuManager` controls scene navigation, level selection, loading fades,
  achievements, and external links.
- `Livello1Manager` through `Livello4Manager` implement the level-specific
  tasks, user interface, help system, feedback, and transitions.
- `GameAnalytics` maintains session statistics, achievement state, and the
  final reports.
- `Livello5Manager` presents the final report and handles the return to the
  main menu.
- `ClassificaOnline` submits completed runs and displays leaderboard results.
- `AchievementNotification` displays achievements when they are unlocked
  during a level.

## Project Status

The repository contains a playable Unity prototype covering the complete
sequence from the main menu to the final scene. The questionnaire link is
included in the application for the thesis data-collection phase. Empirical
analysis of the collected responses is outside the runtime project.

## License

The repository does not currently include a license file. A license should be
added before distributing the project outside its thesis context.
