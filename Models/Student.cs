namespace MenschGUIBlazor.Models
{
    public class Student : Person
    {
        public string Hochschule { get; set; }
        public string Studiengang { get; set; }

        // Parameterloser Konstruktor
        public Student() { }

        // Konstruktor mit Parametern (falls benötigt)
        public Student(string vorname, string nachname, string wohnort, string geburtsort, string beruf, string hochschule, string studiengang)
            : base(vorname, nachname, wohnort, geburtsort, beruf)
        {
            Hochschule = hochschule;
            Studiengang = studiengang;
        }
    }
}