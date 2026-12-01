//string slova = @"C:\Users\Bali3\Desktop\sus67\txtInput.txt";
string slova = @"..\\..\\..\\TextovySubor\txtInput.txt";
string text = File.ReadAllText(slova);
var poleSlov = text.Split(' ');
Console.WriteLine(text);
Console.WriteLine("");
Console.WriteLine("V tomto texte je " + poleSlov.Count() + " slov.");

