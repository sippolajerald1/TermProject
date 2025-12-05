using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace TermProject.Models
{
    public class WinterContext : DbContext
    {
        public WinterContext(DbContextOptions<WinterContext> options) : base(options)
        { }

        public DbSet<SportsActivity> SportsActivity { get; set; } = null!;
        public DbSet<SportsActivityPlayer> SportsActivityPlayers { get; set; } = null!;
        public DbSet<Player> Players { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Composite key for SportActivityPlayer
            modelBuilder.Entity<SportsActivityPlayer>().HasKey(d => new { d.SportsActivityID, d.PlayerID });
            //one to many relationship between SportsActivity and SportsActivityPlayer
            modelBuilder.Entity<SportsActivityPlayer>().HasOne(d1 => d1.SportsActivity)
                .WithMany(d => d.SportsActivityPlayers).HasForeignKey(d1 => d1.SportsActivityID);
            // one to many relationship between Player and SportsActivityPlayer
            modelBuilder.Entity<SportsActivityPlayer>().HasOne(d1 => d1.Player)
                .WithMany(d => d.SportsActivityPlayers).HasForeignKey(d1 => d1.PlayerID);



            {
                modelBuilder.Entity<SportsActivity>().HasData(

                    new SportsActivity
                    {
                        Id = 1,
                        SportActivity = "Skiing",
                        EquipmentType = "Skis, Helmut, Poles",
                        EquipmentAmount = 1000.00,
                        NumberOfPlayers = 1
                    },

                    new SportsActivity
                    {
                        Id = 2,
                        SportActivity = "Hockey",
                        EquipmentType = "Helmut, gloves, pads, stick, skates",
                        EquipmentAmount = 2500.00,
                        NumberOfPlayers = 12,
                        Organizations = "NHL",
                        PracticeTime = 60,
                    },

                    new SportsActivity
                    {
                        Id = 3,
                        SportActivity = "Football",
                        EquipmentType = "Helmut, pads, cleates, Uniforms",
                        EquipmentAmount = 700.00,
                        NumberOfPlayers = 50,
                        NumberOfTeams = 32
                    }
                        );

                modelBuilder.Entity<Player>().HasData(
                    new Player
                    {
                        Id = 1,
                        Name = "Tony Hawk",
                        Position = "Snowboard",
                        Number = 7,
                        Salary = 5000000
                    },

                    new Player
                    {
                        Id = 2,
                        Name = "Steve Yzerman",
                        Position = "Forward",
                        Number = 19,
                        Salary = 1200000
                    },

                    new Player
                    {
                        Id = 3,
                        Name = "Tom Brady",
                        Position = "QB",
                        Salary = 50000000
                    }
                    );

                modelBuilder.Entity<SportsActivityPlayer>().HasData(

                    new SportsActivityPlayer { SportsActivityID = 1, PlayerID = 1 },
                    new SportsActivityPlayer { SportsActivityID = 2, PlayerID = 1 },
                    new SportsActivityPlayer { SportsActivityID = 3, PlayerID = 1 },
                    new SportsActivityPlayer { SportsActivityID = 2, PlayerID = 2 },
                    new SportsActivityPlayer { SportsActivityID = 3, PlayerID = 3 }
                    );


            }

        }
    }
}
