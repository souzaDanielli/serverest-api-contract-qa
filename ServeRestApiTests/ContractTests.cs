using NJsonSchema;

namespace ServeRestApiTests;

public class ContractTests : ApiTestBase
{
    [Fact]
    [Trait("Category", "Contract")]
    public async Task Contrato_Login_DeveRespeitarSchema()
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

        var schema = await JsonSchema.FromJsonAsync(File.ReadAllText("Schemas/login.json"));
        var erros = schema.Validate(await resposta.TextAsync());
        Assert.Empty(erros);
    }

    [Fact]
    [Trait("Category", "Contract")]
    public async Task Contrato_ListagemUsuarios_DeveRespeitarSchema()
    {
        await CriarUsuarioAsync(administrador: false);

        var resposta = await Api.GetAsync("/usuarios");

        Assert.Equal(200, resposta.Status);

        var schema = await JsonSchema.FromJsonAsync(File.ReadAllText("Schemas/usuarios-lista.json"));
        var erros = schema.Validate(await resposta.TextAsync());
        Assert.Empty(erros);
    }

    [Fact]
    [Trait("Category", "Contract")]
    public async Task Contrato_ProdutoCriado_DeveRespeitarSchema()
    {
        var token = await CriarAdminEFazerLoginAsync();

        var resposta = await Api.PostAsync("/produtos", new()
        {
            Headers = new Dictionary<string, string>
            {
                ["Authorization"] = token
            },
            DataObject = new
            {
                nome = $"Produto Contrato {Guid.NewGuid():N}",
                preco = 350,
                descricao = "Validacao de contrato JSON",
                quantidade = 15
            }
        });

        Assert.Equal(201, resposta.Status);

        var schema = await JsonSchema.FromJsonAsync(File.ReadAllText("Schemas/produto-criado.json"));
        var erros = schema.Validate(await resposta.TextAsync());
        Assert.Empty(erros);
    }
}
