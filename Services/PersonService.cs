using MenschGUIBlazor.Models;

namespace MenschGUIBlazor.Services
{
    public class PersonService
    {
        public List<Person> GetSamplePersons()
        {
            return new List<Person>
            {
                new Student
                {
                    Vorname = "Max",
                    Nachname = "Mustermann",
                    Wohnort = "Berlin",
                    Geburtsort = "Hamburg",
                    Beruf = "Student",
                    Hochschule = "TU Berlin",
                    Studiengang = "Informatik"
                },
                new Dozent
                {
                    Vorname = "Anna",
                    Nachname = "Schmidt",
                    Wohnort = "München",
                    Geburtsort = "Köln",
                    Beruf = "Professor",
                    Institut = "Institut für Informatik",
                    Fachbereich = "Software Engineering"
                },
                new Stadtbewohner
                {
                    Vorname = "Tom",
                    Nachname = "Weber",
                    Wohnort = "Frankfurt",
                    Geburtsort = "Frankfurt",
                    Beruf = "Bürokaufmann",
                    Stadtteil = "Sachsenhausen",
                    BenutztOeffentlicheVerkehrsmittel = true
                },
                new LaendlicherBewohner
                {
                    Vorname = "Lisa",
                    Nachname = "Meyer",
                    Wohnort = "Dorfhausen",
                    Geburtsort = "Dorfhausen",
                    Beruf = "Landwirtin",
                    Dorfname = "Dorfhausen",
                    HatLandwirtschaftlichenBetrieb = true
                },
                new Student
                {
                    Vorname = "Sarah",
                    Nachname = "Müller",
                    Wohnort = "Hannover",
                    Geburtsort = "Braunschweig",
                    Beruf = "Studentin",
                    Hochschule = "Leibniz Universität",
                    Studiengang = "BWL"
                }
            };
        }
    }
}
