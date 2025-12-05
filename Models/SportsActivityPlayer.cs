using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.ComponentModel;

namespace TermProject.Models
{
    public class SportsActivityPlayer
    {
        //Composite Key and foreign key
        [DisplayName("SportsActivity ID")]

        public int SportsActivityID { get; set; }

        // Composite Key and foreign key
        [DisplayName("Player ID")]

        public int PlayerID { get; set; }

        //Navigation Property
        public SportsActivity? SportsActivity { get; set; }
        public Player? Player { get; set; }
    }
}
