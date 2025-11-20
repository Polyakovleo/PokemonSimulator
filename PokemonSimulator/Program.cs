namespace PokemonSimulator
{

    internal static class Program
    {
        

        //7. Simulera tränaren
        private static void Main()
        {
            try
            {
                // 3. Skapa fördefinierade attacker
                //  Predefined attacks (>=2 per type)
                var ember = new Attack("Ember", ElementType.Fire, basePower: 8);
                var flamethrower = new Attack("Flamethrower", ElementType.Fire, basePower: 12);

                var waterGun = new Attack("Water Gun", ElementType.Water, basePower: 7);
                var bubbleBeam = new Attack("Bubble Beam", ElementType.Water, basePower: 10);

                var vineWhip = new Attack("Vine Whip", ElementType.Grass, basePower: 6);
                var razorLeaf = new Attack("Razor Leaf", ElementType.Grass, basePower: 11);

                // Build Pokémon and store in a single list of base type
                var pokemons = new List<Pokemon>
                {
                    new Charmander(level: 1, attacks: new [] { ember, flamethrower }),
                    new Squirtle(level: 3, attacks: new [] { waterGun, bubbleBeam }),
                    new Bulbasaur(level: 2, attacks: new [] { vineWhip, razorLeaf })
                };

                foreach (var p in pokemons)
                {
                    Console.WriteLine("-----------------------------");
                    Console.WriteLine(p);
                    p.RaiseLevel(1);
                    p.ObserveAttacks();
                    p.Attack(0);

                    if (p is IEvolvable evolvable)
                    {
                        evolvable.Evolve();
                    }
                }

                // 1 . När du skapar en Pokémon och försöker komma åt dess fält direkt – fungerar det? Varför eller varför inte?
                /*
                 Nej, det fungerar inte.
                 Eftersom Pokémon-fält är privata och inte kan nås direkt – kan de bara nås via egenskaper och metoder.
                Detta är inkapsling.
                 */


                /*
                 * 2. Om du senare vill lägga till en ny egenskap som gäller för alla Grass-typ Pokémon,
                 * var bör du lägga den för att undvika repetition?
                 * 
                 * En ny förmåga för alla Pokémon av Grass-typ bör läggas till i GrassPokémon-klassen,
                 * eftersom alla Pokémon av Grass-typ ärver från den.
                 * Detta kommer att eliminera dubbelarbete.
                 */

                /*
                 * Om den nya egenskapen istället ska gälla för alla Pokémon, var är rätt plats att definiera den?
                 * 
                 * Om en ny egenskap ska gälla för alla Pokémon, bör den läggas till i den abstrakta Pokémon klassen,
                 * eftersom alla Pokémon ärver från den.
                 */

                /*
                 * Vad händer om du försöker lägga till en Charmander i en lista som bara tillåter WaterPokemon?
                 * 
                 * Om du försöker lägga till Charmander i en lista som bara accepterar WaterPokémon
                 * kommer det att resultera i ett kompileringsfel.
                 * 
                 * Orsak: Charmander är inte en WaterPokémon, och typerna matchar inte.
                 */

                /*
                 * Du vill lagra olika typer av Pokémon – Charmander, Squirtle och Bulbasaur – i samma lista. 
                 * Vilken typ ska listan ha för att det ska fungera?
                 * 
                 * Listan måste vara av typen List<Pokémon>, eftersom alla Pokémon ärver från basklassen Pokémon.
                 * Då kan du lägga Charmander, Squirtle och Bulbasaur i den.
                 */
                /*
                 * När du loopar genom listan och anropar Attack(),
                 * vad är det som gör att rätt attackbeteende körs för varje Pokémon?
                 * 
                 * Det korrekta beteendet uppnås genom polymorfism - Attack()-metoden deklareras virtuell
                 * (eller åsidosätts i ättlingar), så när den anropas i en loop exekveras den version
                 * som motsvarar det specifika Pokémon-objektet.
                 */
                /*
                 * Om du skapar en metod som bara finns på Bulbasaur, varför kan du inte anropa den direkt 
                 * när den ligger i en List<Pokemon>? Hur skulle du ändå kunna komma åt den?
                 * 
                 * Du kan inte anropa en metod som är unik för Bulbasaur eftersom listan är av typen List<Pokémon>,
                 * och bas-Pokémon-klassen inte har en sådan metod.
                 * För att anropa den måste du omvandla objektet till rätt typ.
                 * Detta fungerar bara för list-element som faktiskt är Bulbasaurs.
                 * För andra typer (Charmander, Squirtle) kommer villkoret att vara falskt,
                 * och metoden kommer inte att anropas.
                 */

            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
