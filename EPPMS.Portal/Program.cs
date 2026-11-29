
using EPPMS.Application.DependencyInjection;
using EPPMS.Infrastructure.DependencyInjection;
using EPPMS.Portal.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Local development only.
if (!builder.Environment.IsDevelopment())
{
    throw new InvalidOperationException("This local build has authentication disabled.");
}

builder.Services
    .AddRazorPages()
    .AddRazorRuntimeCompilation();

builder.Services.AddHttpContextAccessor();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseRouting();
app.UseStatusCodePagesWithReExecute("/Error", "?statusCode={0}");
app.UseAuthorization();

app.MapStaticAssets();

app.MapGet("/", () => Results.Redirect("/Admin/Dashboard"))
    .AllowAnonymous();

app.MapRazorPages()
    .WithStaticAssets()
    .AllowAnonymous();

app.Run();
