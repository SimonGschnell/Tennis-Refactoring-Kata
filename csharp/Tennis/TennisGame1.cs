using System;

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
            if (playerName == player1Name)
                m_score1 += 1;
            else
                m_score2 += 1;
        }

        public string GetScore()
        {
            if (m_score1 == m_score2)
                return EqualScore();
            if (m_score1 >= 4 || m_score2 >= 4) 
                return AdvantageOrWin(m_score1 - m_score2);
            return DifferentScores();
        }

        private static string AdvantageOrWin(int scoreDifference)
        {
            var leadingPlayer = scoreDifference > 0 ? 1 : 2;
            return IsAdvantage(scoreDifference) 
                ? $"Advantage player{leadingPlayer}" 
                : $"Win for player{leadingPlayer}";
        }

        private static bool IsAdvantage(int minusResult)
        {
            return Math.Abs(minusResult) == 1 ;
        }

        private string DifferentScores()
        {
            return $"{ScoreToString(m_score1)}-{ScoreToString(m_score2)}";
        }

        private string EqualScore()
        {
            return m_score1 < 3 ? $"{ScoreToString(m_score1)}-All" : "Deuce";
        }
    }
}

