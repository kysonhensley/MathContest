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
            string nameValid = "";
            bool ageValid = true;
            bool gradeValid = true;

            nameValid = NameTextBox.Text;
            if (nameValid == "")
            {
                NameTextBox.BackColor = Color.LightYellow;
            }
            else
            {
                NameTextBox.BackColor = Color.White;
            }
        }
    }
}
