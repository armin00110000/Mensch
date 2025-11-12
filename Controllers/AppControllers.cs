using System;
using Mensch.Models;
using Mensch.Views;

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

            var view = new ConsoleViews();
            view.ShowWelcomeMessage();
            view.ShowMenschenInfo(student, anotherStudent, dozent, stadtbewohner, laendlicherBewohner, thirdStudent, anotherStadtbewohner, thirdStadtbewohner);
        }
            
        }
    }

