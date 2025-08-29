using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Threading.Tasks;

namespace Radzen.Blazor
{
    public class RadzenSwitchButton : RadzenButton
    {
        [Parameter]
        public Radzen.Variant TrueValue { get; set; } = Radzen.Variant.Filled;
        [Parameter]
        public Radzen.Variant FalseValue { get; set; } = Radzen.Variant.Outlined;
        [Parameter]
        public bool Value { get; set; }
        [Parameter]
        public EventCallback<bool> ValueChanged { get; set; }

        //private Task OnClick(MouseEventArgs e) => ActiveChanged.InvokeAsync(Active ^ 1);
        public override Task OnClick(MouseEventArgs args)
        {
            Value ^= true;
            ValueChanged.InvokeAsync(Value);
            return base.OnClick(args);
        }

        protected override void OnParametersSet()
        {
            base.Variant = Value ? TrueValue : FalseValue;
            base.OnParametersSet();
        }
    }

    public class RadzenCheckButton : RadzenButton
    {
        [Parameter]
        public int Value { get; set; }

        protected override void OnParametersSet()
        {
            base.Icon = Value == 1 ? "check_box" : "check_box_outline_blank";
            base.Variant = Radzen.Variant.Text;
            base.ButtonStyle = Radzen.ButtonStyle.Base;
            base.OnParametersSet();
        }
    }
}
