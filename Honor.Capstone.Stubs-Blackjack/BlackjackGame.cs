using System;

namespace Honor.Capstone.Blackjack
{
    public class BlackjackGame
    {
        private Boot _theBoot = null;
        private Hand _playerHand = new Hand();
        private Hand _dealerHand = new Hand();
        private bool _playerHasStayed = false;

        public BlackjackGame()
        {
            //create the boot with 8 shuffled decks
        }

        public void startNewHand()
        {
            //clear both hands and reset the player's turn
            //deal one hidden card to the player, then one hidden card to the dealer
            //deal one visible card to the player, then one visible card to the dealer
            //turn the player's hidden card face up before the player decides to hit or stay
        }

        public void hit()
        {
            //deal 1 visible card to the player
            //a bust ends the hand and the dealer wins
        }

        public void stay()
        {
            //freeze the player's hand and move the turn to the dealer
        }

        public void playDealerTurn()
        {
            //turn the dealer's hidden card face up
            //deal the dealer another card while the total is under 17
            //stop the dealer at 17 or more
        }

        public String determineResult()
        {
            //compare the totals: the player wins, the dealer wins, or it is a push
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
