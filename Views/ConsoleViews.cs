using Mensch.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mensch.Controllers;
using Mensch.Models;


namespace Mensch.Views
{
    public class ConsoleViews
    {
    public void ShowWelcomeMessage()
        {

         Console.OutputEncoding = System.Text.Encoding.UTF8;

             /* RLM-Zeichen hinzufügen (\u200F)
             string persianWelcome = "\u200Fخوش آمدید"; // RTL-Mark vor dem Text
             //Console.WriteLine($"Willkommen {persianWelcome}");*/

            Console.WriteLine("Willkommen");

            string persianWelcome = "خوش آمدید";
            string reversed = new string(persianWelcome.Reverse().ToArray());
            Console.WriteLine(reversed);
            Console.WriteLine();


            Console.WriteLine("Diese Anwendung verwaltet verschiedene Arten von Menschen.");
            Console.WriteLine();
        }
        public void ShowMenschenInfo(Student student, Student anotherStudent, Dozent dozent, Stadtbewohner stadtbewohner, LaendlicherBewohner laendlicherBewohner, Student thirdStudent, Stadtbewohner anotherStadtbewohner, Stadtbewohner thirdStadtbewohner)
        {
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
