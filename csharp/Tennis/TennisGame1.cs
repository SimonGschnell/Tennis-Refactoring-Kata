namespace Tennis
{
    public class TennisGame1 : ITennisGame
    {
        private int m_score1 = Love;
        private int m_score2 = Love;
        private string player1Name;
        private string player2Name;

        private const int Love = 0;
        private const int Fifteen = 1;
        private const int Thirty = 2;
        private const int Forty = 3;

        private static string ScoreToString(int score)
        {
            return score switch
            {
                Love => nameof(Love),
                Fifteen => nameof(Fifteen),
                Thirty => nameof(Thirty),
                Forty => nameof(Forty),
                _ => null
            };
        }
        
        public TennisGame1(string player1Name, string player2Name)
        {
            this.player1Name = player1Name;
            this.player2Name = player2Name;
        }

        public void WonPoint(string playerName)
        {
            if (playerName == "player1")
                m_score1 += 1;
            else
                m_score2 += 1;
        }

        public string GetScore()
        {
            if (m_score1 == m_score2)
            {
                return EqualScoresCalculation();
            }
            if (m_score1 < 4 && m_score2 < 4)
            {
                return ScoresBelow4Calculation();
            }
            return ScoresGreaterEqual4Calculation();
        }

        private string ScoresGreaterEqual4Calculation()
        {
            var minusResult = m_score1 - m_score2;
            var score = minusResult switch
            {
                1 => "Advantage player1",
                -1 => "Advantage player2",
                >= 2 => "Win for player1",
                _ => "Win for player2"
            };
            return score;
        }

        private string ScoresBelow4Calculation()
        {
            var finalScore = "";
            for (var i = 1; i < 3; i++)
            {
                int tempScore;
                if (i == 1) tempScore = m_score1;
                else
                {
                    finalScore += "-";
                    tempScore = m_score2;
                }

                switch (tempScore)
                {
                    case Love:
                        finalScore += nameof(Love);
                        break;
                    case Fifteen:
                        finalScore += nameof(Fifteen);
                        break;
                    case Thirty:
                        finalScore += nameof(Thirty);
                        break;
                    case Forty:
                        finalScore += nameof(Forty);
                        break;
                }
            }

            return finalScore;
        }

        private string EqualScoresCalculation()
        {
            return m_score1 switch
            {
                0 => "Love-All",
                1 => "Fifteen-All",
                2 => "Thirty-All",
                _ => "Deuce"
            };
        }
    }
}

