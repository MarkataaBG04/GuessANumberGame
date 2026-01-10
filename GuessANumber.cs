namespace GuessANumberGame
{
    internal class GuessANumber
    {
        static void Main(string[] args)
        {
            Random randomNumber = new Random();
            string playerDescision = "";

            do
            {
                int levels = 1;
                bool gameOver = false;

                while (levels <= 3 && !gameOver)
                {
                    int maxAttempts = 0;
                    int maxNumber = 0;
                    int attempts = 0;

                    if (levels == 1)
                    {
                        maxAttempts = 15;
                        maxNumber = 50;
                    }
                    else if (levels == 2)
                    {
                        maxAttempts = 10;
                        maxNumber = 100;
                    }
                    else if (levels == 3)
                    {
                        maxAttempts = 5;
                        maxNumber = 200;
                    }

                    int computerNumber = randomNumber.Next(1, maxNumber + 1);

                    Console.WriteLine("Level: " + levels);
                    Console.WriteLine("Guess a number (1-" + maxNumber + "):");

                    while (attempts < maxAttempts)
                    {
                        string playerInput = Console.ReadLine();
                        bool isValid = int.TryParse(playerInput, out int playerNumber);

                        if (!isValid)
                        {
                            Console.WriteLine("Invalid input.");
                            continue;
                        }

                        attempts++;

                        if (playerNumber == computerNumber)
                        {
                            Console.WriteLine("You guessed it!");
                            Console.WriteLine("You completed level " + levels + "!");
                            levels++;
                            break;
                        }
                        else if (playerNumber > computerNumber)
                        {
                            Console.WriteLine("Too High");
                        }
                        else
                        {
                            Console.WriteLine("Too Low");
                        }

                        if (attempts == maxAttempts)
                        {
                            Console.WriteLine("You lost! The number was " + computerNumber);
                            gameOver = true;
                        }
                    }
                }

                if (!gameOver)
                {
                    Console.WriteLine("You won the game!");
                }

                Console.WriteLine("Do you want to play again? Type [y]es or [n]o!");
                playerDescision = Console.ReadLine();

            } while (playerDescision == "yes" || playerDescision == "y");

            Console.WriteLine("Thanks for playing!");
        }
    }
}
