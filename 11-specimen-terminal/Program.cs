List<string> specimens = new List<string>();
string invalidCommandText = "Invalid command, you can use the following commands: ADD, REMOVE, LIST, COUNT and QUIT";

while (true)
{
    Console.Write("Command (ADD/REMOVE/LIST/COUNT/QUIT): ");
    string? command = Console.ReadLine();

    // TODO: Implementer kommandoene.
    // Tips: specimens må IKKE opprettes på nytt inne i løkken.
    if (string.IsNullOrEmpty(command)) continue;

    if (command.StartsWith("QUIT", StringComparison.CurrentCultureIgnoreCase))
    {
        break;
    }
    else if (command.StartsWith("ADD", StringComparison.CurrentCultureIgnoreCase))
    {
        string[] newSpeciment = command.Split(' ');
        if (newSpeciment.Length == 2)
        {
            if (!specimens.Contains(newSpeciment[1].Trim()))
            {
                specimens.Add(newSpeciment[1].Trim());
                Console.WriteLine($"Added: {newSpeciment[1]}");
            }
            else
            {
                Console.WriteLine($"{newSpeciment[1]} already exists.");
            }
        }
        else
            Console.WriteLine("Please use one word when adding to the list, try again.");
    }
    else if (command.StartsWith("REMOVE", StringComparison.CurrentCultureIgnoreCase))
    {
        string[] newSpeciment = command.Split(' ');
        if  (newSpeciment.Length == 2)
        {
            if (specimens.Contains(newSpeciment[1].Trim()))
            {
                specimens.Remove(newSpeciment[1].Trim());
                Console.WriteLine($"Removed: {newSpeciment[1]}");
            }
            else
            {
                Console.WriteLine($"{newSpeciment[1]} does not exist in the list.");
            }
        }
        else
            Console.WriteLine("Please use one word when removing from the list, try again.");
    }
    else if (command.StartsWith("LIST", StringComparison.CurrentCultureIgnoreCase))
    {
        if (specimens.Count > 0)
            Console.WriteLine("Current list: " + string.Join(", ", specimens));
        else
            Console.WriteLine("Current list is empty.");
    }
    else if (command.StartsWith("COUNT", StringComparison.CurrentCultureIgnoreCase))
    {
        Console.WriteLine($"List count: {specimens.Count}");
    }
    else
    {
        Console.WriteLine(invalidCommandText);
    }
}
