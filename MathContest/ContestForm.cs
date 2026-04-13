//Kyson Hensley
//RCET2265
//Spring 2026
//RollOfTheDiceListBox Program
//https://github.com/kysonhensley/MathContest.git

namespace MathContest
{
    public partial class ContestForm : Form
    {
        public ContestForm()
        {
            InitializeComponent();
            GenerateProblem();
            ValidateFields();
        }

        int correctAnswer = 0;
        int correctCount = 0;
        int incorrectCount = 0;

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //locks submit button until name, age, and grade values are correct
        private void ValidateFields()
        {
            string name = "";
            bool nameValid = true;
            bool ageValid = int.TryParse(AgeTextBox.Text, out int age) && age >= 7 && age <= 11;
            bool gradeValid = int.TryParse(GradeTextBox.Text, out int grade) && grade >= 1 && grade <= 4;

            name = NameTextBox.Text;
            //turns text boxes yellow if user doesnt put the correct value or format
            if (name == "")
            {
                NameTextBox.BackColor = Color.LightYellow;
                nameValid = false;
            }
            else
            {
                NameTextBox.BackColor = SystemColors.Window;
                nameValid = true;
            }

            if (ageValid == false)
            {
                AgeTextBox.BackColor = Color.LightYellow;
            }
            else
            {
                AgeTextBox.BackColor = SystemColors.Window;
            }

            if (gradeValid == false)
            {
                GradeTextBox.BackColor = Color.LightYellow;
            }
            else
            {
                GradeTextBox.BackColor = SystemColors.Window;
            }

            SubmitButton.Enabled = nameValid && ageValid && gradeValid;
        }

        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {
            NewStudent();
            ValidateFields();
        }

        //generates 2 random numbers that are used for the problem. determine which type of problem selected
        private void GenerateProblem()
        {
            int numberOne = 0;
            int numberTwo = 0;

            StudentAnswerTextBox.Clear();

            Random random = new Random();
            numberOne = random.Next(1, 16);
            numberTwo = random.Next(1, numberOne + 1);

            FirstNumberTextBox.Text = numberOne.ToString();
            SecondNumberTextBox.Text = numberTwo.ToString();


            if (AddRadioButton.Checked)
            {
                correctAnswer = numberOne + numberTwo;
            }
            else if (SubtractRadioButton.Checked)
            {
                correctAnswer = numberOne - numberTwo;
            }
            else if (MultiplyRadioButton.Checked)
            {
                correctAnswer = numberOne * numberTwo;
            }
            else if (DivideRadioButton.Checked)
            {
                correctAnswer = numberOne / numberTwo;
            }
        }

        private void AddRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            GenerateProblem();
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(StudentAnswerTextBox.Text, out int studentAnswer))
            {
                MessageBox.Show("Please enter whole number.");
                return;
            }

            if (studentAnswer == correctAnswer)
            {
                MessageBox.Show("Your answer is correct");
                correctCount++;
            }
            else
            {
                MessageBox.Show($"Your answer is incorrect. The correct answer is {correctAnswer}");
                incorrectCount++;
            }

            SummaryButton.Enabled = true;
            GenerateProblem();
        }

        private void SummaryButton_Click(object sender, EventArgs e)
        {
            string message = "";

            message = NameTextBox.Text + ", grade " + GradeTextBox.Text + ", age " + AgeTextBox.Text + "\n" + "Correct: " + correctCount + "\n" + "Incorrect: " + incorrectCount;

            MessageBox.Show(message, "Summary");
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            NameTextBox.Clear();
            AgeTextBox.Clear();
            GradeTextBox.Clear();
            NameTextBox.BackColor = SystemColors.Window;
            AgeTextBox.BackColor = SystemColors.Window;
            GradeTextBox.BackColor = SystemColors.Window;
            AddRadioButton.Checked = true;
            SubtractRadioButton.Checked = false;
            MultiplyRadioButton.Checked = false;
            DivideRadioButton.Checked = false;
            correctCount = 0;
            incorrectCount = 0;
            SummaryButton.Enabled = false;
            ValidateFields();
            GenerateProblem();
            StudentAnswerTextBox.Clear();
        }

        private void NewStudent()
        {
            correctCount = 0;
            incorrectCount = 0;
            SummaryButton.Enabled = false;
        }
    }
}
