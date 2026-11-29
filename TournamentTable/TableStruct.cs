using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TournamentTable
{
    public struct TableStruct
    {
        public TableStruct Fill(int place, string teamName, int playedMatches, int wonMatches, int tiedMatches, int lostMatches, int scoredGoals, int lostGoals, int goalsDifference, int points)
        {
            this.place = place;
            this.teamName = teamName;
            this.playedMatches = playedMatches;
            this.wonMatches = wonMatches;
            this.tiedMatches = tiedMatches;
            this.lostMatches = lostMatches;
            this.scoredGoals = scoredGoals;
            this.lostGoals = lostGoals;
            this.goalsDifference = goalsDifference;
            this.points = points;

            return this;
        }

        public int place;
        public string teamName;
        public int playedMatches;
        public int wonMatches;
        public int tiedMatches;
        public int lostMatches;
        public int scoredGoals;
        public int lostGoals;
        public int goalsDifference;
        public int points;
    }
}
