// DIP respeitado: o meio de envio é passado para a classe Notificacao,
// que é de alto nível e não conhece Email, SMS ou Push diretamente.
// Ambos dependem da abstração IMensagem.
//
// Para trocar o canal, basta passar outra implementação de IMensagem
// ao instanciar Notificacao — nenhuma linha dela precisa mudar.

IMensagem mensagem = new Email();
Notificacao notificacao = new Notificacao(mensagem);
notificacao.NotificarErro("Log de erro de sistema");
