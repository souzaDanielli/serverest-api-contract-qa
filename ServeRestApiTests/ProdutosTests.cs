using System.Text.Json;

namespace ServeRestApiTests;

public class ProdutosTests : ApiTestBase
{
    [Fact]
    [Trait("ID", "API-006")]
    public async Task API_006_CriarProdutoSemToken_DeveRetornar401()
    {
        var resposta = await Api.PostAsync("/produtos", new()
        {
            DataObject = new
            {
                nome = $"Produto Sem Token {Guid.NewGuid():N}",
                preco = 280,
                descricao = "Produto de teste sem autenticacao",
                quantidade = 10
            }
        });

        Assert.Equal(401, resposta.Status);

        using var doc = JsonDocument.Parse(await resposta.TextAsync());
        Assert.Equal(
            "Token de acesso ausente, inválido, expirado ou usuário do token não existe mais",
            doc.RootElement.GetProperty("message").GetString());
    }

    [Fact]
    [Trait("ID", "API-007")]
    public async Task API_007_CriarProdutoComTokenAdmin_DeveRetornar201()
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
                nome = $"Garrafa QA {Guid.NewGuid():N}",
                preco = 280,
                descricao = "Garrafa Térmica",
                quantidade = 145
            }
        });

        Assert.Equal(201, resposta.Status);

        using var doc = JsonDocument.Parse(await resposta.TextAsync());
        var root = doc.RootElement;

        Assert.Equal("Cadastro realizado com sucesso", root.GetProperty("message").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("_id").GetString()));
    }

    [Fact]
    [Trait("ID", "API-008")]
    public async Task API_008_ListarProdutos_DeveRetornar200EConterProdutoCriado()
    {
        var token = await CriarAdminEFazerLoginAsync();
        var nomeProduto = $"Produto Listagem {Guid.NewGuid():N}";

        var respostaCriacao = await Api.PostAsync("/produtos", new()
        {
            Headers = new Dictionary<string, string>
            {
                ["Authorization"] = token
            },
            DataObject = new
            {
                nome = nomeProduto,
                preco = 199,
                descricao = "Produto criado para validar listagem",
                quantidade = 25
            }
        });

        Assert.Equal(201, respostaCriacao.Status);

        using var docCriacao = JsonDocument.Parse(await respostaCriacao.TextAsync());
        var idCriado = docCriacao.RootElement.GetProperty("_id").GetString()!;

        var respostaListagem = await Api.GetAsync("/produtos");
        Assert.Equal(200, respostaListagem.Status);

        using var docListagem = JsonDocument.Parse(await respostaListagem.TextAsync());
        var produtos = docListagem.RootElement.GetProperty("produtos").EnumerateArray();

        Assert.Contains(produtos, p =>
            p.GetProperty("_id").GetString() == idCriado &&
            p.GetProperty("nome").GetString() == nomeProduto);
    }
}
