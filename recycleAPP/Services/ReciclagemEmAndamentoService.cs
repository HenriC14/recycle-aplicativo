namespace recycleAPP.Services;

public static class ReciclagemEmAndamentoService
{
    // ==========================================
    // ARMAZENAMENTO TEMPORÁRIO
    // ==========================================

    // FUTURA INTEGRAÇÃO COM BANCO DE DADOS:
    //
    // Substituir estas propriedades por uma consulta
    // e gravação de uma entidade de reciclagem no banco.
    //
    // Sugestão de campos futuros:
    // Id, RecicladorUsername, DataInicio, DataFim,
    // Status e dados da solicitação.
    //
    // O status poderá indicar:
    // - Aguardando confirmação
    // - Aceita
    // - Em andamento
    // - Cancelada
    // - Encerrada

    private static string? _usuarioUsername;

    private static DateTime? _dataInicio;

    public static event EventHandler? EstadoAlterado;

    // ==========================================
    // VERIFICAR ESTADO
    // ==========================================

    public static bool EstaAtiva =>
        _dataInicio.HasValue;

    public static DateTime? DataInicio =>
        _dataInicio;

    public static bool EstaAtivaPara(string? username)
    {
        return EstaAtiva &&
               !string.IsNullOrWhiteSpace(username) &&
               string.Equals(
                   _usuarioUsername,
                   username,
                   StringComparison.OrdinalIgnoreCase
               );
    }

    // ==========================================
    // INICIAR RECICLAGEM
    // ==========================================

    public static bool Iniciar(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return false;

        // Não substitui uma reciclagem que já está ativa.
        if (EstaAtiva)
            return false;

        _usuarioUsername = username;

        _dataInicio = DateTime.Now;

        NotificarAlteracao();

        return true;
    }

    // ==========================================
    // TEMPO DECORRIDO
    // ==========================================

    public static TimeSpan ObterTempoDecorrido()
    {
        if (!_dataInicio.HasValue)
            return TimeSpan.Zero;

        var tempo = DateTime.Now - _dataInicio.Value;

        return tempo < TimeSpan.Zero
            ? TimeSpan.Zero
            : tempo;
    }

    // ==========================================
    // ENCERRAR RECICLAGEM
    // ==========================================

    public static bool Encerrar(string username)
    {
        if (!EstaAtivaPara(username))
            return false;

        _usuarioUsername = null;

        _dataInicio = null;

        NotificarAlteracao();

        return true;
    }

    // ==========================================
    // CANCELAR RECICLAGEM
    // ==========================================

    public static bool Cancelar(string username)
    {
        if (!EstaAtivaPara(username))
            return false;

        // Por enquanto, cancelar e encerrar
        // possuem o mesmo comportamento.
        //
        // FUTURAMENTE:
        // O cancelamento deverá atualizar o status
        // da solicitação no banco de dados.
        // O encerramento normal deverá registrar
        // a conclusão da reciclagem.

        return Encerrar(username);
    }

    // ==========================================
    // NOTIFICAR AS TELAS
    // ==========================================

    private static void NotificarAlteracao()
    {
        EstadoAlterado?.Invoke(
            null,
            EventArgs.Empty
        );
    }
}