// Módulo de alto nível: depende apenas da abstração IMensagem,
// nunca de uma implementação concreta (Email, SMS, Push...).
// Quem cria a Notificacao é quem escolhe o canal — injeção pelo construtor.
public class Notificacao
{
    private readonly IMensagem _canal;

    public Notificacao(IMensagem canal)
    {
        _canal = canal;
    }

    public void NotificarErro(string mensagem)
    {
        _canal.EnviarMensagem(mensagem);
    }
}
