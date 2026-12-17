using System;

namespace Honor.Capstone.Blackjack
{
    public class Card
    {
        private String _suit = "";
        private String _rank = "";

        public Card(String s, String r)
        {
            _suit = s;
            _rank = r;
        }

        public String getSuit()
        {
            return _suit;
        }

        public String getRank()
        {
            return _rank;
        }

        public override String ToString()
        {
            return _rank + " of " + _suit;
        }
    }
}
