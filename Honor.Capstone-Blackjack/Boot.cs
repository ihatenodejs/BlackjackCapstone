using System;

namespace Honor.Capstone.Blackjack
{
    public class Boot
    {
        //the boot reshuffles itself when 2 decks are left
        private int _reshufflePoint = 2 * 52; // 104 cards
        private GenerateDeckToUse _deckGenerator = new GenerateDeckToUse();
        private Card[] _theBoot;
        private int _cardToDeal;

        public Boot(Card[] cardsForBoot)
        {
            _theBoot = cardsForBoot;
            _cardToDeal = 0;
        }

        public Card dealOneCard()
        {
            if (hasReachedReshufflePoint())
                reshuffleBoot();

            Card nextCard = _theBoot[_cardToDeal];
            _cardToDeal++;
            return nextCard;
        }

        public bool hasReachedReshufflePoint()
        {
            return _theBoot.Length - _cardToDeal <= _reshufflePoint;
        }

        private void reshuffleBoot()
        {
            _theBoot = _deckGenerator.createBoot();
            _cardToDeal = 0;
        }
    }
}
