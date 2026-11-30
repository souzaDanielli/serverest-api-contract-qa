using System.Text.Json;
using Microsoft.Playwright;

namespace ServeRestApiTests;

public abstract class ApiTestBase : IAsyncLifetime
{
    private IPlaywright _playwright = default!;
    protected IAPIRequestContext Api = default!;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        Api = await _playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = Environment.GetEnvironmentVariable("API_BASE_URL") ?? "http://localhost:3000"
        });
    }

    public async Task DisposeAsync()
    {
        await Api.DisposeAsync();
        _playwright.Dispose();
    }

    protected static string GerarEmailUnico() => $"qa.{Guid.NewGuid():N}@example.com";

    protected async Task<(string Email, string Password, string Id)> CriarUsuarioAsync(
        bool administrador = true,
        string? nome = null,
        string? email = null,
        string? password = null)
    {
        var userEmail = email ?? GerarEmailUnico();
        var userPassword = password ?? "SenhaQa@123";
        var userName = nome ?? $"QA User {Guid.NewGuid():N}"[..20];

        var resposta = await Api.PostAsync("/usuarios", new()
        {
            DataObject = new
            {
                nome = userName,
                email = userEmail,
                password = userPassword,
                administrador = administrador ? "true" : "false"
            }
        });

        Assert.Equal(201, resposta.Status);

        using var doc = JsonDocument.Parse(await resposta.TextAsync());
        var id = doc.RootElement.GetProperty("_id").GetString()!;

        return (userEmail, userPassword, id);
    }

    protected async Task<string> CriarAdminEFazerLoginAsync()
    {
        var (email, password, _) = await CriarUsuarioAsync(administrador: true);

        var respostaLogin = await Api.PostAsync("/login", new()
        {
            DataObject = new
            {
                email,
                password
            }
        });

        Assert.Equal(200, respostaLogin.Status);

        using var doc = JsonDocument.Parse(await respostaLogin.TextAsync());
        return doc.RootElement.GetProperty("authorization").GetString()!;
    }
}
