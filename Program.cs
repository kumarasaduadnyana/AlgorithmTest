// Quiver Distributor
// Distributes fire, water, wind and earth arrows into quivers (max 10 arrows each),
// keeping the mix as even as possible while guaranteeing at least one arrow of
// each element per quiver.

int fire, water, wind, earth;

if (args.Length == 4 &&
    int.TryParse(args[0], out fire) &&
    int.TryParse(args[1], out water) &&
    int.TryParse(args[2], out wind) &&
    int.TryParse(args[3], out earth))
{
    // Do nothing
}
else
{
    fire = ReadCount("fire");
    water = ReadCount("water");
    wind = ReadCount("wind");
    earth = ReadCount("earth");
}

if (fire <= 0 || water <= 0 || wind <= 0 || earth <= 0)
{
    Console.WriteLine("Error: every element must have at least 1 arrow so each quiver can hold one of each.");
    return;
}

const int QuiverCapacity = 10;

int total = fire + water + wind + earth;
int minElement = Math.Min(Math.Min(fire, water), Math.Min(wind, earth));

int quiverCount = Math.Max(1, (int)Math.Ceiling(total / (double)QuiverCapacity));
if (quiverCount > minElement)
{
    quiverCount = minElement;
}

int[] fireShares = Distribute(fire, quiverCount);
int[] waterShares = Distribute(water, quiverCount);
int[] windShares = Distribute(wind, quiverCount);
int[] earthShares = Distribute(earth, quiverCount);

for (int i = 0; i < quiverCount; i++)
{
    Console.WriteLine($"Quiver {i + 1}: {fireShares[i]} fire, {waterShares[i]} water, {windShares[i]} wind, {earthShares[i]} earth");
}

static int ReadCount(string elementName)
{
    Console.Write($"Enter the number of {elementName} arrows: ");
    return int.Parse(Console.ReadLine()!);
}

static int[] Distribute(int total, int count)
{
    int[] shares = new int[count];
    int baseShare = total / count;
    int remainder = total % count;

    for (int i = 0; i < count; i++)
    {
        shares[i] = baseShare + (i < remainder ? 1 : 0);
    }

    return shares;
}
