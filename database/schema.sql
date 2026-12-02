-- Estrutura do banco SQLite do cadastro de clientes.
-- Este script já foi aplicado ao arquivo versionado
-- backend/src/CadastroClientes.Api/Data/clientes.db; não é preciso executá-lo.
-- Mantido no repositório como documentação e para recriar o banco se necessário:
--   sqlite3 backend/src/CadastroClientes.Api/Data/clientes.db < database/schema.sql

CREATE TABLE IF NOT EXISTS "Clientes" (
    "Id"           INTEGER NOT NULL CONSTRAINT "PK_Clientes" PRIMARY KEY AUTOINCREMENT,
    "Nome"         TEXT    NOT NULL CHECK (length("Nome") BETWEEN 2 AND 100),
    "Telefone"     TEXT    NOT NULL CHECK (length("Telefone") IN (10, 11)),
    "Cep"          TEXT    NOT NULL CHECK (length("Cep") = 8),
    "Logradouro"   TEXT    NOT NULL,
    "Numero"       TEXT    NOT NULL,
    "Complemento"  TEXT    NULL,
    "Bairro"       TEXT    NULL,
    "Cidade"       TEXT    NOT NULL,
    "Uf"           TEXT    NOT NULL CHECK (length("Uf") = 2),
    "DataCadastro" TEXT    NOT NULL
);
