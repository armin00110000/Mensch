namespace Mensch.Models
{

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