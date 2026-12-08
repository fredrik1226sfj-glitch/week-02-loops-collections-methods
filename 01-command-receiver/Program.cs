while (true)
{
    Console.Write("Command: ");
    string? command = Console.ReadLine();

    // TODO: Avslutt med break når command er EXIT eller null.
    // TODO: Ellers skriv Received: <command>.

    if (command?.ToUpperInvariant() == "EXIT" || 
        command is null)
        break;
    else
    {
        Console.WriteLine($"Received: {command}");
    }
}

Console.WriteLine("Receiver stopped.");
