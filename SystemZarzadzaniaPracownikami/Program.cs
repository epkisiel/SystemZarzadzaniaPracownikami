public interface IPracownik
{
    string Imie { get; }
    string Nazwisko {  get; }
    decimal ObliczPensje();
}
public interface ISposobWyplaty
{
    string NazwaSposobu {  get; }
    void WyplacPieniadze(decimal kwota, string odbiorca);
}

public class PracownikEtatowy : IPracownik
{
    public string Imie { get; }
    public string Nazwisko { get; }
    public decimal PensjaMiesieczna;
    public PracownikEtatowy(string imie, string nazwisko, decimal pensjaMiesieczna)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        PensjaMiesieczna = pensjaMiesieczna;
    }
    public decimal ObliczPensje()
    {
        return PensjaMiesieczna;
    }
}
public class PracownikGodzinowy : IPracownik
{
    public string Imie { get; }
    public string Nazwisko { get; }
    public decimal StawkaGodzinowa;
    public int PrzepracowaneGodziny;
    public PracownikGodzinowy(string imie, string nazwisko, decimal stawkaGodzinowa, int przepracowaneGodziny)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        StawkaGodzinowa = stawkaGodzinowa;
        PrzepracowaneGodziny = przepracowaneGodziny;
    }
    public decimal ObliczPensje()
    {
        return StawkaGodzinowa*PrzepracowaneGodziny;
    }
}
public class PracownikKomisowy : IPracownik
{
    public string Imie { get; }
    public string Nazwisko { get; }
    public decimal PensjaPodstawowa;
    public decimal ProcentOdSprzedarzy;
    public PracownikKomisowy(string imie, string nazwisko, decimal pensjaPodstawtowa, decimal procentOdSprzedarzy)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        PensjaPodstawowa = pensjaPodstawtowa;
        ProcentOdSprzedarzy = procentOdSprzedarzy;
    }
    public decimal ObliczPensje()
    {
        return PensjaPodstawowa+ProcentOdSprzedarzy;
    }
}

public class PrzelewBankowy:ISposobWyplaty
{
    public string NazwaSposobu { get; }
    public PrzelewBankowy()
    {
        NazwaSposobu = "Przelew Bankowy";
    }
    public void WyplacPieniadze(decimal kwota, string odbiorca)
    {
        Console.WriteLine(NazwaSposobu);
        Console.WriteLine("Odbiorca: "+odbiorca);
        Console.WriteLine("Kwota: " + kwota);
    }
}
public class Gotowka : ISposobWyplaty
{
    public string NazwaSposobu { get; }
    public Gotowka()
    {
        NazwaSposobu = "Gotówka";
    }
    public void WyplacPieniadze(decimal kwota, string odbiorca)
    {
        Console.WriteLine(NazwaSposobu);
        Console.WriteLine("Odbiorca: " + odbiorca);
        Console.WriteLine("Kwota: " + kwota);
    }
}
public class Czek : ISposobWyplaty
{
    public string NazwaSposobu { get; }
    public Czek()
    {
        NazwaSposobu = "Czek";
    }
    public void WyplacPieniadze(decimal kwota, string odbiorca)
    {
        Console.WriteLine(NazwaSposobu);
        Console.WriteLine("Odbiorca: " + odbiorca);
        Console.WriteLine("Kwota: " + kwota);
    }
}

public class SystemWyplat
{
    public void WyplacPensje(IPracownik pracownik, ISposobWyplaty sposob)
    {
        sposob.WyplacPieniadze(pracownik.ObliczPensje(), (pracownik.Imie + " " + pracownik.Nazwisko));
    }
    public void WyplacPensjeWszystkim(List<IPracownik> pracownicy, ISposobWyplaty domyslnySposob)
    {
        foreach (var pracownik in pracownicy) {
            domyslnySposob.WyplacPieniadze(pracownik.ObliczPensje(), (pracownik.Imie + " " + pracownik.Nazwisko));
        }
    }
    public void GenerujRaport(List<IPracownik> pracownicy)
    {
        foreach (var pracownik in pracownicy) {
            Console.WriteLine(pracownik.Imie + " " + pracownik.Nazwisko + ", pesja: " + pracownik.ObliczPensje());
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var systemWyplat = new SystemWyplat();
        List<IPracownik> listaPracownikow = new List<IPracownik>
        {
            new PracownikEtatowy("Jan","Nowak",5000),
            new PracownikEtatowy("Maria","Kowalska",4900),
            new PracownikEtatowy("Jan","Kowalski",6000),
            new PracownikGodzinowy("Celina","Nowakowska",10,100),
            new PracownikKomisowy("Mariusz","Kwiatkowski",5000,5)
        };

        systemWyplat.WyplacPensje(listaPracownikow[0], new Gotowka()); Console.WriteLine("");
        systemWyplat.WyplacPensje(listaPracownikow[1], new Czek()); Console.WriteLine("");
        systemWyplat.WyplacPensje(listaPracownikow[2], new PrzelewBankowy()); Console.WriteLine("");
        systemWyplat.WyplacPensje(listaPracownikow[3], new PrzelewBankowy()); Console.WriteLine("");
        systemWyplat.WyplacPensje(listaPracownikow[4], new Gotowka());

        Console.WriteLine("");
        systemWyplat.GenerujRaport(listaPracownikow);
    }

}