using System;

namespace Honor.Capstone.Blackjack
{
    public class BlackjackGame
    {
        private Boot _theBoot;
        private Hand _playerHand = new Hand();
        private Hand _dealerHand = new Hand();
        private bool _playerHasStayed = false;

        public BlackjackGame()
        {
            _theBoot = new Boot(new GenerateDeckToUse().createBoot());
        }

        public void startNewHand()
        {
            _playerHand.clearHand();
            _dealerHand.clearHand();
            _playerHasStayed = false;

            //one hidden card each, then one visible card each
            _playerHand.addCard(_theBoot.dealOneCard());
            _dealerHand.addCard(_theBoot.dealOneCard());
            _playerHand.addCard(_theBoot.dealOneCard());
            _dealerHand.addCard(_theBoot.dealOneCard());
        }

        public void hit()
        {
            if (_playerHasStayed || _playerHand.isBust())
                return;

            _playerHand.addCard(_theBoot.dealOneCard());
        }

        public void stay()
        {
            _playerHasStayed = true;
        }

        public void playDealerTurn()
        {
            while (_dealerHand.calculateTotal() < 17)
            {
                _dealerHand.addCard(_theBoot.dealOneCard());
            }
        }

        public String determineResult()
        {
            if (_playerHand.isBust())
                return "Dealer wins";
            if (_dealerHand.isBust())
                return "Player wins";

            int playerTotal = _playerHand.calculateTotal();
            int dealerTotal = _dealerHand.calculateTotal();

            if (playerTotal > dealerTotal)
                return "Player wins";
            if (playerTotal < dealerTotal)
                return "Dealer wins";

            return "Push";
        }

        public Hand getPlayerHand()
        {
            return _playerHand;
        }

        public Hand getDealerHand()
        {
            return _dealerHand;
        }
    }
}
