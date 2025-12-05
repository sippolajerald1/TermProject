using System;
using System.ComponentModel.DataAnnotations;
using TermProject.Models;

namespace TermProject.Models
{
    public class SportsActivity
    {
        public int Id { get; set; }

        [Required]
        [RegularExpression("^[a-z0-9A-Z ]*$", ErrorMessage = "Please enter numbers and letters.")]
        [StringLength(200, ErrorMessage = "Please enter your activity sport in less than 200 letters. ")]
        public String? SportActivity { get; set; }

        [RegularExpression("^[a-z,0-9 A-Z ]*$", ErrorMessage = "Please enter numbers and letters.")]
        [StringLength(300, ErrorMessage = "[Please describe your equipment in 300 letters or shorter. ")]


        public String? EquipmentType { get; set; }


        [DataType(DataType.Currency)]
        public double? EquipmentAmount { get; set; }

        [RegularExpression("^[0-9]*$", ErrorMessage = "Please enter 0 or above.")]
        public int? NumberOfPlayers { get; set; }

        [RegularExpression("^[0-9]*$", ErrorMessage = "Please enter 0 or above.")]
        public int? NumberOfTeams { get; set; }

        [RegularExpression("^[a-z0-9A-Z ]*$", ErrorMessage = "Please enter numbers and letters.")]
        [StringLength(50)]
        public string? Organizations { get; set; }


        [RegularExpression("^[0-9]*$", ErrorMessage = "Please enter 0 or above.")]

        public decimal? PracticeTime { get; set; } = 0;
        public ICollection<SportsActivityPlayer> SportsActivityPlayers { get; set; } = new List<SportsActivityPlayer>();

    };


         

}