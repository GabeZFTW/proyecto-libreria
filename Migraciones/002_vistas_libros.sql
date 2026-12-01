-- Ejecutar sobre la base existente. Las visitas se cuentan desde esta versión.
CREATE TABLE IF NOT EXISTS VistasLibros (
    LibroId INT NOT NULL,
    Total BIGINT NOT NULL,
    PRIMARY KEY (LibroId),
    CONSTRAINT FK_VistasLibros_Libros FOREIGN KEY (LibroId) REFERENCES Libros(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
