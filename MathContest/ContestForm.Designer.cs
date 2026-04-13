namespace MathContest
{
    partial class ContestForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ExitButton = new Button();
            StudentInformatinoGroupBox = new GroupBox();
            GradeTextBox = new TextBox();
            AgeTextBox = new TextBox();
            NameTextBox = new TextBox();
            GradeLabel = new Label();
            AgeLabel = new Label();
            NameLabel = new Label();
            CurrentMathProblemGroupBox = new GroupBox();
            FirstNumberTextBox = new TextBox();
            SecondNumberTextBox = new TextBox();
            StudentAnswerTextBox = new TextBox();
            FirstNumberLabel = new Label();
            SecondNumberLabel = new Label();
            StudentAnswerLabel = new Label();
            MathProblemTypeGroupBox = new GroupBox();
            DivideRadioButton = new RadioButton();
            MultiplyRadioButton = new RadioButton();
            SubtractRadioButton = new RadioButton();
            AddRadioButton = new RadioButton();
            UserButtonsGroupBox = new GroupBox();
            SubmitButton = new Button();
            SummaryButton = new Button();
            ClearButton = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            StudentInformatinoGroupBox.SuspendLayout();
            CurrentMathProblemGroupBox.SuspendLayout();
            MathProblemTypeGroupBox.SuspendLayout();
            UserButtonsGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(6, 274);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(188, 78);
            ExitButton.TabIndex = 0;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // StudentInformatinoGroupBox
            // 
            StudentInformatinoGroupBox.Controls.Add(GradeTextBox);
            StudentInformatinoGroupBox.Controls.Add(AgeTextBox);
            StudentInformatinoGroupBox.Controls.Add(NameTextBox);
            StudentInformatinoGroupBox.Controls.Add(GradeLabel);
            StudentInformatinoGroupBox.Controls.Add(AgeLabel);
            StudentInformatinoGroupBox.Controls.Add(NameLabel);
            StudentInformatinoGroupBox.Location = new Point(12, 12);
            StudentInformatinoGroupBox.Name = "StudentInformatinoGroupBox";
            StudentInformatinoGroupBox.Size = new Size(475, 100);
            StudentInformatinoGroupBox.TabIndex = 1;
            StudentInformatinoGroupBox.TabStop = false;
            StudentInformatinoGroupBox.Text = "Student Information";
            // 
            // GradeTextBox
            // 
            GradeTextBox.Location = new Point(357, 37);
            GradeTextBox.Name = "GradeTextBox";
            GradeTextBox.Size = new Size(56, 23);
            GradeTextBox.TabIndex = 8;
            GradeTextBox.TextChanged += NameTextBox_TextChanged;
            // 
            // AgeTextBox
            // 
            AgeTextBox.Location = new Point(277, 37);
            AgeTextBox.Name = "AgeTextBox";
            AgeTextBox.Size = new Size(49, 23);
            AgeTextBox.TabIndex = 7;
            AgeTextBox.TextChanged += NameTextBox_TextChanged;
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(3, 37);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(200, 23);
            NameTextBox.TabIndex = 6;
            NameTextBox.TextChanged += NameTextBox_TextChanged;
            // 
            // GradeLabel
            // 
            GradeLabel.AutoSize = true;
            GradeLabel.Location = new Point(366, 19);
            GradeLabel.Name = "GradeLabel";
            GradeLabel.Size = new Size(38, 15);
            GradeLabel.TabIndex = 2;
            GradeLabel.Text = "Grade";
            // 
            // AgeLabel
            // 
            AgeLabel.AutoSize = true;
            AgeLabel.Location = new Point(289, 19);
            AgeLabel.Name = "AgeLabel";
            AgeLabel.Size = new Size(28, 15);
            AgeLabel.TabIndex = 1;
            AgeLabel.Text = "Age";
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(3, 19);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(39, 15);
            NameLabel.TabIndex = 0;
            NameLabel.Text = "Name";
            // 
            // CurrentMathProblemGroupBox
            // 
            CurrentMathProblemGroupBox.Controls.Add(FirstNumberTextBox);
            CurrentMathProblemGroupBox.Controls.Add(SecondNumberTextBox);
            CurrentMathProblemGroupBox.Controls.Add(StudentAnswerTextBox);
            CurrentMathProblemGroupBox.Controls.Add(FirstNumberLabel);
            CurrentMathProblemGroupBox.Controls.Add(SecondNumberLabel);
            CurrentMathProblemGroupBox.Controls.Add(StudentAnswerLabel);
            CurrentMathProblemGroupBox.Location = new Point(12, 118);
            CurrentMathProblemGroupBox.Name = "CurrentMathProblemGroupBox";
            CurrentMathProblemGroupBox.Size = new Size(283, 270);
            CurrentMathProblemGroupBox.TabIndex = 2;
            CurrentMathProblemGroupBox.TabStop = false;
            CurrentMathProblemGroupBox.Text = "Current Math Problem";
            // 
            // FirstNumberTextBox
            // 
            FirstNumberTextBox.Location = new Point(6, 60);
            FirstNumberTextBox.Name = "FirstNumberTextBox";
            FirstNumberTextBox.ReadOnly = true;
            FirstNumberTextBox.Size = new Size(200, 23);
            FirstNumberTextBox.TabIndex = 9;
            // 
            // SecondNumberTextBox
            // 
            SecondNumberTextBox.Location = new Point(3, 139);
            SecondNumberTextBox.Name = "SecondNumberTextBox";
            SecondNumberTextBox.ReadOnly = true;
            SecondNumberTextBox.Size = new Size(200, 23);
            SecondNumberTextBox.TabIndex = 10;
            // 
            // StudentAnswerTextBox
            // 
            StudentAnswerTextBox.Location = new Point(6, 218);
            StudentAnswerTextBox.Name = "StudentAnswerTextBox";
            StudentAnswerTextBox.Size = new Size(200, 23);
            StudentAnswerTextBox.TabIndex = 11;
            // 
            // FirstNumberLabel
            // 
            FirstNumberLabel.AutoSize = true;
            FirstNumberLabel.Location = new Point(6, 42);
            FirstNumberLabel.Name = "FirstNumberLabel";
            FirstNumberLabel.Size = new Size(69, 15);
            FirstNumberLabel.TabIndex = 3;
            FirstNumberLabel.Text = "1st Number";
            // 
            // SecondNumberLabel
            // 
            SecondNumberLabel.AutoSize = true;
            SecondNumberLabel.Location = new Point(6, 116);
            SecondNumberLabel.Name = "SecondNumberLabel";
            SecondNumberLabel.Size = new Size(74, 15);
            SecondNumberLabel.TabIndex = 4;
            SecondNumberLabel.Text = "2nd Number";
            // 
            // StudentAnswerLabel
            // 
            StudentAnswerLabel.AutoSize = true;
            StudentAnswerLabel.Location = new Point(6, 200);
            StudentAnswerLabel.Name = "StudentAnswerLabel";
            StudentAnswerLabel.Size = new Size(90, 15);
            StudentAnswerLabel.TabIndex = 5;
            StudentAnswerLabel.Text = "Student Answer";
            // 
            // MathProblemTypeGroupBox
            // 
            MathProblemTypeGroupBox.Controls.Add(DivideRadioButton);
            MathProblemTypeGroupBox.Controls.Add(MultiplyRadioButton);
            MathProblemTypeGroupBox.Controls.Add(SubtractRadioButton);
            MathProblemTypeGroupBox.Controls.Add(AddRadioButton);
            MathProblemTypeGroupBox.Location = new Point(301, 118);
            MathProblemTypeGroupBox.Name = "MathProblemTypeGroupBox";
            MathProblemTypeGroupBox.Size = new Size(186, 270);
            MathProblemTypeGroupBox.TabIndex = 2;
            MathProblemTypeGroupBox.TabStop = false;
            MathProblemTypeGroupBox.Text = "Math Problem Type";
            // 
            // DivideRadioButton
            // 
            DivideRadioButton.AutoSize = true;
            DivideRadioButton.Location = new Point(6, 168);
            DivideRadioButton.Name = "DivideRadioButton";
            DivideRadioButton.Size = new Size(58, 19);
            DivideRadioButton.TabIndex = 3;
            DivideRadioButton.Text = "Divide";
            DivideRadioButton.UseVisualStyleBackColor = true;
            DivideRadioButton.CheckedChanged += AddRadioButton_CheckedChanged;
            // 
            // MultiplyRadioButton
            // 
            MultiplyRadioButton.AutoSize = true;
            MultiplyRadioButton.Location = new Point(6, 127);
            MultiplyRadioButton.Name = "MultiplyRadioButton";
            MultiplyRadioButton.Size = new Size(69, 19);
            MultiplyRadioButton.TabIndex = 2;
            MultiplyRadioButton.Text = "Multiply";
            MultiplyRadioButton.UseVisualStyleBackColor = true;
            MultiplyRadioButton.CheckedChanged += AddRadioButton_CheckedChanged;
            // 
            // SubtractRadioButton
            // 
            SubtractRadioButton.AutoSize = true;
            SubtractRadioButton.Location = new Point(6, 84);
            SubtractRadioButton.Name = "SubtractRadioButton";
            SubtractRadioButton.Size = new Size(69, 19);
            SubtractRadioButton.TabIndex = 1;
            SubtractRadioButton.Text = "Subtract";
            SubtractRadioButton.UseVisualStyleBackColor = true;
            SubtractRadioButton.CheckedChanged += AddRadioButton_CheckedChanged;
            // 
            // AddRadioButton
            // 
            AddRadioButton.AutoSize = true;
            AddRadioButton.Checked = true;
            AddRadioButton.Location = new Point(6, 38);
            AddRadioButton.Name = "AddRadioButton";
            AddRadioButton.Size = new Size(47, 19);
            AddRadioButton.TabIndex = 0;
            AddRadioButton.TabStop = true;
            AddRadioButton.Text = "Add";
            AddRadioButton.UseVisualStyleBackColor = true;
            AddRadioButton.CheckedChanged += AddRadioButton_CheckedChanged;
            // 
            // UserButtonsGroupBox
            // 
            UserButtonsGroupBox.Controls.Add(ExitButton);
            UserButtonsGroupBox.Controls.Add(SubmitButton);
            UserButtonsGroupBox.Controls.Add(SummaryButton);
            UserButtonsGroupBox.Controls.Add(ClearButton);
            UserButtonsGroupBox.Location = new Point(493, 12);
            UserButtonsGroupBox.Name = "UserButtonsGroupBox";
            UserButtonsGroupBox.Size = new Size(200, 376);
            UserButtonsGroupBox.TabIndex = 2;
            UserButtonsGroupBox.TabStop = false;
            // 
            // SubmitButton
            // 
            SubmitButton.Location = new Point(6, 22);
            SubmitButton.Name = "SubmitButton";
            SubmitButton.Size = new Size(188, 78);
            SubmitButton.TabIndex = 3;
            SubmitButton.Text = "Submit";
            SubmitButton.UseVisualStyleBackColor = true;
            SubmitButton.Click += SubmitButton_Click;
            // 
            // SummaryButton
            // 
            SummaryButton.Enabled = false;
            SummaryButton.Location = new Point(6, 190);
            SummaryButton.Name = "SummaryButton";
            SummaryButton.Size = new Size(188, 78);
            SummaryButton.TabIndex = 2;
            SummaryButton.Text = "Summary";
            SummaryButton.UseVisualStyleBackColor = true;
            SummaryButton.Click += SummaryButton_Click;
            // 
            // ClearButton
            // 
            ClearButton.Location = new Point(6, 106);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(188, 78);
            ClearButton.TabIndex = 1;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // ContestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(705, 400);
            Controls.Add(CurrentMathProblemGroupBox);
            Controls.Add(MathProblemTypeGroupBox);
            Controls.Add(UserButtonsGroupBox);
            Controls.Add(StudentInformatinoGroupBox);
            Name = "ContestForm";
            Text = "Math Contest";
            StudentInformatinoGroupBox.ResumeLayout(false);
            StudentInformatinoGroupBox.PerformLayout();
            CurrentMathProblemGroupBox.ResumeLayout(false);
            CurrentMathProblemGroupBox.PerformLayout();
            MathProblemTypeGroupBox.ResumeLayout(false);
            MathProblemTypeGroupBox.PerformLayout();
            UserButtonsGroupBox.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button ExitButton;
        private GroupBox StudentInformatinoGroupBox;
        private Label GradeLabel;
        private Label AgeLabel;
        private Label NameLabel;
        private GroupBox CurrentMathProblemGroupBox;
        private Label FirstNumberLabel;
        private Label SecondNumberLabel;
        private Label StudentAnswerLabel;
        private GroupBox MathProblemTypeGroupBox;
        private GroupBox UserButtonsGroupBox;
        private Button SubmitButton;
        private Button SummaryButton;
        private Button ClearButton;
        private TextBox GradeTextBox;
        private TextBox AgeTextBox;
        private TextBox NameTextBox;
        private TextBox FirstNumberTextBox;
        private TextBox SecondNumberTextBox;
        private TextBox StudentAnswerTextBox;
        private RadioButton DivideRadioButton;
        private RadioButton MultiplyRadioButton;
        private RadioButton SubtractRadioButton;
        private RadioButton AddRadioButton;
        private ContextMenuStrip contextMenuStrip1;
    }
}
