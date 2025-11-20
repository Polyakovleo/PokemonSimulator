

namespace PokemonSimulator
{ 
    //5. Skapa  Pokémon-subklasser
    internal abstract class GrassPokemon : Pokemon
    {
        // Example: a property that would apply to all Grass later
        public bool LovesSunlight { get; protected set; } = true;

        protected GrassPokemon(string name, int level, IEnumerable<Attack> attacks)
            : base(name, level, ElementType.Grass, attacks) { }
    }
}
