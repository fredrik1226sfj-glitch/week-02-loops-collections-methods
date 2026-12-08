string transmission = "AX?19??Q";
int markerCount = 0;

// TODO: Bruk for og transmission[i].

for (int i = 0; i < transmission.Length - 1; i++)
{
    if (transmission.Substring(i, 1) == "?")
    {
        Console.WriteLine($"Marker found at index {i}");
        markerCount++;
    }
}

Console.WriteLine($"Marker count: {markerCount}");
