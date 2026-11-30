using System.Text.Json;

namespace ServeRestApiTests;

public class LoginTests : ApiTestBase
{
    [Fact]
    [Trait("ID", "API-001")]
    public async Task API_001_LoginValido_DeveRetornar200EToken()
    {
        var (email, password, _) = await CriarUsuarioAsync(administrador: true);

        var resposta = await Api.PostAsync("/login", new()
        {
            DataObject = new
            {
                email,
                password
            }
        });

        Assert.Equal(200, resposta.Status);

        using var doc = JsonDocument.Parse(await resposta.TextAsync());
        var root = doc.RootElement;

        Assert.Equal("Login realizado com sucesso", root.GetProperty("message").GetString());
        var token = root.GetProperty("authorization").GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.StartsWith("Bearer ", token);
    }

    [Fact]
    [Trait("ID", "API-002")]
    public async Task API_002_LoginComSenhaErrada_DeveRetornar401()
    {
        var (email, _, _) = await CriarUsuarioAsync(administrador: true);

        var resposta = await Api.PostAsync("/login", new()
        {
            DataObject = new
            {
                email,
                password = "SenhaIncorreta@999"
            }
        });

        Assert.Equal(401, resposta.Status);

        using var doc = JsonDocument.Parse(await resposta.TextAsync());
        Assert.Equal("Email e/ou senha inválidos", doc.RootElement.GetProperty("message").GetString());
    }
}
