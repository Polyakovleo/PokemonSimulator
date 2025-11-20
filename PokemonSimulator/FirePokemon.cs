

namespace PokemonSimulator
{
 //5. Skapa  Pokémon-subklasser
    internal abstract class FirePokemon : Pokemon
    {
        protected FirePokemon(string name, int level, IEnumerable<Attack> attacks)
            : base(name, level, ElementType.Fire, attacks) { }

        // Example hook for polymorphism 
        public override void Attack(int attackIndex = 0)
        {
            base.Attack(attackIndex);
        }
    }
}
