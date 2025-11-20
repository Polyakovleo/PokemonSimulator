

namespace PokemonSimulator
{
    //5. Skapa  Pokémon-subklasser
    internal abstract class WaterPokemon : Pokemon
    {
        protected WaterPokemon(string name, int level, IEnumerable<Attack> attacks)
            : base(name, level, ElementType.Water, attacks) { }
    }
}
