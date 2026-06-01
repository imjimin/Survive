Project Title: Survive!

Overview: This project is a command-line text adventure game. The player is a survivor in a zombie apocalypse. The player starts with fixed maximum HP and randomly generated basic stats. The player explores random situations, chooses actions, and tries to find the vaccine before dying.

Requirements:
1. The user will see the title "Survive!" in the terminal when the game starts.
2. The game will randomly generate the user’s basic stats: Strength, Agility, Intelligence, and Luck.
3. The game will display the user’s starting HP and basic stats before the first event begins.
4. After the user presses any key, the game will start.
5. At the start of each day, the game will display the user’s current HP, Strength, Agility, Intelligence, Luck, and Day value.
6. The game will randomly choose one event from a predefined list of events.
7. For each event, the game will print a short description and display several numbered choices.
8. The user will choose an action by entering the number of one of the displayed choices.
9. If the user enters an invalid choice, the game will print an error message and ask the user to enter a valid choice again.
10. After the user selects a valid choice, the game will apply the result of that choice.
11. A choice result may change the user’s HP, stats, or progress toward finding the vaccine.
12. After each event is resolved, a new random event will occur unless the day ends or the game ends.
13. One day consists of three events.
14. After three events are completed, the current day will end and the Day value will increase by 1.
15. The game ends with a bad ending if the user’s HP becomes 0 or lower.
16. The game ends with a happy ending if the user obtains the Vaccine.
17. The game ends with a bad ending if the Day value becomes greater than 7 before the user obtains the Vaccine.
18. When the game ends, the game will print the ending type and the user’s final stats.