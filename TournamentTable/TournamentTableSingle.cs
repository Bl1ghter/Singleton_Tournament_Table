using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TournamentTable
{
    public class TournamentTableSingle
    {
        private static TournamentTableSingle tournamentTableSingle;

        public List<TableStruct> table = new List<TableStruct>();

        private List<string> columnTexts = new List<string> { "Місце", "Команда", "Зіграні Матчи", "Виграшні", "Ніч'ї", "Програшні", "Забиті м'ячи", "Пропущені м'ячи", "Різниця голів", "Очки" };
        private List<string> columnNames = new List<string> { "Place", "Team", "PlayedMatches", "WonMatches", "TieMatches", "LostMathces", "ScoredGoals", "LostGoals", "GoalDifference", "Points" };
        
        public TournamentTableSingle()
        {
            TableStruct tableStruct = new TableStruct
            {
                place = 1,
                teamName = "Динамо",
                playedMatches = 10,
                wonMatches = 8,
                tiedMatches = 1,
                lostMatches = 1,
                scoredGoals = 24,
                lostGoals = 7,
                goalsDifference = 17,
                points = 25
            };

            TableStruct tableStruct1 = new TableStruct
            {
                place = 2,
                teamName = "Шахтар",
                playedMatches = 10,
                wonMatches = 7,
                tiedMatches = 2,
                lostMatches = 1,
                scoredGoals = 22,
                lostGoals = 9,
                goalsDifference = 13,
                points = 23
            };

            TableStruct tableStruct2 = new TableStruct
            {
                place = 3,
                teamName = "Кривбас",
                playedMatches = 10,
                wonMatches = 6,
                tiedMatches = 1,
                lostMatches = 3,
                scoredGoals = 15,
                lostGoals = 11,
                goalsDifference = 4,
                points = 19
            };

            AddToTable(tableStruct);
            AddToTable(tableStruct1);
            AddToTable(tableStruct2);
        }

        public static TournamentTableSingle GetInstance()
        {
            if(tournamentTableSingle == null)
            {
                tournamentTableSingle = new TournamentTableSingle();
            }

            return tournamentTableSingle;
        }

        public void AddToTable(TableStruct tableStruct)
        {
            table.Add(tableStruct);
        }

        public void AddToTable(int place, string teamName, int playedMatches, int wonMatches, int tiedMatches, int lostMatches, int scoredGoals, int lostGoals, int goalsDifference, int points)
        {
            TableStruct tableStruct = new TableStruct();

            table.Add(tableStruct.Fill(place, teamName, playedMatches, wonMatches, tiedMatches, lostMatches, scoredGoals, lostGoals, goalsDifference, points));
        }

        public void FillFormTable(DataGridView dataGridView)
        {
            for (int i = 0; i < columnTexts.Count; i++)
            {
                dataGridView.Columns.Add(columnNames[i], columnTexts[i]);
            }

            for (int i = 0; i < table.Count; i++)
            {
                int rowIndex = dataGridView.Rows.Add();

                dataGridView.Rows[rowIndex].Cells[0].Value = table[i].place;
                dataGridView.Rows[rowIndex].Cells[1].Value = table[i].teamName;
                dataGridView.Rows[rowIndex].Cells[2].Value = table[i].playedMatches;
                dataGridView.Rows[rowIndex].Cells[3].Value = table[i].wonMatches;
                dataGridView.Rows[rowIndex].Cells[4].Value = table[i].tiedMatches;
                dataGridView.Rows[rowIndex].Cells[5].Value = table[i].lostMatches;
                dataGridView.Rows[rowIndex].Cells[6].Value = table[i].scoredGoals;
                dataGridView.Rows[rowIndex].Cells[7].Value = table[i].lostGoals;
                dataGridView.Rows[rowIndex].Cells[8].Value = table[i].goalsDifference;
                dataGridView.Rows[rowIndex].Cells[9].Value = table[i].points;
            }
        }
    }
}
