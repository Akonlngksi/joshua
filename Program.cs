builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddDbContext<Cyberwise.Data.CyberwiseDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CyberwiseDb") ?? "Data Source=cyberwise.db"));
builder.Services.AddScoped<Cyberwise.Services.CyberwiseService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Cyberwise.Data.CyberwiseDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<Cyberwise.Components.App>().AddInteractiveServerRenderMode();

app.Run();
