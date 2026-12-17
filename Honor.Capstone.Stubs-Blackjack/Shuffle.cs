// this is not stubbed because it's taken from my old java project

using System;

namespace Honor.Capstone.Blackjack
{
    public class Shuffle
    {
        private Random _random = new Random();

        public Shuffle() { }

        public Card[] shuffleDeck(Card[] sourceDeck)
        {
            Card[] shuffledDeck = new Card[sourceDeck.Length];
            Card[] tempDeck = new Card[sourceDeck.Length];

            for (int n = 0; n < sourceDeck.Length; n++)
            {
                tempDeck[n] = sourceDeck[n];
            }

            for (int n = 0; n < sourceDeck.Length; n++)
            {
                int randomNumber = _random.Next(0, sourceDeck.Length);

                //move on until an unused card is found
                while (tempDeck[randomNumber] == null)
                {
                    randomNumber++;

                    if (randomNumber == sourceDeck.Length)
                    {
                        randomNumber = 0;
                    }
                }

                shuffledDeck[n] = tempDeck[randomNumber];
                tempDeck[randomNumber] = null;
            }

            return shuffledDeck;
        }
    }
}
