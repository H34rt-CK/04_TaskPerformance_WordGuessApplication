using System.Collections;
using System.Text;
using System.Threading.Tasks;

namespace WordGuessingGame
{
    public partial class frmGuessWord : Form
    {
        Random random = new Random();
        ArrayList words = new ArrayList();
        ArrayList definition = new ArrayList();
        ArrayList guessedWords = new ArrayList();
        String wordToGuess;
        StringBuilder answerInput;
        public frmGuessWord()
        {
            InitializeComponent();
            addWordsAndDef();
            WordBox.Text = newWordToGuess();
        }

        public void addWordsAndDef()
        {
            words.Add("Corruption");
            definition.Add("Dishonest or fraudulent conduct by those in power, typically involving bribery. \n\n\nSentence:\n __________ is the biggest issue in the Philippine government");
            
            words.Add("Exploitation");
            definition.Add("The action or fact of treating someone unfairly in order to benefit from their work. \n\n\nSentence:\n Throughout the history of the Philippines, ___________ is done by people of power to gain control of the lower class");

            words.Add("Nepotism");
            definition.Add("The practice among those with power or influence of favoring relatives, friends, or associates, especially by giving them jobs. \n\n\nSentence:\n ________ is not tolerated by many Filipinos as seen in Tiktok of people hating on Claudine Co");

            words.Add("Struggle");
            definition.Add("Have difficulty handling or coping with. \n\n\nSentence:\n Due to the failed flood control projects mainly due to corruption, many Filipinos ________ to go to work due to these floods.");
        }
        private void userAnswer_TextChanged(object sender, EventArgs e)
        {

        }

        public string newWordToGuess()
        {
            String gameFinished = "All words have been guessed";

            if (guessedWords.Count == words.Count)
            {
                wordDef.Text = ""; 
                return gameFinished;
            }

            do
            {
                wordToGuess = (string)words[random.Next(words.Count)];
            } while (guessedWords.Contains(wordToGuess));

            int wordIndex = words.IndexOf(wordToGuess);
            wordDef.Text = (string)definition[wordIndex];

            char[] strWordToChar = wordToGuess.ToCharArray();
            int[] charIndex = new int[strWordToChar.Length];

            for (int i = 0; i < strWordToChar.Length; i++)
            {
                charIndex[i] = i;
            }

            for (int i = 0; i < charIndex.Length; i++)
            {
                int randomVal = random.Next(i, charIndex.Length);
                int temp = charIndex[i];
                charIndex[i] = charIndex[randomVal];
                charIndex[randomVal] = temp;
            }

            for (int i = 0; i < strWordToChar.Length - 2; i++)
            {
                strWordToChar[charIndex[i]] = '*';
            }

            return new string(strWordToChar);
        }
        private async void buttonClick_Click(object sender, EventArgs e)
        {
            answerInput = new StringBuilder(userAnswer.Text.ToLower());
            if (guessedWords.Contains(wordToGuess) != true)
            {
                if (answerInput.ToString().Equals(wordToGuess.ToLower())) 
                {
                    guessedWords.Add(wordToGuess);
                    userAnswer.Clear();
                    MessageBox.Show("Congratulations, You Guessed It!");
                    WordBox.Text = wordToGuess;

                    await Task.Delay(1000);

                    wrongGuess.Items.Clear();
                    WordBox.Text = newWordToGuess();
                }
                else
                {
                    wrongGuess.Items.Add(userAnswer.Text);
                    MessageBox.Show("Try Again");
                    userAnswer.Clear();

                }
            } else
            {
                WordBox.Text = wordToGuess;
            }
        }

       
    }
}
