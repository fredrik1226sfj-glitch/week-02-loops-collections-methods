string[] planetCodes = { "ORION-4", "KAPPA-9", "LYRA-2", "NOVA-7", "VEGA-3" };
bool found = false;

// TODO: Skriv Length, første og siste element.
// TODO: Finn KAPPA-9 med en løkke.

Console.WriteLine($"Searching through {planetCodes.Length} planet codes");

for (int i = 0; i < planetCodes.Length; i++)
{
    if (i == 0)
        Console.WriteLine($"{planetCodes[i]}");
    else if (i == planetCodes.Length - 1)
        Console.WriteLine($"{planetCodes[i]}");

    if (planetCodes[i] == "KAPPA-9")
        found = true;
}

Console.WriteLine($"Found KAPPA-9: {found}");
