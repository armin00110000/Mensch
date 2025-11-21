using MenschGUIBlazor.Models;
using Microsoft.AspNetCore.Components;

namespace MenschGUI.Layout
{
    public partial class TableWindow : ComponentBase
    {
        [Parameter]
        public List<Person> Persons { get; set; } = new();

        [Parameter]
        public bool IsWindowVisible { get; set; }

        [Parameter]
        public EventCallback OnWindowClose { get; set; } // Umbenannt

        private void Close()
        {
            IsWindowVisible = false;
            OnWindowClose.InvokeAsync(); // Angepasst
        }
    }
}