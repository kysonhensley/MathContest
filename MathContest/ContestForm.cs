namespace MathContest
{
    public partial class ContestForm : Form
    {
        public ContestForm()
        {
            InitializeComponent();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ValidateFields()
        {
            string name = "";
            bool nameValid = true;
            bool ageValid = true;
            bool gradeValid = true;

            name = NameTextBox.Text;
            if (name == "")
            {
                NameTextBox.BackColor = Color.LightYellow;
                nameValid = false;
            }
            else
            {
                NameTextBox.BackColor = Color.White;
                nameValid = true;
            }

            ageValid = int.TryParse(AgeTextBox.Text, out int age) && age >= 7 && age <= 11;
            gradeValid = int.TryParse(GradeTextBox.Text, out int grade) && grade >= 1 && grade <= 4;

            SubmitButton.Enabled = nameValid && ageValid && gradeValid;
        }


    }
}
