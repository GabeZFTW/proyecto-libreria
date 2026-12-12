-- Librería Fantasías: perfiles de gustos y consentimiento del lector.
-- Ejecutar sobre LibreriaDb ya existente, con copia de seguridad previa.
-- No borra tablas ni modifica registros de ventas.
CREATE TABLE IF NOT EXISTS PreferenciasLectura (
    UsuarioId INT NOT NULL PRIMARY KEY,
    CategoriaIds VARCHAR(500) NOT NULL DEFAULT '',
    LibroIds VARCHAR(500) NOT NULL DEFAULT '',
    AnalizarHistorial BOOLEAN NOT NULL DEFAULT FALSE,
    ActualizadaUtc DATETIME(6) NOT NULL,
    CONSTRAINT FK_PreferenciasLectura_Usuarios
       FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
