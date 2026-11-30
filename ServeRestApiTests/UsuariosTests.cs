using System.Text.Json;

namespace ServeRestApiTests;

public class UsuariosTests : ApiTestBase
{
    [Fact]
    [Trait("ID", "API-003")]
    public async Task API_003_CadastroUsuarioValido_DeveRetornar201()
    {
        var email = GerarEmailUnico();

        var resposta = await Api.PostAsync("/usuarios", new()
        {
            DataObject = new
            {
                nome = "QA Usuario Valido",
                email,
                password = "SenhaQa@123",
                administrador = "true"
            }
        });

        Assert.Equal(201, resposta.Status);

        using var doc = JsonDocument.Parse(await resposta.TextAsync());
        var root = doc.RootElement;

        Assert.Equal("Cadastro realizado com sucesso", root.GetProperty("message").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("_id").GetString()));
    }

    [Fact]
    [Trait("ID", "API-004")]
    public async Task API_004_CadastroComEmailDuplicado_DeveRetornar400()
    {
        var (emailExistente, _, _) = await CriarUsuarioAsync(administrador: true);

        var resposta = await Api.PostAsync("/usuarios", new()
        {
            DataObject = new
            {
                nome = "QA Usuario Duplicado",
                email = emailExistente,
                password = "OutraSenha@123",
                administrador = "true"
            }
        });

        Assert.Equal(400, resposta.Status);

        using var doc = JsonDocument.Parse(await resposta.TextAsync());
        Assert.Equal("Este email já está sendo usado", doc.RootElement.GetProperty("message").GetString());
    }

    [Fact]
    [Trait("ID", "API-005")]
    public async Task API_005_CadastroComCampoObrigatorioAusente_DeveRetornar400()
    {
        var resposta = await Api.PostAsync("/usuarios", new()
        {
            DataObject = new
            {
                nome = "QA Sem Administrador",
                email = GerarEmailUnico(),
                password = "SenhaQa@123"
            }
        });

        Assert.Equal(400, resposta.Status);

        using var doc = JsonDocument.Parse(await resposta.TextAsync());
        Assert.Equal(
            "administrador é obrigatório",
            doc.RootElement.GetProperty("administrador").GetString());
    }
}
