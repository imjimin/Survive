# Survive!

A command-line text adventure game built with **F# / .NET 10**.

The player is a survivor in a zombie apocalypse. The player starts with fixed maximum HP and randomly generated basic stats, explores random situations, chooses actions, and tries to find the vaccine before dying.

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
  - Verify with: `dotnet --version`

### Run

```bash
# Windows
run.bat

# Unix / macOS
chmod +x run.sh
./run.sh

# Or directly
dotnet run
```

### Build

```bash
dotnet build
```

---

## How to Play

When the game starts, the title `Survive!` is displayed in the terminal. The game randomly generates the player's basic stats: `str`, `agi`, `int`, and `luk`, which represent Strength, Agility, Intelligence, and Luck. The player also starts with fixed maximum HP.

Before the first event begins, the game displays the player's starting HP, stats, day value, supplies, noise, and vaccine progress. Each day consists of three events. After three events are completed, the current day ends and the Day value increases by 1.

At the start of each day, the player receives 3 stat points and may assign them to `str`, `agi`, `int`, or `luk`. This lets the player build toward different strategies: `int` is useful for finding vaccine data earlier, while `str`, `agi`, and `luk` can help with riskier late-game events.

For each event, the game prints a short description and displays numbered choices. The player chooses an action by entering the number of one of the displayed choices. If the input is invalid, the game prints an error message and asks the player to enter a valid choice again.

Choice results may change the player's HP, stats, supplies, noise, or progress toward finding the vaccine. Many choices show their success chance, and the chance depends on the relevant stat. Higher stats make related actions more likely to succeed.

The player can type `status` before an event to view current stats, or type `use` to spend one or more supplies and recover HP. Supplies can be important for surviving dangerous events.

---

## Events

The game randomly chooses events from predefined event lists. Different days use different event pools:

- Days 1-2: early survival events
- Days 3-4: more dangerous exploration and research events
- Days 5-6: high-risk, high-reward late-game events
- Day 7: final breakthrough events and last chances to obtain the vaccine

Some examples of events are:

- `Zombie Encounter`
- `Abandoned Store`
- `Injured Survivor`
- `Ruined Laboratory`
- `Military Cache`
- `Research Convoy`
- `Final Breakthrough`

Noise represents how much attention the player has attracted. Loud or failed actions can increase Noise, making future dangerous events more punishing. Quiet choices can reduce Noise.

---

## Winning & Ending

The goal is to obtain the Vaccine before dying or running out of time. Vaccine Progress can increase through successful choices, and reaching enough progress allows certain events to complete the vaccine.

| Result | Condition |
|--------|-----------|
| Happy Ending | The player obtains the Vaccine |
| Bad Ending | HP becomes 0 or lower |
| Bad Ending | Day becomes greater than 7 before obtaining the Vaccine |
| Bad Ending | The player chooses to quit |

When the game ends, the game prints the ending type and the player's final stats.

---

## Requirements Summary

1. The user sees the title `Survive!` in the terminal when the game starts.
2. The game randomly generates the user's basic stats: Strength, Agility, Intelligence, and Luck.
3. The game displays the user's starting HP and basic stats before the first event begins.
4. After the user presses Enter, the game starts.
5. At the start of each day, the game displays the user's current HP, stats, and Day value.
6. The game randomly chooses one event from a predefined list of events.
7. For each event, the game prints a short description and displays several numbered choices.
8. The user chooses an action by entering the number of one of the displayed choices.
9. If the user enters an invalid choice, the game prints an error message and asks again.
10. After the user selects a valid choice, the game applies the result of that choice.
11. A choice result may change HP, stats, supplies, noise, or vaccine progress.
12. After each event is resolved, a new random event occurs unless the day ends or the game ends.
13. One day consists of three events.
14. After three events are completed, the current day ends and the Day value increases by 1.
15. The game ends with a bad ending if HP becomes 0 or lower.
16. The game ends with a happy ending if the user obtains the Vaccine.
17. The game ends with a bad ending if the Day value becomes greater than 7 before the user obtains the Vaccine.
18. When the game ends, the game prints the ending type and final stats.

---

## Use of Large Language Models

I used a large language model while developing this project. I mainly used it to organize the project requirements, review the game flow, improve the README, and get help checking whether the implementation matched the proposed text adventure design.

Some parts still required manual changes or reprompting. For example, I had to clarify that the game should remain a terminal-based F# program, not a graphical game, and that the README should describe the actual implemented mechanics such as daily events, supplies, noise, vaccine progress, and the possible endings. I also had to manually inspect and test the program because the LLM could suggest code or documentation that sounded correct but did not always match the current implementation exactly.

The main point that the LLM was not able to do correctly by itself was guaranteeing that every gameplay rule was fully consistent across the proposal, the README, and the source code. I was still responsible for checking the final behavior, adjusting the implementation, and making sure the submitted program satisfied the project requirements.
