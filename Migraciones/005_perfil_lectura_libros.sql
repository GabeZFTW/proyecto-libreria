-- Ejecutar sobre LibreriaDb existente. Conserva todos los libros, usuarios y transacciones.
-- Agrega perfiles de lectura y pistas sin spoilers para el Asistente Conversacional y Cita a Ciegas.

CREATE TABLE IF NOT EXISTS PerfilLecturaLibros (
    LibroId INT NOT NULL PRIMARY KEY,
    EstadoAnimo VARCHAR(40) NOT NULL,
    Ritmo VARCHAR(20) NOT NULL,
    Extension VARCHAR(20) NOT NULL,
    PaginasAprox INT NOT NULL DEFAULT 250,
    Pista1 VARCHAR(160) NOT NULL,
    Pista2 VARCHAR(160) NOT NULL,
    Pista3 VARCHAR(160) NOT NULL,
    CONSTRAINT FK_PerfilLecturaLibros_Libros FOREIGN KEY (LibroId) REFERENCES Libros(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aventura', 'agil', 'media', 260,
       'Una carta inesperada cambia por completo la vida cotidiana de un joven.',
       'Amistad, magia cotidiana y un colegio lleno de pasadizos secretos.',
       'Ideal si quieres evadirte con un clásico moderno lleno de asombro.'
FROM Libros WHERE Titulo = 'Harry Potter y la Piedra Filosofal'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aventura', 'agil', 'media', 290,
       'Un misterio antiguo despierta en los pasillos de una escuela mágica.',
       'Combina aventura juvenil con pistas de investigación y suspenso ligero.',
       'Perfecto si disfrutas secuelas que profundizan un mundo fantástico.'
FROM Libros WHERE Titulo = 'Harry Potter y la Cámara Secreta'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'reflexion', 'inmersivo', 'larga', 470,
       'Varias generaciones de una familia en un pueblo mítico donde lo mágico es cotidiano.',
       'Prosa hipnótica sobre la memoria, el destino y la soledad.',
       'Una obra cumbre de la literatura latinoamericana para leer sin prisa.'
FROM Libros WHERE Titulo = 'Cien Años de Soledad'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'suspenso', 'equilibrado', 'media', 320,
       'Una sociedad vigilada en todo momento donde hasta pensar diferente es delito.',
       'Tensión psicológica, crítica política y frases que resuenan hoy.',
       'Ideal si buscas una novela provocadora que te deje reflexionando.'
FROM Libros WHERE Titulo = '1984'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aventura', 'equilibrado', 'media', 310,
       'Un protagonista amante de la tranquilidad es arrastrado a una expedición épica.',
       'Enigmas, bosques oscuros, compañeros inesperados y un tesoro custodiado.',
       'Puerta de entrada inolvidable a la fantasía épica clásica.'
FROM Libros WHERE Titulo = 'El Hobbit'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'emocional', 'equilibrado', 'media', 380,
       'Diálogos brillantes, ironía fina y primeras impresiones engañosas.',
       'Una protagonista independiente que desafía las convenciones de su época.',
       'Clásico romántico elegante, ágil y con gran sentido del humor.'
FROM Libros WHERE Titulo = 'Orgullo y Prejuicio'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'reflexion', 'inmersivo', 'larga', 900,
       'Un soñador incansable y su fiel escudero recorren caminos en busca de justicia.',
       'Humor, aventura y una profunda reflexión sobre los ideales y la realidad.',
       'La obra fundacional de la novela moderna en español.'
FROM Libros WHERE Titulo = 'Don Quijote de la Mancha'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'reflexion', 'agil', 'corta', 96,
       'Un piloto varado en el desierto conoce a un pequeño viajero de otro asteroide.',
       'Lectura breve, poética y llena de enseñanzas sobre la amistad y el sentido de la vida.',
       'Se lee en una tarde y se recuerda para siempre.'
FROM Libros WHERE Titulo = 'El Principito'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'suspenso', 'equilibrado', 'larga', 450,
       'Diarios, cartas y viajes hacia un castillo remoto envuelto en niebla.',
       'Atmósfera gótica inquietante que dio forma a todo un género del terror.',
       'Un clásico oscuro y absorbente de principio a fin.'
FROM Libros WHERE Titulo = 'Drácula'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'suspenso', 'equilibrado', 'media', 280,
       'La ambición científica cruza un límite que nadie se había atrevido a tocar.',
       'Más que terror: un drama conmovedor sobre la creación y el rechazo.',
       'Obra pionera que une terror gótico y ciencia ficción.'
FROM Libros WHERE Titulo LIKE 'Frankenstein%'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aventura', 'agil', 'media', 370,
       'Un torneo televisado donde el ingenio y las alianzas valen tanto como la fuerza.',
       'Capítulos cortos que enganchan desde las primeras páginas.',
       'Distopía trepidante con una protagonista decidida.'
FROM Libros WHERE Titulo = 'Los Juegos del Hambre'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'suspenso', 'agil', 'corta', 180,
       'Un crimen aparentemente imposible en el Londres victoriano.',
       'Deducciones brillantes y el primer encuentro de una dupla legendaria.',
       'Misterio clásico, rápido de leer y muy entretenido.'
FROM Libros WHERE Titulo = 'Sherlock Holmes: Estudio en Escarlata'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aprender', 'equilibrado', 'media', 300,
       'Hoja de ruta práctica para asumir un nuevo rol de liderazgo con éxito.',
       'Estrategias concretas para lograr victorias tempranas y evitar errores comunes.',
       'Referencia imprescindible en gestión y crecimiento profesional.'
FROM Libros WHERE Titulo = 'Los Primeros 90 Días'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aventura', 'agil', 'corta', 160,
       'Un héroe urbano reinventado sin privilegios, confiando solo en su ingenio y coraje.',
       'Acción visual intensa en formato cómic de ritmo vertiginoso.',
       'Lectura rápida ideal para fans de historias oscuras de superhéroes.'
FROM Libros WHERE Titulo = 'Absolute Batman: The Zoo'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'emocional', 'equilibrado', 'corta', 220,
       'Múltiples voces reconstruyen un episodio histórico con enorme sensibilidad humana.',
       'Escritura poética, intensa y profundamente conmovedora.',
       'De una autora premiada con el Nobel de Literatura.'
FROM Libros WHERE Titulo = 'Actos Humanos'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aprender', 'equilibrado', 'larga', 460,
       'Principios prácticos para transformar software difícil de mantener en código claro.',
       'Ejemplos reales de refactorización, nombres claros y funciones limpias.',
       'Un clásico esencial para todo desarrollador de software.'
FROM Libros WHERE Titulo = 'Código Limpio'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aprender', 'agil', 'corta', 224,
       'Descubre cómo interactúan la luz natural, las sombras y la atmósfera en una escena.',
       'Lleno de ejemplos visuales claros aplicables a ilustración tradicional y digital.',
       'Guía de cabecera para artistas visuales y diseñadores.'
FROM Libros WHERE Titulo = 'Luz y Color'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aprender', 'agil', 'corta', 200,
       'Hábitos prácticos para ordenar tus finanzas y replantear tu relación con el dinero.',
       'Lenguaje directo, motivador y fácil de aplicar desde el primer capítulo.',
       'Ideal si buscas una lectura ágil de educación financiera.'
FROM Libros WHERE Titulo = 'Conecta con el Dinero'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aprender', 'inmersivo', 'media', 208,
       'Perspectiva técnica y método estructurado para dibujar vehículos y escenarios desde cero.',
       'Enfoque profesional usado en concept art y diseño industrial.',
       'Perfecto para llevar tu dibujo imaginativo al siguiente nivel.'
FROM Libros WHERE Titulo = 'Dibujo: Cómo Crear Objetos y Entornos con Imaginación'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aprender', 'inmersivo', 'media', 340,
       'Introducción rigurosa a cúbits, puertas cuánticas y algoritmos de nueva generación.',
       'Combina base matemática clara con circuitos paso a paso.',
       'Ideal para mentes curiosas de informática e ingeniería.'
FROM Libros WHERE Titulo = 'Computación Cuántica: Circuitos y Algoritmos'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aventura', 'inmersivo', 'larga', 680,
       'Un planeta desértico alberga el recurso más codiciado de toda la galaxia.',
       'Intrigas políticas, ecología, profecías y construcción de mundo monumental.',
       'La gran epopeya de la ciencia ficción moderna.'
FROM Libros WHERE Titulo = 'Dune (Nueva edición)'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'suspenso', 'inmersivo', 'larga', 540,
       'Relatos atmosféricos donde lo desconocido acecha más allá de la razón humana.',
       'Terror cósmico, expediciones prohibidas y secretos ancestrales.',
       'Perfecto para leer de noche si prefieres miedo sugerido y envolvente.'
FROM Libros WHERE Titulo = 'Narrativa Completa, Vol. 1 (Gótica)'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'emocional', 'agil', 'media', 400,
       'Tensión intensa, secretos universitarios y personajes con carácter fuerte.',
       'Dark romance contemporáneo de ritmo rápido y giros emocionales.',
       'Ideal si buscas una lectura adictiva y dramática.'
FROM Libros WHERE Titulo = 'God of Malice (Legado de Dioses 1)'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aprender', 'inmersivo', 'larga', 1100,
       'El tratado clásico de referencia sobre la anatomía descriptiva del cuerpo humano.',
       'Ilustraciones detalladas y rigor médico atemporal.',
       'Indispensable para estudiantes de medicina y ciencias de la salud.'
FROM Libros WHERE Titulo = 'Henry Gray''s Anatomy: Surgical and Descriptive'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aventura', 'agil', 'corta', 210,
       'Cilindros caídos del cielo desatan una carrera por la supervivencia en la Tierra.',
       'Ritmo directo y escenas icónicas que inspiraron décadas de cine y literatura.',
       'Clásico breve de ciencia ficción que se devora rápido.'
FROM Libros WHERE Titulo = 'La Guerra de los Mundos'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'suspenso', 'agil', 'media', 350,
       'Testimonios alrededor del planeta reconstruyen cómo la humanidad resistió una crisis global.',
       'Formato de entrevistas realistas que se lee como un documental atrapante.',
       'Terror moderno con enfoque geopolítico y humano.'
FROM Libros WHERE Titulo = 'Guerra Mundial Z: Una Historia Oral de la Guerra Zombi'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'suspenso', 'inmersivo', 'larga', 1150,
       'Un grupo de amigos enfrenta una amenaza ancestral en un pueblo aparentemente tranquilo.',
       'Mezcla terror inolvidable con una historia profunda sobre la infancia y la amistad.',
       'Para quienes buscan sumergirse en un gran clásico del terror moderno.'
FROM Libros WHERE Titulo = 'It (Eso)'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'suspenso', 'agil', 'corta', 190,
       'Una niebla espesa atrapa a varios vecinos dentro de un supermercado tras una tormenta.',
       'Tensión claustrofóbica, dilemas humanos y peligro acechando afuera.',
       'Terror breve y directo, perfecto para leer en un fin de semana.'
FROM Libros WHERE Titulo = 'La Niebla'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'suspenso', 'equilibrado', 'media', 300,
       'Selección curada de relatos inquietantes donde el misterio roza lo sobrenatural.',
       'Ideal para leer historia por historia en sesiones cortas.',
       'Excelente puerta de entrada al terror cósmico clásico.'
FROM Libros WHERE Titulo = 'Antología del Terror'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'reflexion', 'agil', 'corta', 180,
       'Cuaderno privado de reflexiones de un líder romano sobre calma, deber y resiliencia.',
       'Pensamientos breves que puedes abrir en cualquier página para encontrar claridad.',
       'Clásico del estoicismo sorprendentemente vigente hoy.'
FROM Libros WHERE Titulo = 'Meditaciones'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aprender', 'agil', 'corta', 210,
       'Dos visiones opuestas sobre el dinero, los activos y la libertad financiera.',
       'Explicación sencilla con anécdotas cotidianas accesibles para cualquier lector.',
       'Uno de los libros de finanzas personales más leídos del mundo.'
FROM Libros WHERE Titulo = 'Padre Rico Padre Pobre'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aventura', 'agil', 'corta', 160,
       'Un duelo psicológico y oscuro donde un cazador obsesivo lleva al límite a un héroe icónico.',
       'Uno de los cómics más aclamados por su intensidad dramática y arte clásico.',
       'Lectura breve pero intensa que deja huella.'
FROM Libros WHERE Titulo = 'Spiderman: La Última Cacería de Kraven'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aventura', 'agil', 'media', 300,
       'Una celebración luminosa, emotiva e imaginativa de un icono heroico ante su mayor reto.',
       'Cómic aclamado por unir aventura cósmica con gran calidez humana.',
       'Ideal si buscas una historia inspiradora y visualmente memorable.'
FROM Libros WHERE Titulo = 'All-Star Superman: DC Compact Comics Edition'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'aprender', 'equilibrado', 'media', 240,
       'Método claro para comprender la figura humana a partir de volúmenes simples y gesto.',
       'Muy valorado por estudiantes de ilustración, cómic y animación.',
       'Guía práctica para dibujar anatomía con seguridad e intención.'
FROM Libros WHERE Titulo = 'Figure Drawing: Design and Invention'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);

INSERT INTO PerfilLecturaLibros (LibroId, EstadoAnimo, Ritmo, Extension, PaginasAprox, Pista1, Pista2, Pista3)
SELECT Id, 'reflexion', 'equilibrado', 'larga', 520,
       'Explora el significado oculto de arquetipos, colores, mitos y figuras en la cultura.',
       'Obra de consulta fascinante para escritores, artistas y lectores curiosos.',
       'Cada entrada abre una puerta distinta al arte y la mitología.'
FROM Libros WHERE Titulo = 'Diccionario de Símbolos'
ON DUPLICATE KEY UPDATE EstadoAnimo=VALUES(EstadoAnimo), Ritmo=VALUES(Ritmo), Extension=VALUES(Extension), PaginasAprox=VALUES(PaginasAprox), Pista1=VALUES(Pista1), Pista2=VALUES(Pista2), Pista3=VALUES(Pista3);
