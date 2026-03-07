-- ProjetoLB - Schema MySQL
-- Médicos, Pacientes, Ambulatórios, Funcionários, Departamentos, Consultas

SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS projetolb CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE projetolb;

SET FOREIGN_KEY_CHECKS = 0;

-- Ordem de DROP por dependências (consulta -> funcionario -> demais)
DROP TABLE IF EXISTS `consulta`;
DROP TABLE IF EXISTS `funcionario`;
DROP TABLE IF EXISTS `medico`;
DROP TABLE IF EXISTS `paciente`;
DROP TABLE IF EXISTS `ambulatorio`;
DROP TABLE IF EXISTS `departamento`;

-- --------------------------------------------------------
-- Departamento (para funcionários)
-- --------------------------------------------------------
CREATE TABLE `departamento` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`id`),
  CONSTRAINT `chk_dep_nome` CHECK (TRIM(`nome`) <> '')
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Médico
-- --------------------------------------------------------
CREATE TABLE `medico` (
  `id_medico` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(150) NOT NULL,
  `cpf` VARCHAR(14) NOT NULL,
  `data_nascimento` DATE NOT NULL,
  `especialidade` VARCHAR(100) NOT NULL,
  `crm` VARCHAR(20) NOT NULL,
  `telefone` VARCHAR(20) NULL,
  PRIMARY KEY (`id_medico`),
  UNIQUE KEY `uk_medico_id_medico` (`id_medico`),
  UNIQUE KEY `uk_medico_cpf` (`cpf`),
  CONSTRAINT `chk_medico_nome` CHECK (TRIM(`nome`) <> '')
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Paciente
-- --------------------------------------------------------
CREATE TABLE `paciente` (
  `id_paciente` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(150) NOT NULL,
  `cpf` VARCHAR(14) NOT NULL,
  `data_nascimento` DATE NOT NULL,
  `endereco` VARCHAR(255) NOT NULL,
  `telefone` VARCHAR(20) NOT NULL,
  PRIMARY KEY (`id_paciente`),
  UNIQUE KEY `uk_paciente_id_paciente` (`id_paciente`),
  CONSTRAINT `chk_paciente_nome` CHECK (TRIM(`nome`) <> '')
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Ambulatório
-- --------------------------------------------------------
CREATE TABLE `ambulatorio` (
  `id_ambulatorio` INT NOT NULL AUTO_INCREMENT,
  `numero` INT NOT NULL,
  `andar` INT NOT NULL,
  `capacidade` FLOAT NOT NULL,
  PRIMARY KEY (`id_ambulatorio`),
  UNIQUE KEY `uk_ambulatorio_id_ambulatorio` (`id_ambulatorio`),
  CONSTRAINT `chk_amb_capacidade` CHECK (`capacidade` > 0),
  CONSTRAINT `chk_amb_andar` CHECK (`andar` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Funcionário
-- --------------------------------------------------------
CREATE TABLE `funcionario` (
  `id_funcionario` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(150) NOT NULL,
  `cpf` VARCHAR(14) NOT NULL,
  `data_nascimento` DATE NOT NULL,
  `salario` VARCHAR(20) NOT NULL,
  `departamento` INT NOT NULL,
  `telefone` VARCHAR(20) NOT NULL,
  PRIMARY KEY (`id_funcionario`),
  UNIQUE KEY `uk_funcionario_id_funcionario` (`id_funcionario`),
  CONSTRAINT `chk_func_nome` CHECK (TRIM(`nome`) <> ''),
  CONSTRAINT `fk_funcionario_departamento` FOREIGN KEY (`departamento`) REFERENCES `departamento` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Consulta
-- --------------------------------------------------------
CREATE TABLE `consulta` (
  `id_consulta` INT NOT NULL AUTO_INCREMENT,
  `data` DATE NOT NULL,
  `horario` TIME NOT NULL,
  `status` VARCHAR(50) NOT NULL,
  `id_medico` INT NOT NULL,
  `id_paciente` INT NOT NULL,
  `id_ambulatorio` INT NOT NULL,
  PRIMARY KEY (`id_consulta`),
  UNIQUE KEY `uk_consulta_id_consulta` (`id_consulta`),
  KEY `idx_consulta_data` (`data`),
  KEY `idx_consulta_horario` (`horario`),
  CONSTRAINT `fk_consulta_medico` FOREIGN KEY (`id_medico`) REFERENCES `medico` (`id_medico`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_consulta_paciente` FOREIGN KEY (`id_paciente`) REFERENCES `paciente` (`id_paciente`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_consulta_ambulatorio` FOREIGN KEY (`id_ambulatorio`) REFERENCES `ambulatorio` (`id_ambulatorio`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

SET FOREIGN_KEY_CHECKS = 1;
