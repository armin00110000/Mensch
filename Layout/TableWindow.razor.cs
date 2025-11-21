using Microsoft.AspNetCore.Components;
using MenschGUIBlazor.Models;

namespace MenschGUIBlazor.Layout
{
    public partial class TableWindow : ComponentBase
    {
        [Parameter]
        public List<Person> Persons { get; set; } = new();

        [Parameter]
        public Action OnClose { get; set; }

        private void Close()
        {
            OnClose?.Invoke();
        }

        private string GetSpecificInfo(Person person)
        {
            return person switch
            {
                Student student => $"Hochschule: {student.Hochschule}, Studiengang: {student.Studiengang}",
                Dozent dozent => $"Institut: {dozent.Institut}, Fachbereich: {dozent.Fachbereich}",
                Stadtbewohner stadtbewohner => $"Stadtteil: {stadtbewohner.Stadtteil}, ÖPNV: {(stadtbewohner.BenutztOeffentlicheVerkehrsmittel ? "Ja" : "Nein")}",
                LaendlicherBewohner laendlicherBewohner => $"Dorf: {laendlicherBewohner.Dorfname}, Landwirtschaft: {(laendlicherBewohner.HatLandwirtschaftlichenBetrieb ? "Ja" : "Nein")}",
                _ => "-"
            };
        }
    }
}