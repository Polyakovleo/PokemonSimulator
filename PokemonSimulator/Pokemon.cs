

namespace PokemonSimulator
{
    // 4. Skapa en abstrakt klass Pokemon
    internal abstract class Pokemon
    {
            private string _name;
            private int _level;
            private readonly List<Attack> _attacks;

            public string Name
            {
                get => _name;
                //För att förhindra att någon utifrån ändrar Pokémon-nivåer direkt gör vi set-delen protected
                protected set
                {
                    if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Name is required.");
                    if (value.Length is < 2 or > 15) throw new ArgumentException("Name must be 2–15 characters.");
                    _name = value;
                }
            }

            public int Level
            {
                get => _level;
                //För att förhindra att någon utifrån ändrar Pokémon-nivåer direkt gör vi set-delen protected
                protected set
                {
                    if (value < 1) throw new ArgumentOutOfRangeException(nameof(Level), "Level must be >= 1.");
                    _level = value;
                }
            }

            public ElementType Type { get; }

            public IReadOnlyList<Attack> Attacks => _attacks; // expose read-only

            protected Pokemon(string name, int level, ElementType type, IEnumerable<Attack> attacks)
            {
                Name = name;
                Level = level;
                Type = type;
                _attacks = attacks?.ToList() ?? throw new ArgumentNullException(nameof(attacks));
                if (_attacks.Count == 0) throw new ArgumentException("A Pokémon must know at least one attack.");
            }

            // Polymorphic surface
            public virtual void RaiseLevel(int amount = 1)
            {
                if (amount < 1) throw new ArgumentOutOfRangeException(nameof(amount), "amount must be >= 1");
                Level += amount;
                Console.WriteLine($"{Name} reached level {Level}.");
            }
        // ObserveAttacks-metod för att visa alla attacker en Pokémon har
        public virtual void ObserveAttacks()
            {
                Console.WriteLine($"{Name}'s attacks:");
                for (int i = 0; i < _attacks.Count; i++)
                {
                    Console.WriteLine($"  [{i}] {_attacks[i]}");
                }
            }

        // Attack-metod för att utföra en attack baserat på index
        public virtual void Attack(int attackIndex = 0)
            {
                if (attackIndex < 0 || attackIndex >= _attacks.Count) throw new ArgumentOutOfRangeException(nameof(attackIndex));
                var atk = _attacks[attackIndex];
                Console.WriteLine($"{Name} used {atk.Name}!");
                atk.Use(Level);
            }
            //Bekväm konsolutgång(kan användas för loggning i framtiden)
            public override string ToString() => $"{Name} (Lv.{Level}, {Type})";
        }
    
}
