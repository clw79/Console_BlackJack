using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
namespace BlackJack
{
    internal class PointCalculations
    {
        //Calculates the total points of the hand by looping and adding each card to the total.
        public int PointTotal(List<CardModel> Hand)
        {
            int Points = 0;
            foreach (CardModel card in Hand)
            {
                Points += card.PointValue;
            }
            return Points;
        }

        //Loops the list to write each cards Number, Suit, and PointValue to console.
        public static void Display(List<CardModel> Hand)
        {
            foreach (CardModel card in Hand)
            {
                Console.WriteLine("{0} of {1}, {2} points", card.Number, card.Suit, card.PointValue);
            }
        }

        public int AdjustForAces(List<CardModel> Hand)
        {   
            int total = PointTotal(Hand);

            //While the hand is busted, change one Ace from eleven to one and recalculate.
            //Stops when the hand is no longer busted or no eleven-point Aces are left.
            while (total > 21)
            {
                CardModel ace = Hand.Find(card => card.PointValue == 11);
                if (ace == null)
                {
                    break;
                }
                ace.PointValue = 1;
                total = PointTotal(Hand);
            }        
            return total;
        }

        // PointCalculations.cs — add inside the class
        public static bool IsSoft17(List<CardModel> hand, int points)
        {
            return points == 17 && hand.Exists(card => card.PointValue == 11);
        }
    }
}

