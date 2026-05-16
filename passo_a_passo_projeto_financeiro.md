# 🚀 Passo a Passo: Construindo o Sistema Financeiro (Contas a PG)

Este documento detalha o processo completo de construção do seu sistema de gestão financeira utilizando **ASP.NET Core MVC**, desde o preparo da sua máquina até os ajustes finos nas regras de negócio das faturas de cartão de crédito.

---

## 1. Preparando a Máquina e o Ambiente
Antes de escrever qualquer linha de código, foi necessário preparar o terreno:
1. **Instalação do .NET SDK:** O coração do projeto. Instalamos o SDK do .NET (versão 9.0) para ter acesso à compilação e aos comandos `dotnet` no terminal.
2. **Editor de Código:** Utilização do VS Code ou Visual Studio com as extensões do C# instaladas para habilitar autocompletar e análise de erros.
3. **Criação do Projeto Base:** 
   No terminal, executamos o comando:
   ```bash
   dotnet new mvc -n contas_a_pg
   ```
   Isso criou toda a estrutura inicial do projeto (pastas Models, Views, Controllers e o arquivo Program.cs).

---

## 2. Configurando o Banco de Dados (Entity Framework Core)
Para armazenar os dados de forma persistente, optamos pelo **SQLite**, que é um banco de dados leve em arquivo.

1. **Instalação de Pacotes:**
   Adicionamos os pacotes do Entity Framework Core:
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.Sqlite
   dotnet add package Microsoft.EntityFrameworkCore.Tools
   ```
2. **Criação do AppDbContext:**
   Criamos a classe `AppDbContext` (dentro da pasta `Data`), que faz a ponte entre as classes do C# e as tabelas do banco de dados (ex: `DbSet<Receita>`, `DbSet<Cartao>`).
3. **Configuração no Program.cs:**
   Registramos o contexto no `Program.cs` conectando a uma string de conexão `Data Source=banco.db`.
4. **Migrations:**
   Rodamos comandos para gerar as tabelas físicas no arquivo SQLite (`dotnet ef migrations add InitialCreate` e `dotnet ef database update`).

---

## 3. Criando os Modelos de Dados (Models)
Os modelos são as representações dos dados do nosso sistema. Criamos classes como:
* **`Receita` e `Despesa`:** Possuem campos como Nome, Valor, Data, Status (Pago/Recebido) e flags de Recorrência e Parcelas.
* **`Cartao`:** Representa a configuração do cartão em si (Nome, Dia de Fechamento, Dia de Vencimento, Cor).
* **`CartaoGasto`:** Representa uma compra feita dentro de um cartão, amarrada a um ID de compra (`CompraId`) para agrupar compras parceladas.

---

## 4. Construção das Telas (Views) e Layout Base
A parte visual foi feita usando **Bootstrap 5** direto nas Views (arquivos `.cshtml`).
1. **`_Layout.cshtml`:** Alteramos o layout padrão para incluir um menu lateral e temas escuros, criando uma aparência "premium".
2. **Modais:** No lugar de criar uma tela separada para cadastrar novas despesas ou compras, implementamos *Modais* (janelas flutuantes) do Bootstrap para um fluxo mais rápido e moderno.
3. **Dashboards de Orçamento:** Criamos componentes visuais em barra de progresso (verde, amarelo, vermelho) para categorias como **Combustível**, **Mercado** e **Pessoal**.

---

## 5. Implementando a Lógica (Controllers)
Os Controllers conectam as Views com os Models. Aqui mora a verdadeira "inteligência" do sistema:
1. **Filtros de Mês e Ano:** Implementação de navegação temporal salvando o mês/ano pesquisado em *Cookies* do navegador para não perder o estado.
2. **Botão Alternar Pago/Pendente:** 
   Um método simples no Controller recebe o ID do item e inverte o status de pagamento `item.Pago = !item.Pago`, recarregando a página na sequência.
3. **Adiantamento de Parcelas:**
   Lógica matemática que encontra uma parcela futura (pelo `CompraId` e número da parcela) e atualiza a `Data` dela para o mês em exibição atual.

---

## 6. O Desafio das Parcelas e Recorrências
Uma das features mais complexas foi lidar com compras parceladas.
* Quando uma compra de R$ 1000 em 10x é adicionada, o backend entra em um laço de repetição (`for`).
* Ele cria **10 registros individuais** no banco, incrementando 1 mês na data a cada ciclo, e dividindo o valor (R$ 100/mês).
* Se for **recorrente**, ele faz a mesma coisa, mas projetando (por exemplo) 24 meses no futuro e mantendo o valor cheio em todas as vezes.
* **Exclusão em Massa:** Como todas as parcelas recebem um mesmo `CompraId` (um Guid universal), criamos o botão "Resetar Lançamento" que apaga todas as linhas com aquele mesmo `CompraId` de uma vez.

---

## 7. Integração de Alertas por E-mail
Para a categoria de "Combustível", o sistema faz uma soma automática dos gastos daquele mês em postos.
* Se os gastos atingirem 90% do limite ou 100%, o Controller aciona o `IEmailService`.
* Este serviço se conecta a um servidor SMTP (ex: Gmail) e dispara um alerta de "Limite Atingido" diretamente para o seu e-mail pessoal.

---

## 8. Ajuste Fino: Fechamento e Vencimento de Cartões
Nossa etapa mais recente e detalhista foi arrumar a dor de cabeça das faturas:
* **O Problema Inicial:** O sistema assumia que o vencimento da fatura estaria **sempre** no mês calendário seguinte ao da data de fechamento.
* **A Correção (Backend):** No `CartoesController`, alteramos a lógica para comparar os dias: 
  > *Se o dia do Vencimento for **maior** que o Dia do Fechamento (Ex: Fecha dia 5, vence dia 10), então a fatura vence no **mesmo mês** base.*
  > *Caso contrário (Fecha dia 25, vence dia 5), a fatura vai para o mês seguinte.*
* **A Correção (Frontend):** No `Index.cshtml` da página de Cartões, o período exibido no "card verdinho" estava hardcoded (chumbado) para retroceder um mês. Replicamos a regra lógica matemática da comparação `DiaVencimento > DiaFechamento` para o cálculo das datas de início e fim da fatura, sincronizando o que é salvo no banco com o que é exibido para o usuário.

---

### Resumo do Fluxo de Trabalho (Workflow)
Sempre que você rodava o sistema para testar, o fluxo de comandos era:
1. `cd c:\contas_a_pg` (Navegar até a pasta).
2. `dotnet watch` (Rodar com hot-reload para refletir as mudanças no código de forma instantânea na web).
3. Testar a funcionalidade visualmente e aprovar.

*O sistema evoluiu de um simples CRUD (Criar, Ler, Atualizar, Deletar) para uma plataforma de controle financeiro automatizada e baseada em regras de negócio complexas do mundo real!*



Models (Entidades do Banco):

Cartao.cs, CartaoGasto.cs, Despesa.cs e Receita.cs: Todos os campos agora têm comentários explicando seu propósito no sistema (ex: IsRecorrente, lógica do GrupoId para exclusão em lote, etc).
Data (Contexto):

AppDbContext.cs: Comentado o propósito do IdentityDbContext para a segurança da aplicação e explicado o que cada tabela (DbSet) representa.
Controllers (Controladores):

HomeController.cs: Explicado a lógica principal do Dashboard, os cálculos do saldo compensando as receitas do mês anterior, o uso de Cookies de persistência e o método para limpar a base de dados.
DespesasController.cs, ReceitasController.cs: Comentada a lógica de projeção de parcelamentos para 24 meses caso seja marcado como recorrente, e os algoritmos para ExcluirTudo.
CartoesController.cs: Incluídas explicações cruciais como o cálculo inteligente de quando a compra irá compor a fatura baseado nos dias de fechamento/vencimento e o gatilho de notificação de limite (EmailService).
Services:

EmailService.cs: Explicação da implementação do envio de e-mails, injeção de dependência e como são capturadas as chaves a partir do appsettings.json.
Configurações Globais:

Program.cs: Cada bloco de registro de serviço, injeção do Identity, configuração de localização para a Cultura Brasileira (pt-BR) e inicialização das rotas Razor / Controllers foram detalhadamente comentados no corpo do arquivo.
