using desafio2.Models;

List<Pagamento> pagamentos = new List<Pagamento>
{
  new PagamentoCartao(),
  new PagamentoBoleto(),
  new PagamentoCartao(),
};

foreach (Pagamento pagamento in pagamentos)
{
  pagamento.ProcessarPagamento();
}


