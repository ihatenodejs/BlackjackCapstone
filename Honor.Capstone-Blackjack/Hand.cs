using System;

namespace Honor.Capstone.Blackjack
{
    public class Hand
    {
        //the lowest a card can count is 1, so 21 cards is the most a hand can hold without busting
        private Card[] _cards = new Card[22];
        private int _cardCount = 0;

        public Hand() { }

        public void addCard(Card c)
        {
            _cards[_cardCount] = c;
            _cardCount++;
        }

        public Card[] getCards()
        {
            Card[] dealtCards = new Card[_cardCount];

            for (int n = 0; n < _cardCount; n++)
            {
                dealtCards[n] = _cards[n];
            }

            return dealtCards;
        }

        public int calculateTotal()
        {
            //count every ace as 11 first, then lower aces to 1 one at a time while the total is over 21
            int total = 0;
            int aces = 0;

            for (int n = 0; n < _cardCount; n++)
            {
                String rank = _cards[n].getRank();

                if (rank == "Ace")
                {
                    total += 11;
                    aces++;
                }
                else if (rank == "Jack" || rank == "Queen" || rank == "King")
                {
                    total += 10;
                }
                else
                {
                    total += Convert.ToInt16(rank);
                }
            }

            while (total > 21 && aces > 0)
            {
                total -= 10;
                aces--;
            }

            return total;
        }

        public bool isBust()
        {
            return calculateTotal() > 21;
        }

        public void clearHand()
        {
            _cardCount = 0;
        }
    }
}
