namespace Assignment4Form
{
    partial class DeckForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCards = new Label();
            lstCards = new ListBox();
            picBox1 = new PictureBox();
            btnUp = new Button();
            btnDown = new Button();
            ((System.ComponentModel.ISupportInitialize)picBox1).BeginInit();
            SuspendLayout();
            // 
            // lblCards
            // 
            lblCards.AutoSize = true;
            lblCards.Location = new Point(61, 48);
            lblCards.Name = "lblCards";
            lblCards.Size = new Size(46, 20);
            lblCards.TabIndex = 0;
            lblCards.Text = "&Cards";
            // 
            // lstCards
            // 
            lstCards.FormattingEnabled = true;
            lstCards.Location = new Point(61, 88);
            lstCards.Name = "lstCards";
            lstCards.Size = new Size(148, 204);
            lstCards.TabIndex = 1;
            lstCards.SelectedIndexChanged += lstCards_SelectedIndexChanged;
            // 
            // picBox1
            // 
            picBox1.Location = new Point(505, 48);
            picBox1.Name = "picBox1";
            picBox1.Size = new Size(176, 224);
            picBox1.TabIndex = 2;
            picBox1.TabStop = false;
            // 
            // btnUp
            // 
            btnUp.Location = new Point(324, 63);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(72, 56);
            btnUp.TabIndex = 3;
            btnUp.Text = "&Up";
            btnUp.UseVisualStyleBackColor = true;
            btnUp.Click += btnUp_Click;
            // 
            // btnDown
            // 
            btnDown.Location = new Point(324, 190);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(72, 56);
            btnDown.TabIndex = 4;
            btnDown.Text = "&Down";
            btnDown.UseVisualStyleBackColor = true;
            btnDown.Click += btnDown_Click;
            // 
            // DeckForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDown);
            Controls.Add(btnUp);
            Controls.Add(picBox1);
            Controls.Add(lstCards);
            Controls.Add(lblCards);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DeckForm";
            Text = "Deck";
            Load += Deck_Load;
            ((System.ComponentModel.ISupportInitialize)picBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCards;
        private ListBox lstCards;
        private PictureBox picBox1;
        private Button btnUp;
        private Button btnDown;
    }
}