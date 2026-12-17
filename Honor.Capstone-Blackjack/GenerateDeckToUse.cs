using System;

namespace Honor.Capstone.Blackjack
{
    public class GenerateDeckToUse
    {
        private int _numberOfDecks = 8;
        private Deck _theDeck = new Deck();
        private Shuffle _theShuffle = new Shuffle();

        public GenerateDeckToUse() { }

        public Card[] createBoot()
        {
            Card[] oneDeck = _theDeck.createDeckOfCards();
            Card[] boot = new Card[oneDeck.Length * _numberOfDecks];

            for (int d = 0; d < _numberOfDecks; d++)
            {
                for (int n = 0; n < oneDeck.Length; n++)
                {
                    boot[d * oneDeck.Length + n] = oneDeck[n];
                }
            }

            return _theShuffle.shuffleDeck(boot);
        }
    }
}
