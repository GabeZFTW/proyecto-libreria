-- Ejecutar sobre LibreriaDb existente. Conserva libros, usuarios y transacciones.
CREATE TABLE IF NOT EXISTS Resenas (
    UsuarioId INT NOT NULL,
    LibroId INT NOT NULL,
    Calificacion INT NOT NULL,
    Comentario VARCHAR(1000) NOT NULL,
    ActualizadaUtc DATETIME(6) NOT NULL,
    PRIMARY KEY (UsuarioId, LibroId),
    INDEX IX_Resenas_LibroId (LibroId),
    CONSTRAINT CK_Resenas_Calificacion CHECK (Calificacion BETWEEN 1 AND 5),
    CONSTRAINT FK_Resenas_Usuarios FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Resenas_Libros FOREIGN KEY (LibroId) REFERENCES Libros(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS Deseos (
    UsuarioId INT NOT NULL,
    LibroId INT NOT NULL,
    PRIMARY KEY (UsuarioId, LibroId),
    INDEX IX_Deseos_LibroId (LibroId),
    CONSTRAINT FK_Deseos_Usuarios FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Deseos_Libros FOREIGN KEY (LibroId) REFERENCES Libros(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS AvisosDisponibilidad (
    UsuarioId INT NOT NULL,
    LibroId INT NOT NULL,
    Modalidad VARCHAR(12) NOT NULL,
    SolicitadoUtc DATETIME(6) NOT NULL,
    NotificadoUtc DATETIME(6) NULL,
    LeidoUtc DATETIME(6) NULL,
    PRIMARY KEY (UsuarioId, LibroId, Modalidad),
    INDEX IX_Avisos_LibroId_NotificadoUtc (LibroId, NotificadoUtc),
    CONSTRAINT CK_Avisos_Modalidad CHECK (Modalidad IN ('Compra', 'Alquiler')),
    CONSTRAINT FK_Avisos_Usuarios FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Avisos_Libros FOREIGN KEY (LibroId) REFERENCES Libros(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
