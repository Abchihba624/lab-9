using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

// Включаем показ страниц ошибок
app.UseExceptionHandler("/error"); // глобальная обработка исключений
app.UseStatusCodePagesWithReExecute("/error/{0}"); // обработка ошибок 404, 403 и др.

app.UseStaticFiles();
app.MapRazorPages();

// Пример маршрута, который вызывает исключение
app.MapGet("/crash", () =>
{
    throw new Exception("Произошла ошибка");
});

// Пример маршрута 404 (если обратиться несуществующий URL — попадём на страницу error/404)
app.MapGet("/", () => Results.Content(
@"<html>
<body>
<h2>main page</h2>
<p>errors page:</p>
<ul>
<li><a href='/crash'>crash (/crash)</a></li>
<li><a href='/not-exist'> 404 (/not-exist)</a></li>
</ul>
</body>
</html>", "text/html"));

app.Run();

