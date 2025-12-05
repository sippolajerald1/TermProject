namespace TermProject.Models
{
    public class Player
    {

        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Position { get; set; }
        public int Number { get; set; }
        public double Salary { get; set; }




        public ICollection<SportsActivityPlayer> SportsActivityPlayers { get; set; } = new List<SportsActivityPlayer>();
    }
}
