var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    Console.WriteLine("Entrou no Middleware1");

    await next();

    Console.WriteLine("Saiu do Middleware1");
});

app.Use(async (context, next) =>
{
    Console.WriteLine("Entrou no Middleware2");
    if (context.Request.Path == "/bloqueado")
    {
        context.Response.StatusCode = 403;
        await context.Response.WriteAsync("Acesso Bloqueado");
        return;
    }
    await next();

    Console.WriteLine("Saiu do Middleware2");
});



app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
