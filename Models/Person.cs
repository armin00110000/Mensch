namespace MenschGUIBlazor.Models
{
    public class Person
    {
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public string Wohnort { get; set; }
        public string Geburtsort { get; set; }
        public string Beruf { get; set; }

        public Person() { }

        public Person(string vorname, string nachname, string wohnort, string geburtsort, string beruf)
        {
            Vorname = vorname;
            Nachname = nachname;
            Wohnort = wohnort;
            Geburtsort = geburtsort;
            Beruf = beruf;
        }
    }
}