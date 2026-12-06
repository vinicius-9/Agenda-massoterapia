CREATE TABLE especialidade (
    id SERIAL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL UNIQUE,
    duracao_padrao INT NOT NULL,
    preco_padrao NUMERIC(10,2) NOT NULL
);

CREATE TABLE terapeuta (
    id SERIAL PRIMARY KEY,
    nome VARCHAR(150) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    senha_hash VARCHAR(255) NOT NULL
);

CREATE TABLE terapeuta_especialidade (
    terapeuta_id INT NOT NULL REFERENCES terapeuta(id) ON DELETE CASCADE,
    especialidade_id INT NOT NULL REFERENCES especialidade(id),
    PRIMARY KEY (terapeuta_id, especialidade_id)
);

CREATE TABLE cliente (
    id SERIAL PRIMARY KEY,
    terapeuta_id INT NOT NULL REFERENCES terapeuta(id) ON DELETE CASCADE,
    nome VARCHAR(150) NOT NULL,
    telefone VARCHAR(20) NOT NULL,
    observacoes TEXT,
    UNIQUE (terapeuta_id, telefone)
);

CREATE TABLE servico (
    id SERIAL PRIMARY KEY,
    terapeuta_id INT NOT NULL REFERENCES terapeuta(id) ON DELETE CASCADE,
    especialidade_id INT NOT NULL REFERENCES especialidade(id),
    duracao_minutos INT NOT NULL CHECK (duracao_minutos > 0),
    preco NUMERIC(10,2) NOT NULL CHECK (preco >= 0),
    UNIQUE (terapeuta_id, especialidade_id)
);

CREATE TABLE agendamento (
    id SERIAL PRIMARY KEY,
    terapeuta_id INT NOT NULL REFERENCES terapeuta(id) ON DELETE CASCADE,
    cliente_id INT NOT NULL REFERENCES cliente(id) ON DELETE CASCADE,
    servico_id INT NOT NULL REFERENCES servico(id),
    data_hora TIMESTAMP NOT NULL,
    status VARCHAR(12) NOT NULL
        CHECK (status IN ('pendente', 'confirmado', 'concluido', 'cancelado'))
);

CREATE UNIQUE INDEX ux_agendamento_horario
    ON agendamento (terapeuta_id, data_hora)
    WHERE status <> 'cancelado';

INSERT INTO especialidade (nome, duracao_padrao, preco_padrao) VALUES
    ('Massagem relaxante', 60, 150),
    ('Drenagem linfática', 60, 160),
    ('Massagem modeladora', 50, 140);


-- Última atualização do banco de dados
-- Colunas usadas na recuperação de senha por e-mail:

    ALTER TABLE terapeuta
        ADD COLUMN IF NOT EXISTS codigo_recuperacao_hash VARCHAR(64),
        ADD COLUMN IF NOT EXISTS codigo_recuperacao_expira TIMESTAMP,
        ADD COLUMN IF NOT EXISTS codigo_recuperacao_tentativas INT NOT NULL DEFAULT 0;

-- Ele cria 3 colunas na tabela terapeuta: o código enviado (protegido), a validade e as tentativas erradas.