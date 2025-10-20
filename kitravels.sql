-- Usuários do aplicativo
CREATE TABLE usuarios (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  nome VARCHAR(150) NOT NULL,
  email VARCHAR(255) NOT NULL UNIQUE,
  senha_hash BYTEA NOT NULL,
  senha_salt BYTEA NOT NULL,
  telefone VARCHAR(30),
  criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Viagens
CREATE TABLE viagens (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  usuario_id UUID NOT NULL,
  titulo VARCHAR(255) NOT NULL,
  descricao TEXT,
  data_inicio DATE,
  data_fim DATE,
  moeda CHAR(3) DEFAULT 'BRL',
  criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
);

-- Roteiros (uma viagem pode ter vários roteiros diferentes
CREATE TABLE roteiros (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  viagem_id UUID NOT NULL,
  nome VARCHAR(200) NOT NULL,
  descricao TEXT,
  criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (viagem_id) REFERENCES viagens(id) ON DELETE CASCADE
);

-- Criar o tipo ENUM personalizado para roteiro_itens
CREATE TYPE tipo_roteiro_item AS ENUM (
  'atividade',
  'ponto_turistico',
  'restaurante',
  'evento',
  'outros'
);

-- Itens de roteiro (atividades diárias, pontos turísticos, restaurantes, eventos)
CREATE TABLE roteiro_itens (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  roteiro_id UUID NOT NULL,
  data_item DATE NOT NULL,
  hora_inicio TIME,
  hora_fim TIME,
  ordem INT DEFAULT 0,
  tipo tipo_roteiro_item DEFAULT 'atividade',
  titulo VARCHAR(255) NOT NULL,
  descricao TEXT,
  localizacao VARCHAR(255),
  custo_estimado DECIMAL(10,2) DEFAULT 0.00,
  moeda CHAR(3) DEFAULT 'BRL',
  criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (roteiro_id) REFERENCES roteiros(id) ON DELETE CASCADE
);

-- Índice para roteiro_itens
CREATE INDEX idx_roteiro_itens_data_ordem ON roteiro_itens (roteiro_id, data_item, ordem);

-- Voos (uma viagem pode ter vários voos)
CREATE TABLE voos (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  viagem_id UUID NOT NULL,
  numero_voo VARCHAR(30),
  companhia VARCHAR(100),
  origem VARCHAR(100),
  destino VARCHAR(100),
  partida TIMESTAMP,
  chegada TIMESTAMP,
  preco DECIMAL(10,2),
  moeda CHAR(3) DEFAULT 'BRL',
  classe_assento VARCHAR(50),
  observacoes TEXT,
  criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (viagem_id) REFERENCES viagens(id) ON DELETE CASCADE
);

-- Índice para voos
CREATE INDEX idx_voos_viagem_partida ON voos (viagem_id, partida);

-- Categorias de gastos
CREATE TABLE categorias_gastos (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  codigo VARCHAR(50) UNIQUE NOT NULL,
  nome VARCHAR(100) NOT NULL,
  descricao TEXT
);

-- Gastos da viagem
CREATE TABLE gastos (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  viagem_id UUID NOT NULL,
  roteiro_item_id UUID,
  usuario_pagou_id UUID,
  categoria_id UUID NOT NULL,
  valor DECIMAL(12,2) NOT NULL,
  moeda CHAR(3) DEFAULT 'BRL',
  data_gasto DATE,
  descricao TEXT,
  criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (viagem_id) REFERENCES viagens(id) ON DELETE CASCADE,
  FOREIGN KEY (roteiro_item_id) REFERENCES roteiro_itens(id) ON DELETE SET NULL,
  FOREIGN KEY (usuario_pagou_id) REFERENCES usuarios(id) ON DELETE SET NULL,
  FOREIGN KEY (categoria_id) REFERENCES categorias_gastos(id)
);

-- Índice para gastos
CREATE INDEX idx_gastos_viagem_categoria_data ON gastos (viagem_id, categoria_id, data_gasto);




--============================================== DADOS ===============================================
INSERT INTO categorias_gastos (codigo, nome, descricao) VALUES
('HOSPEDAGEM','Hospedagem','Hotéis, pousadas, Airbnb'),
('TRANSPORTE','Transporte','Passagens, táxi, Uber, aluguel de carro'),
('ALIMENTACAO','Alimentação','Restaurantes, cafés, mercados'),
('LAZER','Lazer','Passeios, eventos, entradas'),
('OUTROS','Outros','Despesas diversas');

-- USUÁRIOS
INSERT INTO usuarios (nome, email, senha_hash, telefone) VALUES
('Rebeca Tavares','rebeca@example.com','hash123','11999999999'),
('João Silva','joao@example.com','hash456','21988888888'),
('Maria Souza','maria@example.com','hash789','31977777777');

-- VIAGENS
INSERT INTO viagens (usuario_id, titulo, descricao, data_inicio, data_fim, moeda) VALUES
(1, 'Férias no Sul 2025', 'Viagem para Porto Alegre e Gramado', '2025-12-20', '2025-12-27', 'BRL'),
(1, 'Europa 2026', 'Roteiro de 2 semanas pela Europa', '2026-06-10', '2026-06-24', 'EUR'),
(2, 'Praias do Nordeste', 'Viagem para Salvador e Morro de São Paulo', '2025-11-05', '2025-11-15', 'BRL');

-- ROTEIROS
INSERT INTO roteiros (viagem_id, nome, descricao) VALUES
(1, 'Roteiro Porto Alegre', 'Passeios culturais e gastronômicos'),
(1, 'Roteiro Gramado', 'Passeios em Gramado e Canela'),
(2, 'Roteiro Paris', 'Turismo clássico em Paris'),
(3, 'Roteiro Salvador', 'Praias e pontos históricos de Salvador');

-- ITENS DE ROTEIRO
INSERT INTO roteiro_itens (roteiro_id, data_item, hora_inicio, hora_fim, ordem, tipo, titulo, descricao, localizacao) VALUES
(1, '2025-12-21', '09:00:00', '12:00:00', 1, 'ponto_turistico', 'Museu Iberê Camargo', 'Visita ao museu', 'Porto Alegre'),
(1, '2025-12-21', '13:00:00', '15:00:00', 2, 'restaurante', 'Churrascaria Gaúcha', 'Almoço típico', 'Porto Alegre'),
(2, '2025-12-23', '10:00:00', '13:00:00', 1, 'ponto_turistico', 'Lago Negro', 'Passeio e pedalinho', 'Gramado'),
(3, '2026-06-12', '09:00:00', '18:00:00', 1, 'ponto_turistico', 'Torre Eiffel', 'Subida e passeio nos arredores', 'Paris'),
(4, '2025-11-07', '10:00:00', '14:00:00', 1, 'ponto_turistico', 'Pelourinho', 'Centro histórico de Salvador', 'Salvador');

-- VOOS
INSERT INTO voos (viagem_id, numero_voo, companhia, origem, destino, partida, chegada, preco, moeda, classe_assento) VALUES
(1, 'AZ1234', 'Azul', 'GRU', 'POA', '2025-12-20 07:00:00', '2025-12-20 09:00:00', 450.00, 'BRL', 'Econômica'),
(1, 'AZ5678', 'Azul', 'POA', 'GRU', '2025-12-27 18:00:00', '2025-12-27 20:00:00', 470.00, 'BRL', 'Econômica'),
(2, 'AF4321', 'Air France', 'GRU', 'CDG', '2026-06-10 15:00:00', '2026-06-11 07:00:00', 3500.00, 'EUR', 'Executiva'),
(3, 'G31234', 'GOL', 'CGH', 'SSA', '2025-11-05 09:00:00', '2025-11-05 12:00:00', 750.00, 'BRL', 'Econômica');

-- GASTOS
INSERT INTO gastos (viagem_id, usuario_pagou_id, categoria_id, valor, moeda, data_gasto, descricao) VALUES
(1, 1, (SELECT id FROM categorias_gastos WHERE codigo='TRANSPORTE'), 920.00, 'BRL', '2025-12-20', 'Passagens ida e volta'),
(1, 1, (SELECT id FROM categorias_gastos WHERE codigo='ALIMENTACAO'), 150.00, 'BRL', '2025-12-21', 'Almoço em churrascaria'),
(1, 1, (SELECT id FROM categorias_gastos WHERE codigo='HOSPEDAGEM'), 800.00, 'BRL', '2025-12-22', 'Hotel em Porto Alegre'),
(2, 1, (SELECT id FROM categorias_gastos WHERE codigo='TRANSPORTE'), 3500.00, 'EUR', '2026-06-10', 'Passagem aérea SP-Paris'),
(2, 1, (SELECT id FROM categorias_gastos WHERE codigo='HOSPEDAGEM'), 1200.00, 'EUR', '2026-06-12', 'Hotel em Paris'),
(3, 2, (SELECT id FROM categorias_gastos WHERE codigo='ALIMENTACAO'), 200.00, 'BRL', '2025-11-07', 'Almoço no Pelourinho'),
(3, 2, (SELECT id FROM categorias_gastos WHERE codigo='LAZER'), 100.00, 'BRL', '2025-11-08', 'Show de música ao vivo');