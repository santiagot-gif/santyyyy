using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Perfil.front;
using Perfil.front.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://Santyy.somee.com/")
});

// 📦 Inyectamos los servicios personalizados
builder.Services.AddScoped<CarlosSantiagoService>();
builder.Services.AddScoped<ComentarioService>();

await builder.Build().RunAsync();
