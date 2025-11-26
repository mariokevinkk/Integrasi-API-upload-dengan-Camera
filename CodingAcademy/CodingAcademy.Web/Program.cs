using CodingAcademy.Shared.Services;
using CodingAcademy.Web.Components;
//using CodingAcademy.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7037/") // ? arahkan ke backend API
});



// Add device-specific services used by the CodingAcademy.Shared project
//builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddScoped<IFormFactor, FormFactor>();

//builder.Services.AddScoped<ICourseService, CourseService>();
//builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<ICourseService, CodingAcademy.Shared.Services.CourseService>();
builder.Services.AddScoped<ITrainerService, CodingAcademy.Shared.Services.TrainerService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(
        typeof(CodingAcademy.Shared._Imports).Assembly,
        typeof(CodingAcademy.Web.Client._Imports).Assembly);

app.Run();
