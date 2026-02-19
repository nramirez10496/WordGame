using UnityEngine;
using TMPro;


public class WordGame : MonoBehaviour

{
    [SerializeField] TMP_Text lives;
    [SerializeField] TMP_Text randomWord;
    [SerializeField] TMP_Text LettersGuessed;
    [SerializeField] TMP_InputField playerGuess;
    [SerializeField] TextAsset wordList;

    private string[] words;//array for the word list
    private string correctWord; //winning word
    private string guessedLetters= "";//to store guessed letters from user
    private int livesRemaining = 3;// start with 3 lives
    private bool gameOver = false;// to stop game when won/lost


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadWords();//call function to read words from file
        ResetGame();// call function to start/restart game
    }

    public void LoadWords()//Read from a text file and put all words into an array
    {
        words = wordList.text.Split('\n');// break list at new lines
    }

    public void ChooseWord() //Pick a random word from an array of words, and it becomes the correct word
    {
        correctWord = words[Random.Range(0, words.Length)].Trim().ToUpper();//chose randomly from all words, remove space, and capitalize  
        Debug.Log(correctWord);///////////////REMOVE!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    }

    public void ResetGame() //Should call ChooseWord, set attemptsRemaining to 3, remove all previous guesses
    {
        ChooseWord();//reset new word
        livesRemaining = 3;//reset lives to 3
        guessedLetters = "";//clear guessed letters
        playerGuess.text = "";//clear input
        gameOver = false;//game is not over (just started)
        UpdateText(); //update lives, guessed letters, and word display 
    }

    public void SubmitGuess() //Called when the submit button is pressed; submits the letter in guessInput as a guess.Ensure that the input contains exactly 1 character.If the correct word doesn't include the letter guessed, the player should receive a strike/lose a life
    {
        if (gameOver)// if the game is over it won't continue running
        {
            return;//won't run if won/lost
        }

        string playerLetterString = playerGuess.text;//to check if empty next

        if (string.IsNullOrEmpty(playerLetterString))//if input is empty prevent crash
        {
            return;//not counted as try
        }

        char playerLetter = playerGuess.text[0];//get player's input

        if(guessedLetters.Contains(playerLetter.ToString()))// player guess repeat letter
        {
            playerGuess.text = "";//clear input
            return;//dont count as try
        }

        guessedLetters += (playerLetter + " ");//add the players guess to the displayed guessed letters

        //wrong guess with tries left
        if (!correctWord.Contains(playerLetter.ToString()))//if converted player char to string is not in the correct word
        {
            livesRemaining--;//remove a life for wrong guess
        }

        UpdateText();//upddate guessed letters and display

        //win
        if (!randomWord.text.Contains("_ "))//the display of the random word no longer has any dashes (win)
        {
            randomWord.text = "YOU WON!\nThe word was: " + correctWord;
            gameOver = true;//game over after win
        }
        //loss
        else if (livesRemaining == 0)
        {
            randomWord.text = "YOU LOSE!\nThe word was: " + correctWord;
            gameOver = true;//game over after loss
        }
        playerGuess.text = "";//clear text box

    }

    public void UpdateText() //Update the onscreen text to ensure any correct letters are displayed in the correct places.Also display all guessed letters so far
    {
        string showCorrectWord = "";//hold correct word
        for (int letterNumber = 0; letterNumber < correctWord.Length; letterNumber++) //loop for each letter in the correct word
        { 
            if (!guessedLetters.Contains(correctWord[letterNumber].ToString()))//if the player has not guessed the letter
            {
                showCorrectWord += "_ ";//display dash in that letter's place
            }
            else//guessed letter
            {
                showCorrectWord += correctWord[letterNumber] + " "; //replace dash with letter number we're at 
            }
        }
        randomWord.text = showCorrectWord;// update display of word
        lives.text = "You have " + livesRemaining + " lives left";// attempts remaining text
        LettersGuessed.text = "You have guessed:\n" + guessedLetters;// letters guessed
    }
}
