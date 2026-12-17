using System;

namespace Honor.Capstone.Blackjack
{
    public class Deck
    {
        private String[] _suits = { "Hearts", "Diamonds", "Spades", "Clubs" };
        private String[] _ranks = { "Ace", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King" };

        public Deck() { }

        public Card[] createDeckOfCards()
        {
            Card[] newDeck = new Card[_suits.Length * _ranks.Length]; // 4 * 13 = 52 cards
            int index = 0;

            for (int s = 0; s < _suits.Length; s++)
            {
                for (int r = 0; r < _ranks.Length; r++)
                {
                    newDeck[index] = new Card(_suits[s], _ranks[r]);
                    index++;
                }
            }

            return newDeck;
        }

        public String[] getSuits()
        {
            return _suits;
        }

        public String[] getRanks()
        {
            return _ranks;
        }
    }
}
