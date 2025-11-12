using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mensch.Models
{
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

    public class  Stadtbewohner : Person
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
}

