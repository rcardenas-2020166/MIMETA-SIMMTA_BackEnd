-- Script para agregar nuevos campos a la tabla User
-- Ejecutar en la base de datos MySQL ANTES de usar la aplicación

-- Agregar nuevas columnas a la tabla User
ALTER TABLE `User` 
ADD COLUMN `UserEmail` VARCHAR(100) NULL AFTER `Address`,
ADD COLUMN `UserBirthday` DATE NULL AFTER `UserEmail`,
ADD COLUMN `UserGender` CHAR(1) NULL AFTER `UserBirthday`,
ADD COLUMN `EmployeeCode` VARCHAR(20) NULL AFTER `Username`;

-- Crear índice único para EmployeeCode
CREATE UNIQUE INDEX `IX_User_EmployeeCode` ON `User` (`EmployeeCode`);

-- Crear índice para UserEmail (opcional, para búsquedas rápidas)
CREATE INDEX `IX_User_UserEmail` ON `User` (`UserEmail`);

-- Actualizar registros existentes con códigos de empleado únicos
-- Formato: AÑO + 4 dígitos aleatorios (ej: 241234)
UPDATE `User` 
SET `EmployeeCode` = CONCAT(
    SUBSTRING(YEAR(NOW()), 3, 2), 
    LPAD(FLOOR(RAND() * 10000), 4, '0')
)
WHERE `EmployeeCode` IS NULL OR `EmployeeCode` = '';

-- Verificar que no hay duplicados
SELECT `EmployeeCode`, COUNT(*) as count 
FROM `User` 
GROUP BY `EmployeeCode` 
HAVING COUNT(*) > 1;