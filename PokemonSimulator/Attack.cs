
namespace PokemonSimulator
{
    //2. Skapa klassen Attack
    internal class Attack
    {
        public string Name { get; }
        public ElementType Type { get; }
        public int BasePower { get; }

        public Attack(string name, ElementType type, int basePower)
        {
            // check constraints
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Attack name can't be empty.");
            if (name.Length is < 2 or > 20) throw new ArgumentException("Attack name must be 2–20 chars.");
            if (basePower < 1) throw new ArgumentOutOfRangeException(nameof(basePower), "BasePower must be >= 1.");

            Name = name;
            Type = type;
            BasePower = basePower;
        }

        public void Use(int level)
        {
            // BasePower + level
            Console.WriteLine($"{Name} hit with a total power of {BasePower + level}");
        }
        //Bekväm konsolutgång(kan användas för loggning i framtiden)
        public override string ToString() => $"{Name} ({Type}, {BasePower})";
    }
}
