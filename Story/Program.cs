// bool isAlive = true;
// isAlive = 16 > 6;
// isAlive = 16 < 6;
// isAlive = 16 != 6;
// isAlive = 16 == 6;

Console.WriteLine("Du sitter i klassrummet med din bok som du måste läsa klart idag. Du funderar på att sova istället och läsa klart senare. Vill du sova? (j/n)");
// Console.WriteLine skriver ut texten så spelaren kan välja om de vill sova eller inte.

string sova = Console.ReadLine().ToLower();
// String sova så kan spelaren få val om de vill sova eller inte.
// Console.ReadLine() läser in vad spelaren väljer för alternativ de skriver parar ihop med ToLower() så svaren blir små bokstav altid.

if (sova == "j")
// if satser ger spelaren val för valet the skriver.
{
    Console.WriteLine("Du väljer dig att luta back mot stolen. Läraren blir förvånad och ber dig att läsa klart boken. Vill du läsa klart boken? (j/n)");
    // Om ja (if), så skrivs följande texten och spelaren får en till val.

    string arbeta = Console.ReadLine().ToLower();
    // String arbeta, så spelaren kan välja om de vill arbeta.
    // Console.ReadLine() läser in vad spelaren väljer för alternativ de skriver parar ihop med ToLower() så svaren blir små bokstav altid.

    if (arbeta == "j")
    {
        Console.WriteLine("Läraren hjälper dig att komma igång och du läser klart boken. Sedan umgås du med dina kompisar.");
        // Om ja (if), så skrivs följande texten och det är slutet.
    }
    else if (arbeta == "n")
    {
        Console.WriteLine("Läraren blir arg och skickar dig till rektorns kontor. Där börjar rektorn föreläsa dig om ditt beteende och stänger av dig från skolan.");
        // Om nej (else if), så skrivs följande texten och det är slutet.
    }

}
else if (sova == "n")
{
    Console.WriteLine("Du läser klart boken och får paus. Vill du sova nu? (j/n)");
    // Om nej (else if), så skrivs följande texten och spelaren får en till val.

    string paus = Console.ReadLine().ToLower();
    // String paus, så spelaren kan välja om de vill ta en paus.
    // Console.ReadLine() läser in vad spelaren väljer för alternativ de skriver parar ihop med ToLower() så svaren blir små bokstav altid.


    if (paus == "j")
    {
        Console.WriteLine("Dina kompisar låter inte dig sova och till sist så är du tvingen att vara vaken.");
        // Om ja (if), så skrivs följande texten och det är slutet.
    }
    else if (paus == "n")
    {
        Console.WriteLine("Du väljer att inte sova och istället umgås med dina kompisar.");
        // Om nej (else if), så skrivs följande texten och det är slutet.
    }
}
Console.WriteLine("");
Console.WriteLine("La fin!");
Console.ReadLine();
// Här så skrev jag in Console.WriteLine("") för att skapa ny rad. Sedan Console.WriteLine("La fin!") igen för visa att spelet är slut och Console.ReadLine() så spelaren tycker vilken knapp de vill och programen stängs av.