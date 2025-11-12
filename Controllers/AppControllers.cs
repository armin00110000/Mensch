using System;
using Mensch.Models;

namespace Mensch.Controllers
{
    public class MainControllers
    {
        public void Start()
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
}
