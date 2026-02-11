using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Threading.Tasks;

namespace Radzen.Blazor
{
    public class DeleteButton : RadzenButton
    {
        protected override void OnParametersSet()
        {
            base.Icon = "delete";
            base.Variant = Radzen.Variant.Text;
            base.OnParametersSet();
        }

        public override Task OnClick(MouseEventArgs args)
        {
            Popup.Current = this;
            Popup.ToggleAsync(this.Element);
            return base.OnClick(args);
        }

        [Parameter]
        public DeletePopup Popup { get; set; }

        [Parameter]
        public EventCallback Confirm { get; set; }

        internal Task _Confirm() => Confirm.InvokeAsync();
    }

    public class DeletePopup : Radzen.Blazor.Rendering.Popup
    {
        protected override void OnParametersSet()
        {
            base.Lazy = true;
            base.Style = "position: absolute";
            base.OnParametersSet();
        }

        internal DeleteButton Current { get; set; }

        public new Task ToggleAsync(ElementReference target, bool disableSmartPosition = false) => base.ToggleAsync(target, disableSmartPosition);

        public new Task CloseAsync()
        {
            Current = null;
            return base.CloseAsync();
        }

        public Task Confirm()
        {
            Current?._Confirm();
            return CloseAsync();
        }
    }
}
