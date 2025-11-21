namespace MenschGUIBlazor.Models
{
    public class Stadtbewohner : Person
    {
        public string Stadtteil { get; set; }
        public bool BenutztOeffentlicheVerkehrsmittel { get; set; }

        // Parameterloser Konstruktor
        public Stadtbewohner() { }

        public Stadtbewohner(string vorname, string nachname, string wohnort, string geburtsort, string beruf, string stadtteil, bool benutztOeffentlicheVerkehrsmittel)
            : base(vorname, nachname, wohnort, geburtsort, beruf)
        {
            Stadtteil = stadtteil;
            BenutztOeffentlicheVerkehrsmittel = benutztOeffentlicheVerkehrsmittel;
        }
    }
}