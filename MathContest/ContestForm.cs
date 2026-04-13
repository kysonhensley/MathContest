namespace MathContest
{
    public partial class ContestForm : Form
    {
        public ContestForm()
        {
            InitializeComponent();
            ValidateFields();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ValidateFields()
        {
            string name = "";
            bool nameValid = true;
            bool ageValid = int.TryParse(AgeTextBox.Text, out int age) && age >= 7 && age <= 11;
            bool gradeValid = int.TryParse(GradeTextBox.Text, out int grade) && grade >= 1 && grade <= 4;

            name = NameTextBox.Text;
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
            ValidateFields();
        }
    }
}
