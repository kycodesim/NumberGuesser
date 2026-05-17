class Guesser
{
    int correctNum;
    int[] userGuesses = new int[10];
    int numGuesses = 0;
    void Game()
    {
        bool correct = false; //boolean that becomes true once the correct number is guessed
        int guess;//user input
        int maxAllowed = 10; //becomes true when total guesses exceed allowed amount

        Console.WriteLine("Hello, User! I will generate a random number between 1- 50");
        Console.WriteLine("Guess the correct number within 10 attempts given provided hints");

        Random genNum = new Random();
        correctNum = genNum.Next(1, 51);

        do 
        {
            guess = Convert.ToInt32(Console.ReadLine());
            userGuesses[numGuesses] = guess;
            correct = checkGuess(guess);
            numGuesses++;
        } 
        while(correct == false && numGuesses < maxAllowed);

        if(correct)
        {
            Console.WriteLine($"You guessed the number {correctNum} correctly!");
        }
        else
        {
            Console.WriteLine($"Sorry, you did not guess correctly within {maxAllowed} attempts. Try again!");
        }

        Console.WriteLine("Your guesses were:");

        foreach(int num in userGuesses)
        {
            Console.Write($"{num} ");
        }
    }
    bool checkGuess(int input)
    {
        if(input == correctNum)
        {
            return true;
        }
        else
        {
            giveHint(input);
            return false;
        }
    }

    void giveHint(int input)
    {
        string hint;

        if(input > correctNum)
        {
           hint = "Guess a lower number!";     
        }
        else
        {
            hint = "Guess a higher number!";   
        }

        Console.WriteLine(hint);
    }
    
}