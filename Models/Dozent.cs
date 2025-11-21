namespace MenschGUIBlazor.Models
{
    public class Dozent : Person
    {
        public string Institut { get; set; }
        public string Fachbereich { get; set; }

        public Dozent() { }

        public Dozent(string vorname, string nachname, string wohnort, string geburtsort, string beruf, string institut, string fachbereich)
            : base(vorname, nachname, wohnort, geburtsort, beruf)
        {
            Institut = institut;
            Fachbereich = fachbereich;
        }
    }
}