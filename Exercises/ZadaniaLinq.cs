using System.Reflection.Metadata;
using LinqConsoleLab.PL.Data;
using LinqConsoleLab.PL.Models;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    /// <summary>
    /// Zadanie:
    /// Wyszukaj wszystkich studentów mieszkających w Warsaw.
    /// Zwróć numer indeksu, pełne imię i nazwisko oraz miasto.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko, Miasto
    /// FROM Studenci
    /// WHERE Miasto = 'Warsaw';
    /// </summary>
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        var query  = from s in DaneUczelni.Studenci where s.Miasto.Equals("Warsaw") select s.Imie+" "+s.Nazwisko+ " " + s.Miasto;
        return query;
        //throw Niezaimplementowano(nameof(Zadanie01_StudenciZWarszawy));
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj listę adresów e-mail wszystkich studentów.
    /// Użyj projekcji, tak aby w wyniku nie zwracać całych obiektów.
    ///
    /// SQL:
    /// SELECT Email
    /// FROM Studenci;
    /// </summary>
    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {   var query = from s in DaneUczelni.Studenci select s.Email;
        return query;
        //throw Niezaimplementowano(nameof(Zadanie02_AdresyEmailStudentow));
    }

    /// <summary>
    /// Zadanie:
    /// Posortuj studentów alfabetycznie po nazwisku, a następnie po imieniu.
    /// Zwróć numer indeksu i pełne imię i nazwisko.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko
    /// FROM Studenci
    /// ORDER BY Nazwisko, Imie;
    /// </summary>
    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        var query = from s in DaneUczelni.Studenci orderby s.Nazwisko, s.Imie select s.NumerIndeksu + " " + s.Imie + " " + s.Nazwisko;
        return query;
        throw Niezaimplementowano(nameof(Zadanie03_StudenciPosortowani));
    }

    /// <summary>
    /// Zadanie:
    /// Znajdź pierwszy przedmiot z kategorii Analytics.
    /// Jeżeli taki przedmiot nie istnieje, zwróć komunikat tekstowy.
    ///
    /// SQL:
    /// SELECT TOP 1 Nazwa, DataStartu
    /// FROM Przedmioty
    /// WHERE Kategoria = 'Analytics';
    /// </summary>
    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var query = DaneUczelni.Przedmioty.Where(przed => przed.Kategoria.Equals("Analytics")).Select(przed => przed.Nazwa + " " + przed.DataStartu).Take(1);
        if (query.Count() == 0)
        {
            Console.WriteLine("Brak.");
            return Enumerable.Empty<string>();
        }

        return query;
        //throw Niezaimplementowano(nameof(Zadanie04_PierwszyPrzedmiotAnalityczny));
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy w danych istnieje przynajmniej jeden nieaktywny zapis.
    /// Zwróć jedno zdanie z odpowiedzią True/False albo Tak/Nie.
    ///
    /// SQL:
    /// SELECT CASE WHEN EXISTS (
    ///     SELECT 1
    ///     FROM Zapisy
    ///     WHERE CzyAktywny = 0
    /// ) THEN 1 ELSE 0 END;
    /// </summary>
    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        var query = DaneUczelni.Zapisy.Any(zapis => zapis.CzyAktywny) ? "1" : "0";
        return [query];
        
        throw Niezaimplementowano(nameof(Zadanie05_CzyIstniejeNieaktywneZapisanie));
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy każdy prowadzący ma uzupełnioną nazwę katedry.
    /// Warto użyć metody, która weryfikuje warunek dla całej kolekcji.
    ///
    /// SQL:
    /// SELECT CASE WHEN COUNT(*) = COUNT(Katedra)
    /// THEN 1 ELSE 0 END
    /// FROM Prowadzacy;
    /// </summary>
    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        var query = DaneUczelni.Prowadzacy.All(prowadzacy => prowadzacy.Katedra.Equals(null))? "0" : "1";
        return [query];
        throw Niezaimplementowano(nameof(Zadanie06_CzyWszyscyProwadzacyMajaKatedre));
    }

    /// <summary>
    /// Zadanie:
    /// Policz, ile aktywnych zapisów znajduje się w systemie.
    ///
    /// SQL:
    /// SELECT COUNT(*)
    /// FROM Zapisy
    /// WHERE CzyAktywny = 1;
    /// </summary>
    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        var query = DaneUczelni.Zapisy.Where(zapis => zapis.CzyAktywny.Equals(true)).Count().ToString();
        return [query];
        throw Niezaimplementowano(nameof(Zadanie07_LiczbaAktywnychZapisow));
    }

    /// <summary>
    /// Zadanie:
    /// Pobierz listę unikalnych miast studentów i posortuj ją rosnąco.
    ///
    /// SQL:
    /// SELECT DISTINCT Miasto
    /// FROM Studenci
    /// ORDER BY Miasto;
    /// </summary>
    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        var query = DaneUczelni.Studenci.GroupBy(s=>s.Miasto).OrderBy(student => student.Key).Select(student => student.Key);
        return query;
        //throw Niezaimplementowano(nameof(Zadanie08_UnikalneMiastaStudentow));
    }

    /// <summary>
    /// Zadanie:
    /// Zwróć trzy najnowsze zapisy na przedmioty.
    /// W wyniku pokaż datę zapisu, identyfikator studenta i identyfikator przedmiotu.
    ///
    /// SQL:
    /// SELECT TOP 3 DataZapisu, StudentId, PrzedmiotId
    /// FROM Zapisy
    /// ORDER BY DataZapisu DESC;
    /// </summary>
    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        var query = DaneUczelni.Zapisy.OrderByDescending(zapis => zapis.DataZapisu).Select(zapis => zapis.DataZapisu + " " + zapis.StudentId + " " + zapis.PrzedmiotId).Take(5);
        return query;
        throw Niezaimplementowano(nameof(Zadanie09_TrzyNajnowszeZapisy));
    }

    /// <summary>
    /// Zadanie:
    /// Zaimplementuj prostą paginację dla listy przedmiotów.
    /// Załóż stronę o rozmiarze 2 i zwróć drugą stronę danych.
    ///
    /// SQL:
    /// SELECT Nazwa, Kategoria
    /// FROM Przedmioty
    /// ORDER BY Nazwa
    /// OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
    /// </summary>
    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        var query = DaneUczelni.Przedmioty.OrderBy(przedmiot => przedmiot.Nazwa).Skip(2).Take(2).Select(przed => przed.Nazwa + " " + przed.Kategoria);
        return query;
        throw Niezaimplementowano(nameof(Zadanie10_DrugaStronaPrzedmiotow));
    }

    /// <summary>
    /// Zadanie:
    /// Połącz studentów z zapisami po StudentId.
    /// Zwróć pełne imię i nazwisko studenta oraz datę zapisu.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, z.DataZapisu
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId;
    /// </summary>
    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        var query = DaneUczelni.Studenci.Join(DaneUczelni.Zapisy, student => student.Id, zapis => zapis.StudentId, (student, zapis) => student.Imie + " " + student.Nazwisko + " " + zapis.DataZapisu).Select(result => result);
        return query;
        //throw Niezaimplementowano(nameof(Zadanie11_PolaczStudentowIZapisy));
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj wszystkie pary student-przedmiot na podstawie zapisów.
    /// Użyj podejścia, które pozwoli spłaszczyć dane do jednej sekwencji wyników.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, p.Nazwa
    /// FROM Zapisy z
    /// JOIN Studenci s ON s.Id = z.StudentId
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId;
    /// </summary>
    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        var query = DaneUczelni.Zapisy.Join(DaneUczelni.Studenci, zapis => zapis.StudentId, student => student.Id, (zapis, student) => new { zapis, student })
            .Join(DaneUczelni.Przedmioty, temp => temp.zapis.PrzedmiotId, przedmiot => przedmiot.Id, (temp, przedmiot) => new{student = temp.student.Imie + " " + temp.student.Nazwisko, przedmiot = przedmiot.Nazwa}).Select(result => result.student + " " + result.przedmiot);
            return query;
        throw Niezaimplementowano(nameof(Zadanie12_ParyStudentPrzedmiot));
    }

    /// <summary>
    /// Zadanie:
    /// Pogrupuj zapisy według przedmiotu i zwróć nazwę przedmiotu oraz liczbę zapisów.
    ///
    /// SQL:
    /// SELECT p.Nazwa, COUNT(*)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        var query = DaneUczelni.Zapisy.Join(DaneUczelni.Przedmioty, zapis => zapis.PrzedmiotId, przedmiot => przedmiot.Id, (zapis, przedmiot) => new { zapis, przedmiot })
            .GroupBy(temp => temp.przedmiot.Nazwa)
            .Select(group => group.Key + " " + group.Count());
        return query;
        //throw Niezaimplementowano(nameof(Zadanie13_GrupowanieZapisowWedlugPrzedmiotu));
    }

    /// <summary>
    /// Zadanie:
    /// Oblicz średnią ocenę końcową dla każdego przedmiotu.
    /// Pomiń rekordy, w których ocena końcowa ma wartość null.
    ///
    /// SQL:
    /// SELECT p.Nazwa, AVG(z.OcenaKoncowa)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        var query = DaneUczelni.Zapisy.Where(zapis => zapis.OcenaKoncowa != null).Join(DaneUczelni.Przedmioty, zapis => zapis.PrzedmiotId, przedmiot => przedmiot.Id, (zapis, przedmiot) => new { zapis, przedmiot })
            .GroupBy(temp => temp.przedmiot.Nazwa)
            .Select(group => group.Key + " " + group.Average(temp => temp.zapis.OcenaKoncowa));
        return query;
        throw Niezaimplementowano(nameof(Zadanie14_SredniaOcenaNaPrzedmiot));
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego prowadzącego policz liczbę przypisanych przedmiotów.
    /// W wyniku zwróć pełne imię i nazwisko oraz liczbę przedmiotów.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, COUNT(p.Id)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        //LeftJoin jest dostępny od .NET 10
        var query = DaneUczelni.Prowadzacy.GroupJoin(DaneUczelni.Przedmioty, prowadzacy => prowadzacy.Id, przedmiot => przedmiot.Id, (prowadzacy, przedmiot) => new {prowadzacy, przedmiot})
            .SelectMany(joinedSet => joinedSet.przedmiot.DefaultIfEmpty(), (prowadzacy, przedmiot) => new{prowadzacy.prowadzacy.Imie, prowadzacy.prowadzacy.Nazwisko, przedmiot})
            .GroupBy(aaa => aaa.Imie + " " + aaa.Nazwisko)
            .Select(group => group.Key + " " + group.Count());
        return query;
        //throw Niezaimplementowano(nameof(Zadanie15_ProwadzacyILiczbaPrzedmiotow));
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego studenta znajdź jego najwyższą ocenę końcową.
    /// Pomiń studentów, którzy nie mają jeszcze żadnej oceny.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, MAX(z.OcenaKoncowa)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY s.Imie, s.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        var query = DaneUczelni.Studenci.Join(DaneUczelni.Zapisy.Where(zapis => zapis.OcenaKoncowa != null), student => student.Id, zapis => zapis.StudentId, (student, zapis) => new { student, zapis })
            .GroupBy(aaa => aaa.student.Imie + " " + aaa.student.Nazwisko).Select(re => re.Key + " " + re.Max(aaa => aaa.zapis.OcenaKoncowa));
        return query;
        throw Niezaimplementowano(nameof(Zadanie16_NajwyzszaOcenaKazdegoStudenta));
    }

    /// <summary>
    /// Wyzwanie:
    /// Znajdź studentów, którzy mają więcej niż jeden aktywny zapis.
    /// Zwróć pełne imię i nazwisko oraz liczbę aktywnych przedmiotów.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Imie, s.Nazwisko
    /// HAVING COUNT(*) > 1;
    /// </summary>
    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        var query = DaneUczelni.Studenci.Join(DaneUczelni.Zapisy.Where(zapis => zapis.CzyAktywny.Equals(true)), student => student.Id, zapis => zapis.StudentId, (student, zapis) => new { student, zapis })
            .GroupBy(grr => grr.student.Imie + " " + grr.student.Nazwisko)
            .Where(group => group.Count() > 1).Select(group => group.Key + " " + group.Count());
        return query;
        throw Niezaimplementowano(nameof(Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem));
    }

    /// <summary>
    /// Wyzwanie:
    /// Wypisz przedmioty startujące w kwietniu 2026, dla których żaden zapis nie ma jeszcze oceny końcowej.
    ///
    /// SQL:
    /// SELECT p.Nazwa
    /// FROM Przedmioty p
    /// JOIN Zapisy z ON p.Id = z.PrzedmiotId
    /// WHERE MONTH(p.DataStartu) = 4 AND YEAR(p.DataStartu) = 2026
    /// GROUP BY p.Nazwa
    /// HAVING SUM(CASE WHEN z.OcenaKoncowa IS NOT NULL THEN 1 ELSE 0 END) = 0;
    /// </summary>
    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        var query = DaneUczelni.Przedmioty.Where(przed => przed.DataStartu.Month.Equals(4)&& przed.DataStartu.Year.Equals(2026)).Join(DaneUczelni.Zapisy, przed => przed.Id, zapis => zapis.PrzedmiotId, (przed, zapis) => new { przed, zapis })
        .GroupBy(przed => przed.przed.Nazwa).Where(group => group.Sum(temp => temp.zapis.OcenaKoncowa != null ? 1 : 0) == 0).Select(group => group.Key);
        return query;
        throw Niezaimplementowano(nameof(Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych));
    }

    /// <summary>
    /// Wyzwanie:
    /// Oblicz średnią ocen końcowych dla każdego prowadzącego na podstawie wszystkich jego przedmiotów.
    /// Pomiń brakujące oceny, ale pozostaw samych prowadzących w wyniku.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, AVG(z.OcenaKoncowa)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// LEFT JOIN Zapisy z ON z.PrzedmiotId = p.Id
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        var query = DaneUczelni.Prowadzacy.GroupJoin(DaneUczelni.Przedmioty, prowadzacy => prowadzacy.Id, przedmiot => przedmiot.Id, (prowadzacy, przedmiot) => new {prowadzacy, przedmiot})
            .SelectMany(joinedSet => joinedSet.przedmiot.DefaultIfEmpty(), (prowadzacy, przedmiot) => new{prowadzacy.prowadzacy.Imie, prowadzacy.prowadzacy.Nazwisko, przedmiot})
            .GroupJoin(DaneUczelni.Zapisy, zapis => zapis.przedmiot.Id, przed => przed.PrzedmiotId, (zapis, przed) => new {zapis, przed})
            .SelectMany(joinedSet => joinedSet.przed.DefaultIfEmpty(), (zapis, przedmiot) => new{zapis.zapis.Imie, zapis.zapis.Nazwisko, przedmiot})
            .GroupBy(bbb => bbb.Imie + " " + bbb.Nazwisko).Select(group => group.Key + " " + group.Average(temp => temp.przedmiot != null ? temp.przedmiot.OcenaKoncowa : 0));
        return query;
            
        throw Niezaimplementowano(nameof(Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach));
    }

    /// <summary>
    /// Wyzwanie:
    /// Pokaż miasta studentów oraz liczbę aktywnych zapisów wykonanych przez studentów z danego miasta.
    /// Posortuj wynik malejąco po liczbie aktywnych zapisów.
    ///
    /// SQL:
    /// SELECT s.Miasto, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Miasto
    /// ORDER BY COUNT(*) DESC;
    /// </summary>
    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        var query = DaneUczelni.Studenci.Join(DaneUczelni.Zapisy.Where(zapis => zapis.CzyAktywny.Equals(true)), student => student.Id, zap => zap.StudentId, (student, zap) => new {student, zap})
        .GroupBy(aaa => aaa.student.Miasto).OrderByDescending(aaa => aaa.Count()).Select(group => group.Key + " " + group.Count());
        return query;
        throw Niezaimplementowano(nameof(Wyzwanie04_MiastaILiczbaAktywnychZapisow));
    }

    private static NotImplementedException Niezaimplementowano(string nazwaMetody)
    {
        return new NotImplementedException(
            $"Uzupełnij metodę {nazwaMetody} w pliku Exercises/ZadaniaLinq.cs i uruchom polecenie ponownie.");
    }
}
