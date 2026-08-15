using System.Numerics;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const string emailPath = "nurahmetpulat_gmail_com";

app.MapGet($"/{emailPath}", (HttpContext ctx) =>
{
    string? xRaw = ctx.Request.Query["x"];
    string? yRaw = ctx.Request.Query["y"];

    if (!int.TryParse(xRaw, out int x) ||
        !int.TryParse(yRaw, out int y))
    {
        return Results.Text("NaN", "text/plain");
    }

    int gcd = GCD(x, y);
    int lcm = x / gcd * y;

    return Results.Text(lcm.ToString(CultureInfo.InvariantCulture), "text/plain");
});

app.Run();
static int GCD(int a, int b)
{
    while (b != 0)
    {
        int temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}