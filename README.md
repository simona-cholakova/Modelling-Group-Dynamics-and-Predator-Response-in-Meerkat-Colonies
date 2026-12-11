# Modelling Group Dynamics and Predator Response in Meerkat Colonies

An open, rule-based agent-based simulation of a meerkat colony in Unity 2D. Every decision is local (no central controller), and every parameter is either taken from published field observations or labelled as an assumption.

> **Status: work in progress.** Quorum-based departure is implemented. No test results have been collected yet.

<img width="2079" height="1125" alt="image" src="https://github.com/user-attachments/assets/ce3376ce-b6b9-475a-98b9-239a3c29aa3c" />


## Overview

Each meerkat is an autonomous agent with a state machine (Idle, Foraging, Voting, Moving, Run; Recruit, Mob and Sentinel planned). Agents communicate through calls, perceive through a vision cone, and share the world with a predator and food.

The main mechanism is a **decentralised quorum for leaving a foraging patch** (Bousquet et al., 2011): a meerkat whose patch is depleting gives a moving call, each foraging meerkat that hears *n* unique callers joins with probability

`P(n) = 1 / (1 + exp(-β(n - T)))`, with T = 2.57, β = 1.03,

and the group moves once at least 3 unique callers (including the caller itself) are heard. Flow: Foraging → Voting → Moving, with Voting → Foraging on timeout. Individual probabilities are calibrated so the group-level rate is designed to follow the field curve (this calibration is our modelling choice and can be switched off).

While foraging, spacing uses close calls: closer than a lower limit repels, farther than an upper limit attracts.

## Implementation status

| State | Status |
|-------|--------|
| Idle, Foraging, Voting, Moving, Run | Implemented |
| Recruit, Mob, Sentinel | In progress |

Predator: Explore and Chase implemented; Mobbed and Turn away designed only.

## Key parameters

| Parameter | Value | Source |
|-----------|-------|--------|
| Quorum curve T, β | 2.57, 1.03 | Paper (Bousquet et al.) |
| Moving / foraging speed ratio | 2.1 | Paper |
| Votes needed to move | 3 | Paper range 2–3; fixed count assumed |
| Group size N | 12 (sweep 6–19) | Paper range |
| Timeouts (chorus / voting) | 1 s / 8 s | Assumed |
| Moving duration | 30 s | Assumed |
| Spacing limits (close / far) | 2 / 10 units | Assumed |
| View radius / angle (meerkat) | 5 units / 320° | Assumed |

All values are ScriptableObject fields, so a run is described by the committed assets.

## Setup

1. Install Unity Hub and Unity Editor **6000.6.5f1** (Unity 6, URP 2D). Untested on 6.7 LTS; may not work on versions earlier than 6.6.
2. Clone the repository:
   `git clone https://github.com/simona-cholakova/Modelling-Group-Dynamics-and-Predator-Response-in-Meerkat-Colonies.git`
3. In Unity Hub: **Projects → Add → Add project from disk**, and select the `Meerkats/` folder. <!-- TODO: confirm folder; the report says the project is at the repository root -->
4. Open the main scene <!-- TODO: scene name/path --> and press **Play**. The first open can take a few minutes.

To inspect or change behaviour, open `Assets/ScriptableObjects/StateMachine/MeerkatStates` and click a state: the Inspector shows its transitions (conditions chained by AND) and parameters.

## Testing and reproducibility

Stages, each checked before the next is enabled: (1) Idle and Foraging, (2) quorum departure against the field curve, (3) Moving speed ratio and cohesion, (4) group-size sweep with fixed vs. scaled quorum, (5) predator Run response.

Each run lasts 5 simulated minutes with a fixed seed, several seeds per condition. We vary initiators (1–5), group size (6, 9, 12, 16, 19), calibration on/off and quorum rule. We log per-run chorus counts and successes, and per-chorus timing, initiators, joiners, unique callers, success, meerkats moving after 10 s and maximum spread. Logs go to `testing/` as CSV. <!-- TODO: say where the run seed is set -->

**Results: not yet collected.**

## Known limitations

- Many parameters are assumed and need validation against field values.
- The calibration assumes each agent knows the group size N.
- Calls reach every meerkat instantly (no range or delay).
- Cohesion in Moving is still imperfect.
- Initiation by failed digs is our assumption, not the playback design of the field study.

## Planned work

Vocal-hotspot following, sentinels, referential alarm calls, mobbing, and a comparison of rule-based vs. learned models.

## Papers

1. Engesser & Manser (2022), [Collective close calling mediates group cohesion](https://doi.org/10.1016/j.anbehav.2021.12.014)
2. Gall & Manser (2017), [Follow the moving 'vocal hot spot'](https://doi.org/10.1098/rsos.170004)
3. Bousquet, Sumpter & Manser (2011), [Moving calls and quorum decisions](https://doi.org/10.1098/rspb.2010.1739)
4. Rauber & Manser (2017), [Discrete call types and the sentinel system](https://doi.org/10.1038/srep44436)

## Team

[Simona Cholakova](https://github.com/simona-cholakova) and [Filip Trajkoski](https://github.com/FT1E), who contributed equally. S.C. wrote the introduction and literature review and prepared the figures; F.T. wrote the methods and discussion. Course project for Collective Behaviour, Faculty of Computer and Information Science, University of Ljubljana. Thanks to Prof. Iztok Lebar Bajec.

<!-- TODO: link the report PDF, e.g. docs/report.pdf -->

## Milestones

| Milestone | Deadline | Status |
|-----------|----------|--------|
| Report 1 | 13 Nov 2026 |  Done |
| Report 2 | 11 Dec 2026 | Done |
| Final report, slides, video, README | 8 Jan 2027 | Not started |

## Progress log

| Date | Update |
|------|--------|
| 22.10.2026 | Repository created |
| 13.11.2026 | Topic revised: Unity simulation of meerkat colonies |
| 11.12.2026 | Report 2: detailed methods and testing protocol |
