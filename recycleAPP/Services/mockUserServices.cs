
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using recycleAPP.Models;

namespace recycleAPP.Services;

// ==================================================
// MODELO DE USUÁRIO
// ==================================================

public class MockUser
{
    public string Nome { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string ImagemDePerfil { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;

    public MockUserService.TipoUsuario Tipo { get; set; }

    public string Endereco { get; set; } = string.Empty;

    public int Seguidores { get; set; }
    public int Seguindo { get; set; }

    public double QuilosReciclados { get; set; }
    public int SaldoPontos { get; set; }

    public string MaterialMaisReciclado { get; set; } = string.Empty;
    public double MaterialMaisRecicladoPercentual { get; set; }

    public double UltimaAtividadePesoKg { get; set; }
    public string UltimaAtividadeMaterial { get; set; } = string.Empty;
    public double UltimaAtividadeKm { get; set; }
    public string UltimaAtividadeQuando { get; set; } = string.Empty;

    public List<MockUserService.MaterialPercentual> Composicao { get; set; } = new();

    public string HorarioFuncionamento { get; set; } = string.Empty;
    public bool PontoAberto { get; set; }

    public List<string> MateriaisAceitos { get; set; } = new();

    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

// ==================================================
// SERVIÇO MOCK
// ==================================================

public class MockUserService : IAuthService
{
    // ==============================================
    // SISTEMA DE FAVORITOS
    // ==============================================

    // Cada favorito pertence a um reciclador específico.
    // Assim, usuários diferentes podem ter favoritos diferentes.

    private static readonly HashSet<(string Reciclador, string Coletor)>
        Favoritos = new()
        {
            // Maria já começa com Ferro Velho Conceição favoritado.
            ("maria", "ferrovelho")
        };

    // Evento para atualizar a lista quando um favorito mudar.
    public static event Action? FavoritosAlterados;

    private static string NormalizarFavorito(string username)
    {
        return username.Trim().ToLowerInvariant();
    }

    // Verifica se o coletor está favoritado pelo reciclador.
    public static bool EstaFavorito(
        string recicladorUsername,
        string coletorUsername)
    {
        string reciclador =
            NormalizarFavorito(recicladorUsername);

        string coletor =
            NormalizarFavorito(coletorUsername);

        return Favoritos.Contains((reciclador, coletor));
    }

    // Adiciona ou remove um favorito.
    public static void AlternarFavorito(
        string recicladorUsername,
        string coletorUsername)
    {
        string reciclador =
            NormalizarFavorito(recicladorUsername);

        string coletor =
            NormalizarFavorito(coletorUsername);

        var relacionamento = (reciclador, coletor);

        if (Favoritos.Contains(relacionamento))
        {
            Favoritos.Remove(relacionamento);
        }
        else
        {
            Favoritos.Add(relacionamento);
        }

        FavoritosAlterados?.Invoke();
    }


    // ==============================================
    // TIPOS DE USUÁRIO
    // ==============================================

    public enum TipoUsuario
    {
        Reciclador,
        Coletor,
        EmpresaParceira
    }

    // ==============================================
    // COMPOSIÇÃO DOS MATERIAIS
    // ==============================================

    public class MaterialPercentual
    {
        public string Nome { get; set; } = string.Empty;
        public double Percentual { get; set; }
        public double PesoKg { get; set; }
    }

    // ==============================================
    // SOLICITAÇÕES DE RECICLAGEM
    // ==============================================

    public static List<SolicitacaoReciclagem> Solicitacoes { get; }
        = new();

    public static Task RegistrarSolicitacaoAsync(
        SolicitacaoReciclagem solicitacao)
    {
        Solicitacoes.Add(solicitacao);

        return Task.CompletedTask;
    }

    // ==============================================
    // SISTEMA DE SEGUIDORES
    // ==============================================

    // Armazena os relacionamentos entre usuários.
    // Cada relacionamento contém quem segue e quem é seguido.

    private static readonly HashSet<(string Seguidor, string Seguido)>
        Relacionamentos = new();

    // Padroniza o nome de usuário para evitar diferenças
    // entre letras maiúsculas e minúsculas.

    private static string NormalizarUsername(string username)
    {
        return username.Trim().ToLowerInvariant();
    }

    // Verifica se um usuário segue outro.

    public static bool EstaSeguindo(
        string seguidorUsername,
        string seguidoUsername)
    {
        string seguidor = NormalizarUsername(seguidorUsername);
        string seguido = NormalizarUsername(seguidoUsername);

        return Relacionamentos.Contains((seguidor, seguido));
    }

    // Seguir outro usuário.

    public static Task SeguirUsuarioAsync(
        string seguidorUsername,
        string seguidoUsername)
    {
        string seguidor = NormalizarUsername(seguidorUsername);
        string seguido = NormalizarUsername(seguidoUsername);

        // Impede que o usuário siga a si mesmo.
        if (seguidor == seguido)
            return Task.CompletedTask;

        // HashSet impede relacionamentos duplicados.
        Relacionamentos.Add((seguidor, seguido));

        return Task.CompletedTask;
    }

    // Deixar de seguir outro usuário.

    public static Task DeixarDeSeguirUsuarioAsync(
        string seguidorUsername,
        string seguidoUsername)
    {
        string seguidor = NormalizarUsername(seguidorUsername);
        string seguido = NormalizarUsername(seguidoUsername);

        Relacionamentos.Remove((seguidor, seguido));

        return Task.CompletedTask;
    }

    // Quantidade de seguidores de um usuário.

    public static int ObterQuantidadeSeguidores(string username)
    {
        string usuario = NormalizarUsername(username);

        var mock = Usuarios.FirstOrDefault(u =>
            NormalizarUsername(u.Username) == usuario);

        int quantidadeInicial = mock?.Seguidores ?? 0;

        int novosSeguidores = Relacionamentos.Count(r =>
            r.Seguido == usuario);

        return quantidadeInicial + novosSeguidores;
    }

    // Quantidade de usuários que uma pessoa segue.

    public static int ObterQuantidadeSeguindo(string username)
    {
        string usuario = NormalizarUsername(username);

        var mock = Usuarios.FirstOrDefault(u =>
            NormalizarUsername(u.Username) == usuario);

        int quantidadeInicial = mock?.Seguindo ?? 0;

        int novosSeguindo = Relacionamentos.Count(r =>
            r.Seguidor == usuario);

        return quantidadeInicial + novosSeguindo;
    }

    // ==============================================
    // USUÁRIOS MOCK
    // ==============================================

    private static readonly List<MockUser> Usuarios = new()
    {
        // ==============================================
        // COLETORES
        // ==============================================

        // FERRO VELHO CONCEIÇÃO

        new MockUser
        {
            Nome = "Ferro Velho Conceicao",
            Username = "ferrovelho",
            Cpf = "00000000000",
            Cnpj = "12345678910111",
            Email = "ferrovelho@teste.com",
            ImagemDePerfil = "ferrovelho_conceicao.png",
            Senha = "123456",
            Tipo = TipoUsuario.Coletor,

            Endereco = "Av. Conceição, 3552 - Vila Maria Alta, São Paulo - SP, 02135-001",

            Latitude = -23.494828,
            Longitude = -46.583412,

            Seguidores = 5,
            Seguindo = 10,
            QuilosReciclados = 20,

            MaterialMaisReciclado = "Plastico",
            MaterialMaisRecicladoPercentual = 70,

            UltimaAtividadePesoKg = 20,
            UltimaAtividadeMaterial = "Plastico",
            UltimaAtividadeKm = 1.2,
            UltimaAtividadeQuando = "Ontem",

            Composicao = new List<MaterialPercentual>
            {
                new() { Nome = "Plastico", Percentual = 70, PesoKg = 14 },
                new() { Nome = "Metal", Percentual = 12, PesoKg = 2.4 },
                new() { Nome = "Vidro", Percentual = 3, PesoKg = 0.6 },
                new() { Nome = "Papel", Percentual = 0, PesoKg = 0 }
            },

            HorarioFuncionamento = "08:00 - 18:00",
            PontoAberto = true,

            MateriaisAceitos = new List<string>
            {
                "Plastico",
                "Metal",
                "Vidro",
                "Papel"
            }
        },

        // METAL FORTE RECICLAGEM

        new MockUser
        {
            Nome = "Metal Forte Reciclagem",
            Username = "metalforth",
            Cpf = "33333333333",
            Cnpj = "33333333000133",
            Email = "metalforth@teste.com",
            Senha = "123456",
            Tipo = TipoUsuario.Coletor,

            Endereco = "Rua Curuçá, 580 - Vila Maria, São Paulo - SP",

            Latitude = -23.487920,
            Longitude = -46.582100,

            HorarioFuncionamento = "08:00 - 17:00",
            PontoAberto = true,

            MateriaisAceitos = new List<string>
            {
                "Metal"
            }
        },

        // PLASTISUL RECICLAGEM

        new MockUser
        {
            Nome = "Plastisul Reciclagem",
            Username = "plastisul",
            Cpf = "44444444444",
            Cnpj = "44444444000144",
            Email = "plastisul@teste.com",
            Senha = "123456",
            Tipo = TipoUsuario.Coletor,

            Endereco = "Rua Araritaguaba, 350 - Vila Maria Baixa, São Paulo - SP",

            Latitude = -23.501100,
            Longitude = -46.584700,

            HorarioFuncionamento = "09:00 - 18:00",
            PontoAberto = true,

            MateriaisAceitos = new List<string>
            {
                "Plastico"
            }
        },

        // PAPEL NOVO COLETA

        new MockUser
        {
            Nome = "Papel Novo Coleta",
            Username = "papelnovo",
            Cpf = "55555555555",
            Cnpj = "55555555000155",
            Email = "papelnovo@teste.com",
            Senha = "123456",
            Tipo = TipoUsuario.Coletor,

            Endereco = "Rua da Gávea, 820 - Vila Maria, São Paulo - SP",

            Latitude = -23.493000,
            Longitude = -23.571800,

            HorarioFuncionamento = "08:30 - 17:30",
            PontoAberto = true,

            MateriaisAceitos = new List<string>
            {
                "Papel"
            }
        },

        // VIDRO VERDE COLETA

        new MockUser
        {
            Nome = "Vidro Verde Coleta",
            Username = "vidroverde",
            Cpf = "66666666666",
            Cnpj = "66666666000166",
            Email = "vidroverde@teste.com",
            Senha = "123456",
            Tipo = TipoUsuario.Coletor,

            Endereco = "Rua Andaraí, 415 - Vila Maria Alta, São Paulo - SP",

            Latitude = -23.487500,
            Longitude = -46.574200,

            HorarioFuncionamento = "10:00 - 19:00",
            PontoAberto = true,

            MateriaisAceitos = new List<string>
            {
                "Vidro"
            }
        },

        // ECO DUPLA RECICLAGEM

        new MockUser
        {
            Nome = "Eco Dupla Reciclagem",
            Username = "ecodupla",
            Cpf = "77777777777",
            Cnpj = "77777777000177",
            Email = "ecodupla@teste.com",
            Senha = "123456",
            Tipo = TipoUsuario.Coletor,

            Endereco = "Rua Eli, 225 - Vila Maria, São Paulo - SP",

            Latitude = -23.484300,
            Longitude = -46.588200,

            HorarioFuncionamento = "08:00 - 16:00",
            PontoAberto = true,

            MateriaisAceitos = new List<string>
            {
                "Plastico",
                "Metal"
            }
        },

        // RECICLA TRÊS IRMÃOS

        new MockUser
        {
            Nome = "Recicla Tres Irmaos",
            Username = "reciclatres",
            Cpf = "88888888888",
            Cnpj = "88888888000188",
            Email = "reciclatres@teste.com",
            Senha = "123456",
            Tipo = TipoUsuario.Coletor,

            Endereco = "Av. Alberto Byington, 1450 - Vila Maria, São Paulo - SP",

            Latitude = -23.493700,
            Longitude = -23.566800,

            HorarioFuncionamento = "08:00 - 18:30",
            PontoAberto = true,

            MateriaisAceitos = new List<string>
            {
                "Plastico",
                "Vidro",
                "Papel"
            }
        },

        // ==============================================
        // RECICLADORES
        // ==============================================

        new MockUser
        {
            Nome = "Maria Reciclagem",
            Username = "maria",
            Cpf = "11111111111",
            Email = "maria@teste.com",
            Senha = "123456",
            ImagemDePerfil = "maria_reciclador.png",
            Tipo = TipoUsuario.Reciclador,

            Endereco = "Rua das Flores, 120, Jardim Sao Paulo, Sao Paulo, SP",

            Seguidores = 12,
            Seguindo = 8,
            QuilosReciclados = 35,
            SaldoPontos = 1000,

            MaterialMaisReciclado = "Papel",
            MaterialMaisRecicladoPercentual = 55,

            UltimaAtividadePesoKg = 3.5,
            UltimaAtividadeMaterial = "Papel",
            UltimaAtividadeKm = 0.8,
            UltimaAtividadeQuando = "Hoje",

            Composicao = new List<MaterialPercentual>
            {
                new() { Nome = "Papel", Percentual = 55, PesoKg = 19.25 },
                new() { Nome = "Plastico", Percentual = 30, PesoKg = 10.5 },
                new() { Nome = "Vidro", Percentual = 10, PesoKg = 3.5 },
                new() { Nome = "Metal", Percentual = 5, PesoKg = 1.75 }
            }
        },

        // ==============================================
        // EMPRESA PARCEIRA
        // ==============================================

        new MockUser
        {
            Nome = "EcoParceira LTDA",
            Username = "ecoparceira",
            Cpf = "22222222222",
            Cnpj = "99888777000166",
            Email = "eco@teste.com",
            Senha = "123456",
            Tipo = TipoUsuario.EmpresaParceira
        }
    };

    // ==============================================
    // CONSULTAR PONTOS DE COLETA
    // ==============================================

    public Task<List<MockUser>> GetPontosColetaAsync()
    {
        var pontos = Usuarios
            .Where(u => u.Tipo == TipoUsuario.Coletor)
            .ToList();

        return Task.FromResult(pontos);
    }

    // ==============================================
    // LOGIN DO RECICLADOR
    // ==============================================

    public Task<MockUser?> TryLoginAsync(
        string username,
        string senha)
    {
        var user = Usuarios.FirstOrDefault(u =>
            u.Username.Equals(
                username,
                StringComparison.OrdinalIgnoreCase) &&
            u.Senha == senha);

        return Task.FromResult(user);
    }

    // ==============================================
    // LOGIN DO COLETOR
    // ==============================================

    public Task<MockUser?> TryLoginColetorAsync(
        string cpf,
        string cnpj,
        string senha)
    {
        var user = Usuarios.FirstOrDefault(u =>
            u.Tipo == TipoUsuario.Coletor &&
            u.Cpf == cpf &&
            u.Cnpj == cnpj &&
            u.Senha == senha);

        return Task.FromResult(user);
    }

    // ==============================================
    // CADASTRO DE RECICLADOR
    // ==============================================

    public Task<string?> RegisterAsync(MockUser novoUsuario)
    {
        var erro = ValidarDuplicidade(
            novoUsuario,
            checarCnpj: false);

        if (erro is not null)
            return Task.FromResult<string?>(erro);

        novoUsuario.Tipo = TipoUsuario.Reciclador;

        Usuarios.Add(novoUsuario);

        return Task.FromResult<string?>(null);
    }

    // ==============================================
    // CADASTRO DE COLETOR
    // ==============================================

    public Task<string?> RegisterColetorAsync(
        MockUser novoColetor)
    {
        var erro = ValidarDuplicidade(
            novoColetor,
            checarCnpj: true);

        if (erro is not null)
            return Task.FromResult<string?>(erro);

        novoColetor.Tipo = TipoUsuario.Coletor;

        Usuarios.Add(novoColetor);

        return Task.FromResult<string?>(null);
    }

    // ==============================================
    // VALIDAR DUPLICIDADE
    // ==============================================

    private static string? ValidarDuplicidade(
        MockUser usuario,
        bool checarCnpj)
    {
        if (Usuarios.Any(u =>
            u.Username.Equals(
                usuario.Username,
                StringComparison.OrdinalIgnoreCase)))
        {
            return "Esse nome de usuario ja esta em uso.";
        }

        if (Usuarios.Any(u => u.Cpf == usuario.Cpf))
        {
            return "Esse CPF ja esta cadastrado.";
        }

        if (Usuarios.Any(u =>
            u.Email.Equals(
                usuario.Email,
                StringComparison.OrdinalIgnoreCase)))
        {
            return "Esse e-mail ja esta cadastrado.";
        }

        if (checarCnpj &&
            Usuarios.Any(u => u.Cnpj == usuario.Cnpj))
        {
            return "Esse CNPJ ja esta cadastrado.";
        }

        return null;
    }
}
