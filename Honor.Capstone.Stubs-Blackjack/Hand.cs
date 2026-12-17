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
            //save the card in the next open spot and raise the card count
        }

        public Card[] getCards()
        {
            //return only the cards that have been dealt, not the empty spots
        }

        public int calculateTotal()
        {
            //add every card with each ace counted as 11
            //drop an ace to 1 whenever the total would go over 21
        }

        public bool isBust()
        {
            //the hand busts when the total is over 21
        }

        public void clearHand()
        {
            //reset the card count so the hand is empty for the next round
        }
    }
}
