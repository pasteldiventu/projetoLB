-- ProjetoLB - Schema MySQL
-- Médicos, Pacientes, Ambulatórios, Funcionários, Departamentos, Consultas

SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS projetolb CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE projetolb;

SET FOREIGN_KEY_CHECKS = 0;

-- --------------------------------------------------------
-- Departamento (para funcionários)
-- --------------------------------------------------------
DROP TABLE IF EXISTS `departamento`;
CREATE TABLE `departamento` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`id`),
  CONSTRAINT `chk_dep_nome` CHECK (TRIM(`nome`) <> '')
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Médico
-- --------------------------------------------------------
DROP TABLE IF EXISTS `medico`;
CREATE TABLE `medico` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(150) NOT NULL,
  `idade` INT NOT NULL,
  PRIMARY KEY (`id`),
  CONSTRAINT `chk_medico_idade` CHECK (`idade` > 0 AND `idade` < 150),
  CONSTRAINT `chk_medico_nome` CHECK (TRIM(`nome`) <> '')
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Paciente
-- --------------------------------------------------------
DROP TABLE IF EXISTS `paciente`;
CREATE TABLE `paciente` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(150) NOT NULL,
  PRIMARY KEY (`id`),
  CONSTRAINT `chk_paciente_nome` CHECK (TRIM(`nome`) <> '')
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Ambulatório
-- --------------------------------------------------------
DROP TABLE IF EXISTS `ambulatorio`;
CREATE TABLE `ambulatorio` (
  `numero` INT NOT NULL,
  `capacidade` INT NOT NULL,
  `andar` INT NOT NULL,
  PRIMARY KEY (`numero`),
  CONSTRAINT `chk_amb_capacidade` CHECK (`capacidade` > 0),
  CONSTRAINT `chk_amb_andar` CHECK (`andar` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Funcionário
-- --------------------------------------------------------
DROP TABLE IF EXISTS `funcionario`;
CREATE TABLE `funcionario` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(150) NOT NULL,
  `salario` DECIMAL(12,2) NOT NULL,
  `id_departamento` INT NOT NULL,
  PRIMARY KEY (`id`),
  CONSTRAINT `chk_func_nome` CHECK (TRIM(`nome`) <> ''),
  CONSTRAINT `chk_func_salario` CHECK (`salario` > 0),
  CONSTRAINT `fk_funcionario_departamento` FOREIGN KEY (`id_departamento`) REFERENCES `departamento` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Médico atende em ambulatório (N:N)
-- --------------------------------------------------------
DROP TABLE IF EXISTS `medico_atende_ambulatorio`;
CREATE TABLE `medico_atende_ambulatorio` (
  `id_medico` INT NOT NULL,
  `numero_ambulatorio` INT NOT NULL,
  PRIMARY KEY (`id_medico`, `numero_ambulatorio`),
  CONSTRAINT `fk_maa_medico` FOREIGN KEY (`id_medico`) REFERENCES `medico` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_maa_ambulatorio` FOREIGN KEY (`numero_ambulatorio`) REFERENCES `ambulatorio` (`numero`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Consulta
-- --------------------------------------------------------
DROP TABLE IF EXISTS `consulta`;
CREATE TABLE `consulta` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `id_medico` INT NOT NULL,
  `id_paciente` INT NOT NULL,
  `numero_ambulatorio` INT NOT NULL,
  `data` DATE NOT NULL,
  `horario` TIME NOT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_consulta_data` (`data`),
  KEY `idx_consulta_horario` (`horario`),
  CONSTRAINT `fk_consulta_medico` FOREIGN KEY (`id_medico`) REFERENCES `medico` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_consulta_paciente` FOREIGN KEY (`id_paciente`) REFERENCES `paciente` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_consulta_ambulatorio` FOREIGN KEY (`numero_ambulatorio`) REFERENCES `ambulatorio` (`numero`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

SET FOREIGN_KEY_CHECKS = 1;
