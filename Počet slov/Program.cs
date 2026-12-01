string TxtSubor = @"C:\Users\xenox\source\Dual\ConsoleApp4\ConsoleApp4\TxTSubor.txt";
string Txtobsah = File.ReadAllText(TxtSubor);
char[] oddelovanie = { ' ','\r', '\n' };
int pocetSlov = Txtobsah.Split(oddelovanie, StringSplitOptions.RemoveEmptyEntries).Length;
Console.WriteLine("Počet slov v txt subore: " + pocetSlov);

