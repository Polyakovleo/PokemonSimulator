

namespace PokemonSimulator
{
    internal sealed class Bulbasaur : GrassPokemon
    {
        public Bulbasaur(int level, IEnumerable<Attack> attacks)
            : base("Bulbasaur", level, attacks) { }

        // Bulbasaur-only trick method to discuss in reflections
        public void Photosynthesize()
        {
            Console.WriteLine($"{Name} photosynthesizes and recovers energy!");
        }
    }
}
