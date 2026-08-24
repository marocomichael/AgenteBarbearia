namespace AgenteBarbearia.Api.Dtos
{
    /// <summary>
    /// DTO para a requisição de novo atendimento do suporte
    /// </summary>
    public record AtendimentoSuporteRequest(
            string nomeUsuario,
            string mensagem,
            DateTime? dataReferencia = null
        );
}
