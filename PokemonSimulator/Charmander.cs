using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonSimulator
{
    internal sealed class Charmander : FirePokemon, IEvolvable
    {
        public Charmander(int level, IEnumerable<Attack> attacks)
            : base("Charmander", level, attacks) { }

        public void Evolve()
        {
            Console.WriteLine($"{Name} is evolving...");
            Name = "Charmeleon"; // Changes name
            RaiseLevel(10);       // +10 levels, prints new level
            Console.WriteLine($"Now it is {Name} and its level is {Level}.");
        }
    }
}
