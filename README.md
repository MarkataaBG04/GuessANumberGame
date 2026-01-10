# Guess a Number Game

## Project Goals
The goal of this project is to implement a simple console game called "Guess a Number".
The player has to guess a randomly generated number. The game includes multiple levels
with increasing difficulty and a limited number of attempts for each level.

This project helps practice basic programming concepts such as loops, conditionals,
user input validation and game logic.

---

## Solution
The game is implemented using C# and runs in the console.

The solution uses:
- Random number generation to create a secret number for each level
- Conditional statements to compare the player's guess with the generated number
- Loops to allow multiple attempts per level
- Progressive difficulty levels with different ranges and number of attempts
- Input validation using `int.TryParse` to prevent invalid input

The game starts from level 1 and progresses up to level 3. If the player fails to guess
the number within the allowed attempts, the game ends.

---

## Technologies Used
- C#
- .NET Console Application
- Visual Studio

---

## Source Code
You can find the source code here:  
[Guess a Number Game - Source Code](https://github.com/MarkataaBG04/GuessANumberGame.git)

---

## Screenshots
Below are screenshots of the game in different scenarios:

**Game Start:**

![Game Start](screenshots/startGame.png)

**Computer choose:**

![Wrong Number](screenshots/wrongNumber.png)

**After a Win:**

![Correct Number](screenshots/correctNumber.png)

**After a loss:**

![Lost Game](screenshots/lostGame.png)

---

## Live Demo
This project is a console application and does not have an online live demo.
To run the project:
1. Clone the repository
2. Open the project in Visual Studio
3. Run the application from the console
