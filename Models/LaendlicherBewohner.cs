
namespace MenschGUIBlazor.Models
{
    public class LaendlicherBewohner : Person
    {
        public string Stadtteil { get; set; }
        public bool BenutztOeffentlicheVerkehrsmittel { get; set; }

        // Parameterloser Konstruktor
        public LaendlicherBewohner() { }

        public LaendlicherBewohner(string vorname, string nachname, string wohnort, string geburtsort, string beruf, string stadtteil, bool benutztOeffentlicheVerkehrsmittel)
            : base(vorname, nachname, wohnort, geburtsort, beruf)
        {
            Stadtteil = stadtteil;
            BenutztOeffentlicheVerkehrsmittel = benutztOeffentlicheVerkehrsmittel;
        }
    }
}