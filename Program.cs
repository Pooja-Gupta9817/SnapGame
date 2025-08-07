enum MatchCondition { Value = 1, Suit, Both }

enum Suit
{
    Spades,
    Hearts,
    Diamonds,
    Clubs
}

record SuitInfo(string Name, string Symbol, ConsoleColor Color);

class Card
{
    public string Value { get; }
    public Suit Suit { get; }

    public Card(string value, Suit suit)
    {
        Value = value;
        Suit = suit;
    }

    public override string ToString()
    {
        var info = SuitMap[Suit];
        Console.ForegroundColor = info.Color;
        string result = $"{Value}{info.Symbol}";
        Console.ResetColor();
        return result;
    }

    public static readonly Dictionary<Suit, SuitInfo> SuitMap = new()
    {
        { Suit.Spades,   new SuitInfo("Spades",   "\u2660", ConsoleColor.Gray) },
        { Suit.Hearts,   new SuitInfo("Hearts",   "\u2665", ConsoleColor.Red) },
        { Suit.Diamonds, new SuitInfo("Diamonds", "\u2666", ConsoleColor.Red) },
        { Suit.Clubs,    new SuitInfo("Clubs",    "\u2663", ConsoleColor.Gray) }
    };
}

class Program
{
    static readonly string[] Values = {
        "2", "3", "4", "5", "6", "7", "8", "9",
        "10", "J", "Q", "K", "A"
    };

    static void Main()
    {
        Console.Write("Enter number of packs (N): ");
        int packCount = int.Parse(Console.ReadLine());

        Console.WriteLine("Choose matching condition (1 = Value, 2 = Suit, 3 = Both): ");
        MatchCondition matchCondition = (MatchCondition)int.Parse(Console.ReadLine());

        var deck = GenerateDeck(packCount);
        Shuffle(deck);

        Console.WriteLine("\nPlaying cards...\n");

        var playedPile = new List<Card>();
        Card prevCard = null;
        Random rng = new Random();
        int playerTurn = 0; // 0 = Player 1, 1 = Player 2
        List<Card>[] playerWins = { new List<Card>(), new List<Card>() };

        foreach (var card in deck)
        {
            playerTurn = 1 - playerTurn;
            Console.Write($"Player {playerTurn + 1} played: ");
            Console.WriteLine(card);

            if (prevCard != null && IsSnap(prevCard, card, matchCondition))
            {
                int snapWinner = rng.Next(2); // Random winner
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"--> SNAP! Player {snapWinner + 1} wins this round!\n");
                Console.ResetColor();

                playerWins[snapWinner].AddRange(playedPile);
                playerWins[snapWinner].Add(prevCard);
                playerWins[snapWinner].Add(card);
                playedPile.Clear();
                prevCard = null;
            }
            else
            {
                if (prevCard != null)
                    playedPile.Add(prevCard);
                prevCard = card;
            }
        }

        Console.WriteLine("\nDeck exhausted!\n");

        Console.WriteLine($"Player 1 has {playerWins[0].Count} cards.");
        Console.WriteLine($"Player 2 has {playerWins[1].Count} cards.");

        if (playerWins[0].Count > playerWins[1].Count)
            Console.WriteLine("Winner: Player 1 🎉");
        else if (playerWins[0].Count < playerWins[1].Count)
            Console.WriteLine("Winner: Player 2 🎉");
        else
            Console.WriteLine("It's a draw!");
    }

    static List<Card> GenerateDeck(int packs)
    {
        var deck = new List<Card>();
        for (int i = 0; i < packs; i++)
        {
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (var value in Values)
                {
                    deck.Add(new Card(value, suit));
                }
            }
        }
        return deck;
    }

    static void Shuffle(List<Card> deck)
    {
        Random rng = new Random();
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (deck[i], deck[j]) = (deck[j], deck[i]);
        }
    }

    static bool IsSnap(Card a, Card b, MatchCondition condition)
    {
        return condition switch
        {
            MatchCondition.Value => a.Value == b.Value,
            MatchCondition.Suit => a.Suit == b.Suit,
            MatchCondition.Both => a.Value == b.Value && a.Suit == b.Suit,
            _ => false
        };
    }
}
