class SentenceGeneratorLogic
{
    static void Main(string[] args)
    {
        string[] names = { "Maria", "Hawk", "Jessie", "Nick", "Rebecca", "Anna", "Henry", "Robby", "Jack", "Jake", "Milena", "Elena", "Viktor", "Sora", "Mateo", "Nadia", "Toby", "Freya", "Darius", "Kira", "Bram" };
        string[] locations = { "Sofia", "London", "New York", "Hamburg", "Seoul", "Tokyo", "Moscow", "Saturn", "the Moon", "Plovdiv", "Reykjavik", "Cairo", "Lisbon", "Mars", "Atlantis", "the Bermuda Triangle", "a submarine" };
        string[] adverbs = { "studiously", "rapidly", "slowly", "passionately", "happily", "sadly", "quickly", "carefully", "curiously", "angrily", "suspiciously", "dramatically", "politely", "accidentally", "gracefully", "recklessly", "secretly", "enthusiastically" };
        string[] verbs = { "eats", "sees", "talks with", "chases", "plays with", "hears", "scolds", "scorns", "bakes", "interrogates", "admires", "launches", "borrows", "tickles", "ignores", "juggles", "summons" };
        string[] nouns = { "stones", "apples", "cats", "smartphones", "statues", "friends", "dogs", "others", "icebergs", "projectors", "robots", "toasters", "penguins", "banitsa", "rubber ducks", "cacti", "telescopes", "clouds", "umbrellas", "waffles", "shopping carts" };
        string[] details = { "near a river", "at home", "at a cafeteria", "in the park", "on the top of a building", "on Mount Everest", "on the top of the Burj Khalifa", "outside", "during a thunderstorm", "under a bridge", "inside an elevator", "at 3 AM", "on Vitosha", "in zero gravity", "behind the sofa", "on a pirate ship" };
        Console.WriteLine("Welcome to the random sentence generator!\nHere is a random sentence for you:");
        while (true)
        {
            Console.WriteLine($"{GetRandomWord(names)} from {GetRandomWord(locations)} {GetRandomWord(adverbs)}" +
                              $" {GetRandomWord(verbs)} {GetRandomWord(nouns)} {GetRandomWord(details)}.");
            Console.WriteLine("Click [Enter] to generate a new sentence.");
            Console.ReadLine();
        }
    }
    static string GetRandomWord(string[] words)
    {
        return words[Random.Shared.Next(words.Length)];
    }
}