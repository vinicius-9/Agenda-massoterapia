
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



## Atualizações

- **Agenda:** datas em dd/MM/yyyy e hora com AM/PM (ex.: 2:00 PM). Dá para escolher no calendário ou digitar.
- **Clientes:** agora dá para excluir um cliente. Se ele tiver agendamento pendente ou confirmado, o sistema não deixa.
- **Perfil:** além de nome e especialidades, o terapeuta pode trocar a senha, informando a atual.
- **Recuperação de senha:** o sistema manda um código de 6 dígitos para o e-mail, válido por 15 minutos. Sem o código certo, a senha não muda.


 ## script usado no banco de dados   

  para guardar o código, a validade e as tentativas erradas, rodei isto na tabela `terapeuta`:
   
     ALTER TABLE terapeuta
          ADD COLUMN IF NOT EXISTS codigo_recuperacao_hash VARCHAR(64),
          ADD COLUMN IF NOT EXISTS codigo_recuperacao_expira TIMESTAMP,
          ADD COLUMN IF NOT EXISTS codigo_recuperacao_tentativas INT NOT NULL DEFAULT 0;

 
 o código de recuperação de senha é enviado pelo Brevo, um serviço de e-mail com plano gratuito, configurado pelo arquivo `.env` .  