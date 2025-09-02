namespace WordGuessingGame
{
    partial class frmGuessWord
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
            buttonClick = new Button();
            userAnswer = new TextBox();
            WordBox = new Label();
            label2 = new Label();
            wrongGuess = new ListBox();
            wordDef = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // buttonClick
            // 
            buttonClick.BackColor = Color.DarkSeaGreen;
            buttonClick.FlatStyle = FlatStyle.Flat;
            buttonClick.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonClick.ForeColor = Color.White;
            buttonClick.Location = new Point(162, 205);
            buttonClick.Name = "buttonClick";
            buttonClick.Size = new Size(192, 38);
            buttonClick.TabIndex = 0;
            buttonClick.Text = "Guess";
            buttonClick.UseVisualStyleBackColor = false;
            buttonClick.Click += buttonClick_Click;
            // 
            // userAnswer
            // 
            userAnswer.Font = new Font("Georgia", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userAnswer.Location = new Point(78, 170);
            userAnswer.Name = "userAnswer";
            userAnswer.Size = new Size(358, 29);
            userAnswer.TabIndex = 1;
            userAnswer.TextChanged += userAnswer_TextChanged;
            // 
            // WordBox
            // 
            WordBox.BackColor = Color.DarkSeaGreen;
            WordBox.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            WordBox.Location = new Point(27, 51);
            WordBox.Name = "WordBox";
            WordBox.Size = new Size(448, 107);
            WordBox.TabIndex = 2;
            WordBox.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.DarkSeaGreen;
            label2.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(492, 51);
            label2.Name = "label2";
            label2.Size = new Size(275, 25);
            label2.TabIndex = 3;
            label2.Text = "Wrong Guess";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // wrongGuess
            // 
            wrongGuess.Font = new Font("Georgia", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            wrongGuess.FormattingEnabled = true;
            wrongGuess.Location = new Point(492, 79);
            wrongGuess.Name = "wrongGuess";
            wrongGuess.Size = new Size(275, 212);
            wrongGuess.TabIndex = 4;
            // 
            // wordDef
            // 
            wordDef.BackColor = Color.DarkSeaGreen;
            wordDef.Font = new Font("Georgia", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            wordDef.Location = new Point(79, 259);
            wordDef.Name = "wordDef";
            wordDef.Size = new Size(396, 182);
            wordDef.TabIndex = 5;
            wordDef.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.BackColor = Color.DarkSeaGreen;
            label3.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 259);
            label3.Name = "label3";
            label3.Size = new Size(46, 182);
            label3.TabIndex = 6;
            label3.Text = "C\r\nL\r\nU\r\nE";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmGuessWord
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(wordDef);
            Controls.Add(wrongGuess);
            Controls.Add(label2);
            Controls.Add(WordBox);
            Controls.Add(userAnswer);
            Controls.Add(buttonClick);
            Name = "frmGuessWord";
            Text = "Guess The Word";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonClick;
        private TextBox userAnswer;
        private Label WordBox;
        private Label label2;
        private ListBox wrongGuess;
        private Label wordDef;
        private Label label3;
    }
}
