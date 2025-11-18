using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4Form;

public class Decks
{
    private List<Card> cards = new(); 
    private ImageList imageList;
    private Random random;

    public Decks(ImageList imageList)
    {
        this.imageList = imageList;
        this.cards = new List<Card>();
        this.random = new Random();

        Shuffle();
    }
    //Got help from Chatgpt on this one^

    public void Shuffle()
    {
        this.cards.Clear();

        for (int i = 0; i < imageList.Images.Count; i++)
        {
            string name = imageList.Images.Keys[i];
            cards.Add(new Card(i, imageList.Images[i], name));

        }
        int numCardsInDeck = 52;

        for (int i = cards.Count - 1; i >= 1; i--)
        {
            int j = random.Next(0, i + 1);
            var temp = cards[i];
            cards[i] = cards[j];
            cards[j] = temp;
        }
    }

    public Card DealCard()
    {
        if (cards.Count == 0)
            return Card.NoCard;
        else
        {
            Card top = cards[0];
            cards.RemoveAt(0);
            return top;
        }
    }

    public bool SaveHand(string filename, Card[] hand)
    {
        try
        {
            using (StreamWriter write = new StreamWriter(filename))
            {
                for(int i = 0; i < hand.Length; i++)
                {
                    write.WriteLine(hand[i].Id);
                }
            }
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool LoadHand(string filename, Card[] hand)
    {
        try
        {
            using (StreamReader read = new StreamReader(filename))
            {
                for (int i = 0; i < hand.Length; i++)
                {
                    string line = read.ReadLine();
                    if (line == null)
                        return false;
                    else if(int.TryParse(line, out int id))
                    {
                        hand[i] = new Card(id, imageList.Images[id], imageList.Images.Keys[id]);
                    }
                    else
                        return false;
                }
            }
            return true;
        }
        catch
        {
            return false;
        }
    }

    public int Count
    {
        get { return cards.Count; }
    }

    public Card GetCard(int index)
    {
        if(index >= 0 && index < cards.Count)
            return cards[index];

        return Card.NoCard;
    }

    public void SwapCards(int index1, int index2)
    {
        if(index1 >= 0 && index1 < cards.Count && index2 >= 0 && index2 < cards.Count)
        {
            Card temp = cards[index1];
            cards[index1] = cards[index2];
            cards[index2] = temp;
        }
    }

}
