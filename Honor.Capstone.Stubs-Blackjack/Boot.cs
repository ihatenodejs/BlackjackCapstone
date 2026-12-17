using System;

namespace Honor.Capstone.Blackjack
{
    public class Boot
    {
        private int _reshufflePoint = 2 * 52;
        private GenerateDeckToUse _deckGenerator = new GenerateDeckToUse();
        private Card[] _theBoot = null;
        private int _cardToDeal = 0;

        public Boot(Card[] cardsForBoot)
        {
            //keep the shuffled cards for the boot
            //start dealing from the first card
        }

        public Card dealOneCard()
        {
            //when 2 decks are left, build 8 new decks, shuffle them, and start over
            //deal the next card and move to the card after it
        }

        public bool hasReachedReshufflePoint()
        {
            //check whether the boot has 2 decks left
        }

        private void reshuffleBoot()
        {
            //create a fresh boot with 8 decks
            //start dealing from the 1st card again
        }
    }
}
