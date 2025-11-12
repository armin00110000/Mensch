using System;

public class Person
{
    public string Vorname { get; set; }
    public string Nachname { get; set; }
    public string Wohnort { get; set; }
    public string Geburtsort { get; set; }
    public string Beruf { get; set; }



    public Person(string vorname, string nachname, string wohnort, string geburtsort, string beruf)
    {
        Vorname = vorname;
        Nachname = nachname;
        Wohnort = wohnort;
        Geburtsort = geburtsort;
        Beruf = beruf;
    }
}

//Unterklasse Student von Person
public class Student : Person
{
    public string Hochschule { get; set; }
    public string Studiengang { get; set; }
    public Student(string vorname, string nachname, string wohnort, string geburtsort, string beruf, string hochschule, string studiengang)
        : base(vorname, nachname, wohnort, geburtsort, beruf)

    {
        Hochschule = hochschule;
        Studiengang = studiengang;
    }
}
public class Dozent : Person
{
    public string Institut { get; set; }
    public string Fachbereich { get; set; }
    public Dozent(string vorname, string nachname, string wohnort, string geburtsort, string beruf, string institut, string fachbereich)
        : base(vorname, nachname, wohnort, geburtsort, beruf)
    {
        Institut = institut;
        Fachbereich = fachbereich;
    }
}

public class Stadtbewohner : Person
{
    public string Stadtteil { get; set; }
    public bool BenutztOeffentlicheVerkehrsmittel { get; set; }
    public Stadtbewohner(string vorname, string nachname, string wohnort, string geburtsort, string beruf, string stadtteil, bool benutztOeffentlicheVerkehrsmittel)
        : base(vorname, nachname, wohnort, geburtsort, beruf)
    {
        Stadtteil = stadtteil;
        BenutztOeffentlicheVerkehrsmittel = benutztOeffentlicheVerkehrsmittel;
    }


}
public class LaendlicherBewohner : Person
{
    public string Dorfname { get; set; }
    public bool HatLandwirtschaftlichenBetrieb { get; set; }
    public LaendlicherBewohner(string vorname, string nachname, string wohnort, string geburtsort, string beruf, string dorfname, bool hatLandwirtschaftlichenBetrieb)
        : base(vorname, nachname, wohnort, geburtsort, beruf)
    {
        Dorfname = dorfname;
        HatLandwirtschaftlichenBetrieb = hatLandwirtschaftlichenBetrieb;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student("Max", "Mustermann", "Berlin", "Hamburg", "Student", "TU Berlin", "Informatik");
        Dozent dozent = new Dozent("Dr. Anna", "Schmidt", "München", "Köln", "Dozentin", "LMU München", "Mathematik");
        Stadtbewohner stadtbewohner = new Stadtbewohner("Lisa", "Meier", "Frankfurt", "Dresden", "Angestellte", "Sachsenhausen", true);
        LaendlicherBewohner laendlicherBewohner = new LaendlicherBewohner("Hans", "Bauer", "Dorfstadt", "Landhausen", "Landwirt", "Grünewald", true);
        Student anotherStudent = new Student("Eva", "Schulz", "Hamburg", "Berlin", "Studentin", "Uni Hamburg", "BWL");
        Stadtbewohner anotherStadtbewohner = new Stadtbewohner("Tom", "Fischer", "Stuttgart", "Mannheim", "Verkäufer", "Weststadt", false);
        Stadtbewohner thirdStadtbewohner = new Stadtbewohner("Sophie", "Klein", "Düsseldorf", "Essen", "Designer", "Oberkassel", true);
        Student thirdStudent = new Student("Lena", "Weber", "Köln", "Bonn", "Studentin", "Uni Köln", "Psychologie");
        Console.WriteLine();
        Console.WriteLine($"Student: {student.Vorname} {student.Nachname}, Hochschule: {student.Hochschule}, Studiengang: {student.Studiengang}");
        Console.WriteLine();
        Console.WriteLine($"Dozent: {dozent.Vorname} {dozent.Nachname}, Institut: {dozent.Institut}, Fachbereich: {dozent.Fachbereich}");
        Console.WriteLine();
        Console.WriteLine($"Stadtbewohner: {stadtbewohner.Vorname} {stadtbewohner.Nachname}, Stadtteil: {stadtbewohner.Stadtteil}, Benutzt öffentliche Verkehrsmittel: {stadtbewohner.BenutztOeffentlicheVerkehrsmittel}");
        Console.WriteLine();
        Console.WriteLine($"Ländlicher Bewohner: {laendlicherBewohner.Vorname} {laendlicherBewohner.Nachname}, Dorfname: {laendlicherBewohner.Dorfname}, Hat landwirtschaftlichen Betrieb: {laendlicherBewohner.HatLandwirtschaftlichenBetrieb}");
        Console.WriteLine();
        Console.WriteLine($"Student: {anotherStudent.Vorname} {anotherStudent.Nachname}, Hochschule: {anotherStudent.Hochschule}, Studiengang: {anotherStudent.Studiengang}");
        Console.WriteLine();
        Console.WriteLine($"Stadtbewohner: {anotherStadtbewohner.Vorname} {anotherStadtbewohner.Nachname}, Stadtteil: {anotherStadtbewohner.Stadtteil}, Benutzt öffentliche Verkehrsmittel: {anotherStadtbewohner.BenutztOeffentlicheVerkehrsmittel}");
        Console.WriteLine();
        Console.WriteLine($"Stadtbewohner: {thirdStadtbewohner.Vorname} {thirdStadtbewohner.Nachname}, Stadtteil: {thirdStadtbewohner.Stadtteil}, Benutzt öffentliche Verkehrsmittel: {thirdStadtbewohner.BenutztOeffentlicheVerkehrsmittel}");
        Console.WriteLine();
        Console.WriteLine($"Student: {thirdStudent.Vorname} {thirdStudent.Nachname}, Hochschule: {thirdStudent.Hochschule}, Studiengang: {thirdStudent.Studiengang}");
        Console.WriteLine();
    }
}
