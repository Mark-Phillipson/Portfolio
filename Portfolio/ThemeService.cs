using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace Portfolio
{
    public class ThemeService
    {
        private readonly IJSRuntime _js;
        private const string ThemeKey = "theme";
        public ThemeService(IJSRuntime js) => _js = js;

        public async Task<string> GetThemeAsync()
        {
            var theme = await _js.InvokeAsync<string>("localStorage.getItem", ThemeKey);
            if (string.IsNullOrEmpty(theme))
            {
                // Default to dark
                theme = "dark";
                await SetThemeAsync(theme);
            }
            return theme;
        }

        public async Task SetThemeAsync(string theme)
        {
            await _js.InvokeVoidAsync("localStorage.setItem", ThemeKey, theme);
            await _js.InvokeVoidAsync("document.body.setAttribute", "data-theme", theme);
        }
    }
}
