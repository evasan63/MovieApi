using BlazorWebAppMovieAPI.Components;
using BlazorWebAppMovieAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Razor components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register HttpClient
builder.Services.AddHttpClient("MovieApi", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["MovieApi:BaseUrl"]!);
});

// Register services
builder.Services.AddScoped<IMovieApiService, MovieApiService>();
builder.Services.AddScoped<IActorApiService, ActorApiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
