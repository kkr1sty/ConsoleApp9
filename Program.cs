using System;
using System.Collections.Generic;
using System.Linq;

public interface ITextPlugin
{
    string Process(string input);
}

public class ToUpperPlugin : ITextPlugin
{
    public string Process(string input)
    {
        return input.ToUpper();
    }
}
public class SpaceRemoverPlugin : ITextPlugin
{
    public string Process(string input)
    {
        return input.Replace(" ", "");
    }
}
public class ReversePlugin : ITextPlugin
{
    public string Process(string input)
    {
        string reversed = new string(input.Reverse().ToArray());
        return reversed;
    }
}

public class TextProcessor
{
    public string ProcessText(string text, List<ITextPlugin> plugins)
    {
        foreach (var p in plugins)
        {
            text = p.Process(text);
        }
        return text;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Введите текст: ");
        string userInput = Console.ReadLine();

        List<ITextPlugin> plugins = new List<ITextPlugin>();
        plugins.Add(new ToUpperPlugin());
        plugins.Add(new SpaceRemoverPlugin());
        plugins.Add(new ReversePlugin());

        TextProcessor tp = new TextProcessor();
        string result = tp.ProcessText(userInput, plugins);

        Console.WriteLine($"Результат: {result}");
    }
}
