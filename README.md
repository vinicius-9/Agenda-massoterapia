# Bem-Estar Agenda

Sistema web de agendamento para clínica de massoterapia. O terapeuta cria uma conta, cadastra seus clientes e serviços e organiza os atendimentos em uma agenda.

## Funcionalidades

- Cadastro, login e recuperação de senha por e-mail (código de 6 dígitos)
- Perfil do terapeuta: nome, especialidades e troca de senha
- Clientes: cadastrar, buscar e excluir
- Serviços: duração e preço por especialidade
- Agendamentos: criar, ver por dia, semana ou todos, e alterar o status (pendente, confirmado, concluído, cancelado)
- Bloqueio de horários que conflitam com outro agendamento

## Tecnologias

C#, ASP.NET Core MVC, Entity Framework Core, PostgreSQL, HTML, CSS e JavaScript.

## Estrutura

| Pasta | Conteúdo |
|---|---|
| `Backend/` | Aplicação ASP.NET Core MVC |
| `Backend/Controllers` | Recebem as ações do usuário |
| `Backend/Services` | Regras de negócio e validações |
| `Backend/Repositories` | Acesso ao banco |
| `Backend/Views` | Telas (Razor) |
| `Database/` | Script SQL do banco |

## Como executar

**Requisitos:** [.NET SDK 10](https://dotnet.microsoft.com/download) e [PostgreSQL](https://www.postgresql.org/download/).

**1. Baixar o projeto**

```
git clone https://github.com/vinicius-9/Agenda-massoterapia.git
```

**2. Criar o banco**

No pgAdmin (ou `psql`), crie um banco chamado `agendamento` e execute nele o arquivo `Database/banco_dados_agendamento.sql`. Ele cria as tabelas e as especialidades padrão.

**3. Criar o arquivo `.env`**

Dentro da pasta `Backend/`, crie um arquivo chamado `.env`:

```
POSTGRES_CONNECTION=Host=localhost;Port=5432;Database=agendamento;Username=postgres;Password=SUA_SENHA
```

Troque `SUA_SENHA` pela senha do seu PostgreSQL.

**4. Rodar**

```
cd Backend
dotnet run
```

Abra no navegador o endereço que aparecer no terminal (ex.: `http://localhost:5000`).

## Primeiro uso

1. Clique em **Criar conta** e escolha suas especialidades.
2. Em **Clientes**, cadastre um cliente.
3. Em **Agendamentos**, escolha cliente, serviço e horário.

## Recuperação de senha (opcional)

O sistema funciona sem isto. Só a opção "Esqueci a senha" precisa de um serviço de e-mail. Para ativá-la, crie uma conta gratuita no [Brevo](https://www.brevo.com/) e adicione ao `.env`:

```
SMTP_HOST=smtp-relay.brevo.com
SMTP_PORT=587
SMTP_USER=usuario_smtp_do_brevo
SMTP_PASSWORD=senha_smtp_do_brevo
SMTP_FROM=seu_email_verificado@exemplo.com
```

O `SMTP_FROM` precisa ser um e-mail verificado no Brevo.
