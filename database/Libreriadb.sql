
-- Proyecto Libreria 

DROP DATABASE IF EXISTS LibreriaDb;
CREATE DATABASE LibreriaDb;
USE LibreriaDb;


CREATE TABLE Categorias (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL
);

INSERT INTO Categorias (Nombre) VALUES
('Fantasía'), ('Distopía'), ('Literatura Classic'), ('Romance'), ('Misterio'), ('Ciencia Ficción'), ('Terror'),
('Comics'), ('Computación'), ('Lenguaje'), ('Medicina'), ('Economía'), ('Arte');

CREATE TABLE Libros (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Titulo VARCHAR(150) NOT NULL,
    Autor VARCHAR(100) NOT NULL,
    PrecioCompra DECIMAL(10, 2) NOT NULL,
    PrecioRenta DECIMAL(10, 2) NOT NULL,
    ImagenUrl VARCHAR(255),
    Descripcion TEXT,
    Stock INT NOT NULL DEFAULT 10,
    CategoriaId INT NULL,
    FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id)
);

-- Libros 
INSERT INTO Libros (Titulo, Autor, PrecioCompra, PrecioRenta, ImagenUrl, Descripcion, Stock, CategoriaId) VALUES
('Harry Potter y la Piedra Filosofal', 'J.K. Rowling', 50.00, 15.00, '/image/harrypotter1.jpg',
 'Primer libro de la saga Harry Potter.', 10, 1),

('Harry Potter y la Cámara Secreta', 'J.K. Rowling', 50.00, 15.00, '/image/harrypotter2.jpg',
 'Segundo libro de la saga Harry Potter.', 10, 1),

('Cien Años de Soledad', 'Gabriel García Márquez', 45.00, 12.00, '/image/cien_anos.jpg',
 'Obra maestra del realismo mágico.', 10, 3),

('1984', 'George Orwell', 35.00, 10.00, '/image/1984.jpg',
 'Novela distópica de crítica social y política.', 10, 2);

-- Mas Libros 
INSERT INTO Libros (Titulo, Autor, PrecioCompra, PrecioRenta, ImagenUrl, Descripcion, Stock, CategoriaId) VALUES
('El Hobbit', 'J.R.R. Tolkien', 40.00, 10.00, '/image/el_hobbit.jpg',
 'Aventura de Bilbo Bolsón en la Tierra Media.', 10, 1),

('Orgullo y Prejuicio', 'Jane Austen', 38.00, 10.00, '/image/orgullo_prejuicio.jpg',
 'Novela clásica sobre el amor, las relaciones y las diferencias sociales.', 10, 4),

('Don Quijote de la Mancha', 'Miguel de Cervantes', 45.00, 12.00, '/image/don_quijote.jpg',
 'Clásica obra literaria sobre las aventuras de Don Quijote y Sancho Panza.', 10, 3),

('El Principito', 'Antoine de Saint-Exupéry', 30.00, 8.00, '/image/el_principito.jpg',
 'Relato que aborda la amistad, el amor y la importancia de ver más allá de las apariencias.', 10, 3),

('Drácula', 'Bram Stoker', 42.00, 11.00, '/image/dracula.jpg',
 'Novela clásica de terror protagonizada por el famoso conde vampiro.', 10, 7),

('Frankenstein', 'Mary Shelley', 40.00, 10.00, '/image/frankenstein.jpg',
 'Historia sobre un científico que crea una criatura y debe afrontar las consecuencias.', 10, 7),

('Los Juegos del Hambre', 'Suzanne Collins', 42.00, 11.00, '/image/juegos_hambre.jpg',
 'Novela distópica sobre una sociedad dividida y un peligroso torneo.', 10, 2),

('Sherlock Holmes: Estudio en Escarlata', 'Arthur Conan Doyle', 35.00, 9.00, '/image/sherlock_holmes.jpg',
 'Primera novela protagonizada por el famoso detective Sherlock Holmes.', 10, 5);

 -- Algunos libros más
 INSERT INTO Libros (Titulo, Autor, PrecioCompra, PrecioRenta, ImagenUrl, Descripcion, Stock, CategoriaId) VALUES
('Los Primeros 90 Días', 'Michael D. Watkins', 55.00, 14.00, '/image/90dias.jpg',
 'Guía para líderes en transición durante sus primeros meses en un nuevo puesto.', 10, 12),

('Absolute Batman: The Zoo', 'Scott Snyder', 45.00, 12.00, '/image/absolute1.jpg',
 'Nueva reinterpretación del universo de Batman en el sello Absolute de DC.', 10, 8),

('Actos Humanos', 'Han Kang', 42.00, 11.00, '/image/actoshumanos.jpg',
 'Novela sobre el levantamiento de Gwangju y sus consecuencias humanas.', 10, 3),

('Código Limpio', 'Robert Cecil Martin', 60.00, 16.00, '/image/codigolimpio.jpg',
 'Manual de buenas prácticas para escribir código de software mantenible.', 10, 9),

('Luz y Color', 'James Gurney', 65.00, 17.00, '/image/color.jpg',
 'Guía sobre el uso de la luz y el color aplicado a la ilustración.', 10, 13),

('Conecta con el Dinero', 'Brian Tracy', 40.00, 10.00, '/image/conecta.jpg',
 'Estrategias prácticas para mejorar la relación personal con las finanzas.', 10, 12),

('Dibujo: Cómo Crear Objetos y Entornos con Imaginación', 'Scott Robertson', 68.00, 18.00, '/image/crearobjetos.jpg',
 'Técnicas de dibujo conceptual para diseño de objetos y entornos.', 10, 13),

('Computación Cuántica: Circuitos y Algoritmos', 'Jean Pierre Deschamps', 70.00, 18.00, '/image/cuantica.jpg',
 'Introducción a los circuitos y algoritmos usados en computación cuántica.', 10, 9),

('Dune (Nueva edición)', 'Frank Herbert', 48.00, 13.00, '/image/dune.jpg',
 'Clásico de la ciencia ficción ambientado en el planeta desértico de Arrakis.', 10, 6),

('Frankenstein o el Moderno Prometeo', 'Mary Shelley', 50.00, 13.00, '/image/frankenstein2.jpg',
 'Edición de tapa dura de Valdemar del clásico de terror gótico.', 10, 7),
 
('Narrativa Completa, Vol. 1 (Gótica)', 'H. P. Lovecraft', 58.00, 15.00, '/image/lovecraft1.jpg',
 'Recopilación de relatos góticos y de terror cósmico de Lovecraft.', 10, 7),

('God of Malice (Legado de Dioses 1)', 'Rina Kent', 40.00, 11.00, '/image/godmalice.jpg',
 'Dark romance universitario, primer libro de la saga Legado de Dioses.', 10, 4),

('Henry Gray''s Anatomy: Surgical and Descriptive', 'Henry Gray', 90.00, 22.00, '/image/grayanatomy.jpg',
 'Texto clásico de referencia en anatomía humana quirúrgica y descriptiva.', 10, 11),

('La Guerra de los Mundos', 'H. G. Wells', 40.00, 10.00, '/image/guerramundos.jpg',
 'Clásico de ciencia ficción sobre una invasión marciana a la Tierra.', 10, 6),

('Guerra Mundial Z: Una Historia Oral de la Guerra Zombi', 'Max Brooks', 42.00, 11.00, '/image/guerraz.jpg',
 'Relato oral de una guerra mundial contra una pandemia zombi.', 10, 7),

('It (Eso)', 'Stephen King', 55.00, 14.00, '/image/it.jpg',
 'Un grupo de amigos enfrenta a una entidad maligna que aterroriza su pueblo.', 10, 7),

('La Niebla', 'Stephen King', 38.00, 10.00, '/image/laniebla.jpg',
 'Una niebla sobrenatural envuelve un pueblo y trae consigo criaturas terroríficas.', 10, 7),

('Antología del Terror', 'H. P. Lovecraft', 44.00, 12.00, '/image/lovecraft2.jpg',
 'Selección de relatos clásicos de terror cósmico de Lovecraft.', 10, 7),

('Meditaciones', 'Marco Aurelio', 35.00, 9.00, '/image/meditaciones.jpg',
 'Reflexiones filosóficas estoicas del emperador romano Marco Aurelio.', 10, 3),

('Padre Rico Padre Pobre', 'Robert T. Kiyosaki', 38.00, 10.00, '/image/padre.jpg',
 'Comparación de mentalidades financieras a través de dos figuras paternas.', 10, 12),

('Spiderman: La Última Cacería de Kraven', 'Mike Zeck', 42.00, 11.00, '/image/spiderman1.jpg',
 'Clásico cómic donde Kraven el Cazador da caza a Spider-Man.', 10, 8),

('All-Star Superman: DC Compact Comics Edition', 'Grant Morrison', 40.00, 10.00, '/image/superman1.jpg',
 'Una de las historias más aclamadas de Superman, en edición compacta.', 10, 8),

('Figure Drawing: Design and Invention', 'Michael Hampton', 72.00, 19.00, '/image/desing.jpg',
 'Guía de dibujo anatómico enfocada en diseño e invención de figuras.', 10, 13),

('Diccionario de Símbolos', 'Juan-Eduardo Cirlot Laporta', 55.00, 14.00, '/image/diccionariosimbolos.jpg',
 'Obra de referencia sobre el significado simbólico de objetos, colores y figuras.', 10, 10);


SELECT l.Id, l.Titulo, l.Autor, c.Nombre AS Categoria, l.PrecioCompra, l.PrecioRenta
FROM Libros l
INNER JOIN Categorias c ON l.CategoriaId = c.Id
ORDER BY l.Id;


CREATE TABLE Usuarios (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Rol VARCHAR(20) NOT NULL DEFAULT 'Cliente',
    Password VARCHAR(255) NOT NULL DEFAULT ''
);

-- No se distribuyen cuentas ni hashes de contrasena de administradores.
-- Registra una cuenta desde la aplicacion y asigna el rol Admin localmente.
-- Consulta las instrucciones del README para preparar tu entorno de prueba.


CREATE TABLE Transacciones (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    NumeroRecibo VARCHAR(20) NOT NULL UNIQUE,
    LibroId INT NOT NULL,
    TipoOperacion ENUM('Compra', 'Renta') NOT NULL,
    MontoTotal DECIMAL(10, 2) NOT NULL,
    FechaTransaccion DATETIME NOT NULL,
    UsuarioId INT NULL,
    FechaDevolucionEsperada DATETIME NULL,
    EstadoDevolucion VARCHAR(20) DEFAULT 'N/A',
    FOREIGN KEY (LibroId) REFERENCES Libros(Id),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);


SELECT l.Id, l.Titulo, l.Autor, c.Nombre AS Categoria, l.Stock
FROM Libros l
INNER JOIN Categorias c ON l.CategoriaId = c.Id
ORDER BY l.Id;

SELECT * FROM Usuarios;
SELECT * FROM Categorias;



