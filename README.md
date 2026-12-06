
## Resumo simples
O sistema funciona como uma agenda digital para uma clínica de massoterapia: o usuário 
cadastra dados, salva no banco, organiza horários e acompanha os atendimentos pela interface 
web.

## O que o projeto faz
- Cadastra clientes
- Cadastra serviços e especialidades
- Registra agendamentos
- Controla status do atendimento
- Permite login e cadastro de conta
- Exibe a agenda em uma interface web

## Estrutura das pastas
- Backend/: contém a aplicação principal em ASP.NET Core MVC
- Controllers/: controla as páginas e ações do sistema
- Entities/: representa as classes do banco e as regras principais da aplicação
- Services/: guarda a lógica e validações do negócio
- Repositories/: acessa os dados no banco
- DTOs/: objetos usados para transportar dados entre camadas
- Views/: páginas da interface do sistema em Razor
- Data/: configuração do banco e contexto do Entity Framework
- wwwroot/: arquivos estáticos como CSS, JavaScript e imagens
- Database/: script SQL do banco de dados

## Tecnologias
- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL
- HTML, CSS e JavaScript



## Como executar

**Requisitos:** .NET SDK 10 e PostgreSQL.

**1. Criar o banco e as tabelas**
Crie um banco chamado `agendamento` no PostgreSQL e execute nele o script que esta na pasta`Database/banco_dados_agendamento.sql`. Ele cria todas as tabelas e as especialidades padrão, inclusive as colunas da recuperação de senha, então não precisa rodar mais nada.

**2. Configurar o `.env`**
Crie um arquivo `.env` dentro da pasta `Backend/` com estas variáveis, trocando pelos seus dados:

```
POSTGRES_CONNECTION=Host=localhost;Port=5432;Database=agendamento;Username=postgres;Password=SUA_SENHA_AQUI
SMTP_HOST=smtp-relay.brevo.com
SMTP_PORT=587
SMTP_USER=seu_usuario_smtp
SMTP_PASSWORD=sua_senha_smtp
SMTP_FROM=seu_email_remetente@exemplo.com
APP_URL=http://localhost:5000
```

O Brevo é o serviço de e-mail que envia o código de recuperação de senha: crie uma conta gratuita e use as credenciais SMTP dela.

**3. Rodar o projeto**
Dentro da pasta `Backend/`:

```
dotnet run
```

Abra no navegador o endereço que aparecer no terminal.
