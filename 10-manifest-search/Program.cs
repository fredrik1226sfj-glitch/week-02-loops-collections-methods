List<string> manifest = new List<string> { "LENS", "BATTERY", "FILTER", "CABLE" };

Console.WriteLine(ContainsItem(manifest, "FILTER"));
Console.WriteLine(ContainsItem(manifest, "WRENCH"));

static bool ContainsItem(List<string> items, string search)
{
    // TODO: Søk med løkke.

    bool found = false;
    
    foreach (var item in items)
    {
        if (item != search) continue;
        found = true;
        break;
    }
    
    return found;
}
