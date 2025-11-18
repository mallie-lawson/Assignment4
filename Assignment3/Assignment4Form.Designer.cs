


namespace Assignment3
{
    partial class Assignment4Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Assignment4Form));
            btnDeal = new Button();
            btnSaveHand = new Button();
            btnLoadHand = new Button();
            pic1 = new PictureBox();
            imgLst1 = new ImageList(components);
            pic2 = new PictureBox();
            pic3 = new PictureBox();
            pic4 = new PictureBox();
            pic5 = new PictureBox();
            chk1 = new CheckBox();
            chk2 = new CheckBox();
            chk3 = new CheckBox();
            chk4 = new CheckBox();
            chk5 = new CheckBox();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            btnShowDeck = new Button();
            ((System.ComponentModel.ISupportInitialize)pic1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic5).BeginInit();
            SuspendLayout();
            // 
            // btnDeal
            // 
            btnDeal.Location = new Point(50, 60);
            btnDeal.Name = "btnDeal";
            btnDeal.Size = new Size(93, 48);
            btnDeal.TabIndex = 0;
            btnDeal.Text = "&Deal";
            btnDeal.UseVisualStyleBackColor = true;
            btnDeal.Click += btnDeal_Click;
            // 
            // btnSaveHand
            // 
            btnSaveHand.Location = new Point(464, 60);
            btnSaveHand.Name = "btnSaveHand";
            btnSaveHand.Size = new Size(94, 48);
            btnSaveHand.TabIndex = 1;
            btnSaveHand.Text = "&Save Hand";
            btnSaveHand.UseVisualStyleBackColor = true;
            btnSaveHand.Click += btnSaveHand_Click;
            // 
            // btnLoadHand
            // 
            btnLoadHand.Location = new Point(594, 60);
            btnLoadHand.Name = "btnLoadHand";
            btnLoadHand.Size = new Size(94, 48);
            btnLoadHand.TabIndex = 2;
            btnLoadHand.Text = "&Load Hand";
            btnLoadHand.UseVisualStyleBackColor = true;
            btnLoadHand.Click += btnLoadHand_Click;
            // 
            // pic1
            // 
            pic1.Location = new Point(41, 233);
            pic1.Name = "pic1";
            pic1.Size = new Size(100, 145);
            pic1.TabIndex = 3;
            pic1.TabStop = false;
            // 
            // imgLst1
            // 
            imgLst1.ColorDepth = ColorDepth.Depth32Bit;
            imgLst1.ImageStream = (ImageListStreamer)resources.GetObject("imgLst1.ImageStream");
            imgLst1.TransparentColor = Color.Transparent;
            imgLst1.Images.SetKeyName(0, "King of Clubs");
            imgLst1.Images.SetKeyName(1, "Ace of Clubs");
            imgLst1.Images.SetKeyName(2, "2 of Clubs");
            imgLst1.Images.SetKeyName(3, "3 of Clubs");
            imgLst1.Images.SetKeyName(4, "4 of Clubs");
            imgLst1.Images.SetKeyName(5, "5 of Clubs");
            imgLst1.Images.SetKeyName(6, "6 of Clubs");
            imgLst1.Images.SetKeyName(7, "7 of Clubs");
            imgLst1.Images.SetKeyName(8, "8 of Clubs");
            imgLst1.Images.SetKeyName(9, "9 of Clubs");
            imgLst1.Images.SetKeyName(10, "10 of Clubs");
            imgLst1.Images.SetKeyName(11, "Jack of Clubs");
            imgLst1.Images.SetKeyName(12, "Queen of Clubs");
            imgLst1.Images.SetKeyName(13, "King of Diamonds");
            imgLst1.Images.SetKeyName(14, "Ace of Diamonds");
            imgLst1.Images.SetKeyName(15, "2 of Diamonds");
            imgLst1.Images.SetKeyName(16, "3 of Diamonds");
            imgLst1.Images.SetKeyName(17, "4 of Diamonds");
            imgLst1.Images.SetKeyName(18, "5 of Diamonds");
            imgLst1.Images.SetKeyName(19, "6 of Diamonds");
            imgLst1.Images.SetKeyName(20, "7 of Diamonds");
            imgLst1.Images.SetKeyName(21, "8 of Diamonds");
            imgLst1.Images.SetKeyName(22, "9 of Diamonds");
            imgLst1.Images.SetKeyName(23, "10 of Diamonds");
            imgLst1.Images.SetKeyName(24, "Jack of Diamonds");
            imgLst1.Images.SetKeyName(25, "Queen of Diamonds");
            imgLst1.Images.SetKeyName(26, "King of Hearts");
            imgLst1.Images.SetKeyName(27, "Ace of Hearts");
            imgLst1.Images.SetKeyName(28, "2 of Hearts");
            imgLst1.Images.SetKeyName(29, "3 of Hearts");
            imgLst1.Images.SetKeyName(30, "4 of Hearts");
            imgLst1.Images.SetKeyName(31, "5 of Hearts");
            imgLst1.Images.SetKeyName(32, "6 of Hearts");
            imgLst1.Images.SetKeyName(33, "7 of Hearts");
            imgLst1.Images.SetKeyName(34, "8 of Hearts");
            imgLst1.Images.SetKeyName(35, "9 of Hearts");
            imgLst1.Images.SetKeyName(36, "10 of Hearts");
            imgLst1.Images.SetKeyName(37, "Jack of Hearts");
            imgLst1.Images.SetKeyName(38, "Queen of Hearts");
            imgLst1.Images.SetKeyName(39, "King of Spades");
            imgLst1.Images.SetKeyName(40, "Ace of Spades");
            imgLst1.Images.SetKeyName(41, "2 of Spades");
            imgLst1.Images.SetKeyName(42, "3 of Spades");
            imgLst1.Images.SetKeyName(43, "4 of Spades");
            imgLst1.Images.SetKeyName(44, "5 of Spades");
            imgLst1.Images.SetKeyName(45, "6 of Spades");
            imgLst1.Images.SetKeyName(46, "7 of Spades");
            imgLst1.Images.SetKeyName(47, "8 of Spades");
            imgLst1.Images.SetKeyName(48, "9 of Spades");
            imgLst1.Images.SetKeyName(49, "10 of Spades");
            imgLst1.Images.SetKeyName(50, "Jack of Spades");
            imgLst1.Images.SetKeyName(51, "Queen of Spades");
            // 
            // pic2
            // 
            pic2.Location = new Point(191, 233);
            pic2.Name = "pic2";
            pic2.Size = new Size(100, 145);
            pic2.TabIndex = 4;
            pic2.TabStop = false;
            // 
            // pic3
            // 
            pic3.Location = new Point(342, 233);
            pic3.Name = "pic3";
            pic3.Size = new Size(100, 145);
            pic3.TabIndex = 5;
            pic3.TabStop = false;
            // 
            // pic4
            // 
            pic4.Location = new Point(500, 233);
            pic4.Name = "pic4";
            pic4.Size = new Size(100, 145);
            pic4.TabIndex = 6;
            pic4.TabStop = false;
            // 
            // pic5
            // 
            pic5.Location = new Point(661, 233);
            pic5.Name = "pic5";
            pic5.Size = new Size(100, 145);
            pic5.TabIndex = 7;
            pic5.TabStop = false;
            // 
            // chk1
            // 
            chk1.AutoSize = true;
            chk1.Location = new Point(42, 199);
            chk1.Name = "chk1";
            chk1.Size = new Size(77, 24);
            chk1.TabIndex = 4;
            chk1.Text = "Keep &1";
            chk1.UseVisualStyleBackColor = true;
            // 
            // chk2
            // 
            chk2.AutoSize = true;
            chk2.Location = new Point(191, 199);
            chk2.Name = "chk2";
            chk2.Size = new Size(77, 24);
            chk2.TabIndex = 5;
            chk2.Text = "Keep &2";
            chk2.UseVisualStyleBackColor = true;
            // 
            // chk3
            // 
            chk3.AutoSize = true;
            chk3.Location = new Point(342, 199);
            chk3.Name = "chk3";
            chk3.Size = new Size(77, 24);
            chk3.TabIndex = 6;
            chk3.Text = "Keep &3";
            chk3.UseVisualStyleBackColor = true;
            // 
            // chk4
            // 
            chk4.AutoSize = true;
            chk4.Location = new Point(500, 199);
            chk4.Name = "chk4";
            chk4.Size = new Size(77, 24);
            chk4.TabIndex = 7;
            chk4.Text = "Keep &4";
            chk4.UseVisualStyleBackColor = true;
            // 
            // chk5
            // 
            chk5.AutoSize = true;
            chk5.Location = new Point(661, 199);
            chk5.Name = "chk5";
            chk5.Size = new Size(77, 24);
            chk5.TabIndex = 9;
            chk5.Text = "Keep &5";
            chk5.UseVisualStyleBackColor = true;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.FileOk += saveFileDialog1_FileOk;
            // 
            // btnShowDeck
            // 
            btnShowDeck.Location = new Point(175, 60);
            btnShowDeck.Name = "btnShowDeck";
            btnShowDeck.Size = new Size(93, 48);
            btnShowDeck.TabIndex = 10;
            btnShowDeck.Text = "S&how Deck";
            btnShowDeck.UseVisualStyleBackColor = true;
            btnShowDeck.Click += btnShowDeck_Click;
            // 
            // Assignment4Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShowDeck);
            Controls.Add(chk5);
            Controls.Add(chk4);
            Controls.Add(chk3);
            Controls.Add(chk2);
            Controls.Add(chk1);
            Controls.Add(pic5);
            Controls.Add(pic4);
            Controls.Add(pic3);
            Controls.Add(pic2);
            Controls.Add(pic1);
            Controls.Add(btnLoadHand);
            Controls.Add(btnSaveHand);
            Controls.Add(btnDeal);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Assignment4Form";
            Text = "Assignment4Form";
            ((System.ComponentModel.ISupportInitialize)pic1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDeal;
        private Button btnSaveHand;
        private Button btnLoadHand;
        private PictureBox pic1;
        private ImageList imgLst1;
        private PictureBox pic2;
        private PictureBox pic3;
        private PictureBox pic4;
        private PictureBox pic5;
        private CheckBox chk1;
        private CheckBox chk2;
        private CheckBox chk3;
        private CheckBox chk4;
        private CheckBox chk5;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private Button btnShowDeck;
    }
}
