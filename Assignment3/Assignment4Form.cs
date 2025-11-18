using Assignment4Form;
using System.Security.Authentication.ExtendedProtection;

namespace Assignment3
{
    public partial class Assignment4Form : Form
    {
        private const int HAND = 5;
        private const int NUM_CARDS_IN_DECK = 52;

        private DeckForm? deckForm;
        private Decks deck;
        Card[] handArray = new Card[HAND];
        Random randCard = new Random();
        ImageList imglstCards;

        PictureBox[] cardBoxes;
        CheckBox[] keepBoxes;

        private const string READ_FILE = "C:\\Users\\malli\\source\\repos\\Assignment3\\Read.txt";
        private const string WRITE_FILE = "";


        public Assignment4Form()
        {
            InitializeComponent();
            deck = new Decks(imgLst1);
            imglstCards = imgLst1;
            handArray = new Card[HAND];

            cardBoxes = new PictureBox[] { pic1, pic2, pic3, pic4, pic5 };
            keepBoxes = new CheckBox[] { chk1, chk2, chk3, chk4, chk5 };

            for (int i = 0; i < HAND; i++)
            {
                int index = i;
                cardBoxes[i].Click += (s, e) =>
                {
                    keepBoxes[index].Checked = !keepBoxes[index].Checked;
                };
            }
            deck.Shuffle();
            deckForm?.UpdateDeck();
            DealHand();
        }


        private void DealHand()
        {

            for (int i = 0; i < HAND; i++)
            {
                if (keepBoxes == null || !keepBoxes[i].Checked)
                {
                    handArray[i] = deck.DealCard();
                }
            }

            UpdateHandDisplay();
            deckForm?.UpdateDeck();
        }

        private void UpdateHandDisplay()
        {
            pic1.Image = handArray[0].CardImage;
            pic2.Image = handArray[1].CardImage;
            pic3.Image = handArray[2].CardImage;
            pic4.Image = handArray[3].CardImage;
            pic5.Image = handArray[4].CardImage;
        }

        private void SaveHand()
        {
            saveFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.ShowDialog();
        }

        private void LoadHand()
        {
            openFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            openFileDialog1.DefaultExt = "txt";
            openFileDialog1.ShowDialog();
        }
        private void btnDeal_Click(object sender, EventArgs e)
        {
            DealHand();
        }

        private void btnLoadHand_Click(object sender, EventArgs e)
        {
            SaveHand();
        }
        private void btnSaveHand_Click(object sender, EventArgs e)
        {
            LoadHand();
        }

        private void saveFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                using (StreamWriter write = new StreamWriter(saveFileDialog1.FileName))
                {
                    for (int i = 0; i < HAND; i++)
                    {
                        write.WriteLine(handArray[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving file");
            }
        }

        private void saveFileDialog1_FileCancel(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!deck.LoadHand(openFileDialog1.FileName, handArray))
            {
                MessageBox.Show("Error loading file");
            }
            UpdateHandDisplay();
            deckForm?.UpdateDeck();
        }
        //Used AI for help on this one^
        private void openFileDialog1_FileCancel(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void btnShowDeck_Click(object sender, EventArgs e)
        {
            if (deckForm == null || !deckForm.Visible)
            {
                deckForm = new DeckForm(deck);
                deckForm.Show(); 
            }
            else
            {
                deckForm.BringToFront();
            }
        }
        //Got help^
    }
}
