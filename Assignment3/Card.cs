using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4Form;

public class Card
{
    public Card(int id, Image? image, string name)
    {
        Id = id;
        CardImage = image;
        Name = name;
    }
    public int Id { get; set; }

    public Image? CardImage { get; }

    public static readonly Card NoCard = new Card(-1, null, "No Card");

    public override string ToString()
    {
        return Name;
    }

    public string Name { get; init; }

    public static readonly Card Empty = new Card(-1, null, "No Card");
    //Got help^
    
}