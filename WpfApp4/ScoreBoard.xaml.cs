using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp4
{
    public class Photo
    {
        public int photoId { get; private set; }
        public string photoName { get; private set; }
        public string photoUrl { get; private set; }
    }
    public class Team
    {
        public int teamId { get; private set; }
        public string teamName { get; private set; }
        public Photo photo { get; private set; }
    }
    public class Match
    {
        public int matchId { get; private set; }
        public int gameWeek { get; private set; }
        public DateTime gameDate { get; private set; }
        public Team HomeTeam { get; private set; }
        public Team AwayTeam { get; private set; } 
    }
    public class Score
    {
        public int homeScore {  get; set; }
        public int awayScore { get; set; }
    }
    public partial class ScoreBoard : UserControl
    {
        public Match match { get; private set; }
        public Score score { get; set; }

        public ScoreBoard()
        {
            this.match = new Match();
            this.score.homeScore = 3;
            this.score.awayScore = 4;
            InitializeComponent();
            DataContext = this; 

        }
    }

}
