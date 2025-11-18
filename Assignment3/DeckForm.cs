using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment4Form
{
    public partial class DeckForm : Form
    {
        private Decks deck;
        public DeckForm(Decks deckRef)
        {
            InitializeComponent();
            deck = deckRef;
        }

        public void UpdateDeck()
        {
            lstCards.Items.Clear();

            for (int i = 0; i < deck.Count; i++)
            {
                Card c = deck.GetCard(i);
                lstCards.Items.Add(c);
            }
        }

        private void Deck_Load(object? sender, EventArgs e)
        {
            UpdateDeck();
        }

        private void lstCards_SelectedIndexChanged(object sender, EventArgs e)
        {
            Card? card = (Card?)lstCards.SelectedItem;

            picBox1.Image = card?.CardImage;
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            int position = lstCards.SelectedIndex;
            if(position > 0 && position < deck.Count)
            {
                int newPosition = position - 1;
                deck.SwapCards(position, newPosition);
                UpdateDeck();
                lstCards.SetSelected(newPosition, true);
            }
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            int position = lstCards.SelectedIndex;
            if (position > 0 && position < deck.Count)
            {
                int newPosition = position + 1;
                deck.SwapCards(position, newPosition);
                UpdateDeck();
                lstCards.SetSelected(newPosition, true);
            }
        }
    }
}
