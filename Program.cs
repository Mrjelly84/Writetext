Console.Title="WriteText";

string path = "C:\\Users\\willi\\source\\repos\\poem.txt";
string poem = "\r\n\tl never saw a man who looked";
poem += " with such a wistful eye\n";
poem += "\tUpon that little tent of blue\n";
poem += "\tWhich prisoners call the sky,\n";
poem += "\tAnd at every drifting cloud that went\n";
poem += "\tWith sails of silver by.\n";
poem += "\tI saw him once before, as he\n";
poem += "\tPassed by the watchful stars, and then\n";
poem += "\tI knew that he was truly one\n";

if (File.Exists(path))
{ 

    Console.WriteLine("File already exists. Overwriting...");
}
else
{
    Console.WriteLine("File does not exist. Creating new file...");

}
try
{ 

File.WriteAllText(path, poem);
    Console.WriteLine("File Written " + path);

}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}
Console.ReadKey();