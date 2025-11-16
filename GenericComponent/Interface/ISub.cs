using Microsoft.AspNetCore.Components;

namespace TestNewBlazor.Interface
{
    public interface ISub: IComponent
    {
        public string? Value { get; set; }

        public EventCallback<string?> ValueChanged { get; set; }
    }
}
