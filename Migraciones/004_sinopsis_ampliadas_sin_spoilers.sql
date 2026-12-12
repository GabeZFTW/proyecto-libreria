-- LIBRERIA FANTASIAS - SINOPSIS AMPLIADAS SIN SPOILERS
-- Requiere MySQL y una copia de seguridad. No crea ni borra tablas.
-- Solo actualiza descripciones cortas (< 260 caracteres); respeta las ya redactadas por el equipo.
-- Revisar editorialmente los textos y las ediciones específicas antes de usar comercialmente.
START TRANSACTION;

-- Harry Potter y la Piedra Filosofal
UPDATE Libros SET Descripcion = 'Harry Potter ha crecido sintiéndose fuera de lugar, sin imaginar que su historia está ligada a un mundo donde la magia convive con la vida cotidiana. Al llegar a Hogwarts, descubre nuevas amistades, clases extraordinarias y preguntas sobre su pasado. Esta primera aventura combina misterio, humor y asombro con una invitación a descubrir qué significa encontrar un hogar y atreverse a ser uno mismo.' WHERE Titulo = 'Harry Potter y la Piedra Filosofal' AND Autor = 'J.K. Rowling' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Harry Potter y la Cámara Secreta
UPDATE Libros SET Descripcion = 'Un nuevo año escolar en Hogwarts debería significar reencuentros, hechizos y grandes descubrimientos. Sin embargo, rumores inquietantes y acontecimientos extraños comienzan a alterar la tranquilidad del castillo. Harry y sus amigos deberán observar más allá de las apariencias mientras conocen nuevas facetas del mundo mágico. Una historia de amistad, secretos antiguos y valentía, ideal para quienes disfrutan los misterios en escenarios fantásticos.' WHERE Titulo = 'Harry Potter y la Cámara Secreta' AND Autor = 'J.K. Rowling' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Cien Años de Soledad
UPDATE Libros SET Descripcion = 'En el imaginario pueblo de Macondo, la familia Buendía recorre generaciones marcadas por deseos, pasiones, recuerdos y acontecimientos que parecen desafiar las leyes de la realidad. Gabriel García Márquez combina lo cotidiano con lo maravilloso para construir un universo donde el tiempo y la memoria adquieren formas sorprendentes. Una experiencia literaria envolvente sobre la familia, la historia y las maneras en que los relatos sobreviven a quienes los protagonizan.' WHERE Titulo = 'Cien Años de Soledad' AND Autor = 'Gabriel García Márquez' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- 1984
UPDATE Libros SET Descripcion = 'En una sociedad dominada por la vigilancia, el lenguaje oficial y el control de la información, la vida privada parece un lujo imposible. Winston Smith vive entre reglas y consignas, pero conserva preguntas que no encajan con el mundo que lo rodea. George Orwell plantea una atmósfera inquietante y reflexiva sobre el poder, la verdad y la libertad de pensamiento, invitando a mirar críticamente la relación entre personas e instituciones.' WHERE Titulo = '1984' AND Autor = 'George Orwell' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- El Hobbit
UPDATE Libros SET Descripcion = 'Bilbo Bolsón disfruta la calma de su hogar y no parece el candidato ideal para una expedición. Todo cambia cuando recibe una propuesta que lo llevará más allá de las colinas conocidas, por caminos llenos de criaturas, acertijos y paisajes inesperados. J. R. R. Tolkien ofrece una aventura de fantasía con humor, amistad y descubrimiento personal, perfecta para explorar por primera vez la Tierra Media.' WHERE Titulo = 'El Hobbit' AND Autor = 'J.R.R. Tolkien' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Orgullo y Prejuicio
UPDATE Libros SET Descripcion = 'Entre bailes, conversaciones, reuniones familiares y normas sociales muy estrictas, Elizabeth Bennet observa con ironía el mundo que la rodea. Sus encuentros con el reservado señor Darcy ponen a prueba primeras impresiones y expectativas. Jane Austen retrata con ingenio las tensiones entre sentimientos, reputación, clase social y autonomía personal. Una novela elegante para quienes disfrutan diálogos agudos, personajes complejos y romances que evolucionan a través del entendimiento.' WHERE Titulo = 'Orgullo y Prejuicio' AND Autor = 'Jane Austen' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Don Quijote de la Mancha
UPDATE Libros SET Descripcion = 'Un lector apasionado por los libros de caballerías decide salir al mundo para vivir las aventuras que tanto admira, acompañado por el práctico Sancho Panza. En sus caminos se mezclan ideales, humor, encuentros memorables y preguntas sobre la diferencia entre realidad e imaginación. Miguel de Cervantes construye una obra rica en contrastes que invita a pensar sobre los sueños, las historias y el modo en que interpretamos lo que vemos.' WHERE Titulo = 'Don Quijote de la Mancha' AND Autor = 'Miguel de Cervantes' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- El Principito
UPDATE Libros SET Descripcion = 'Un pequeño viajero de otro planeta comparte encuentros y conversaciones que parecen sencillos, pero dejan preguntas sobre la amistad, el afecto y las prioridades de la vida. Antoine de Saint-Exupéry utiliza imágenes delicadas y un tono cercano para mirar el mundo adulto desde otra perspectiva. Un relato breve y poético que invita a prestar atención a los vínculos, a lo esencial y a aquello que a veces se olvida al crecer.' WHERE Titulo = 'El Principito' AND Autor = 'Antoine de Saint-Exupéry' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Drácula
UPDATE Libros SET Descripcion = 'Cartas, diarios y testimonios van construyendo una historia de inquietud y misterio alrededor de un enigmático conde y su presencia amenazante. Entre paisajes sombríos y ciudades modernas, Bram Stoker mezcla tensión gótica, supersticiones y el temor a lo desconocido. Esta novela clásica es una puerta de entrada al terror literario, con una atmósfera intensa y un juego constante entre las creencias antiguas y las certezas de la época.' WHERE Titulo = 'Drácula' AND Autor = 'Bram Stoker' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Frankenstein
UPDATE Libros SET Descripcion = 'Un joven científico lleva su curiosidad y su ambición hasta los límites de lo que considera posible. Su búsqueda abre preguntas difíciles sobre la responsabilidad, la soledad y la necesidad humana de ser aceptado. Mary Shelley combina una atmósfera gótica con reflexiones sobre la ciencia y las consecuencias de nuestras decisiones. Un clásico que se disfruta tanto por su tensión narrativa como por los dilemas éticos que plantea.' WHERE Titulo = 'Frankenstein' AND Autor = 'Mary Shelley' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Los Juegos del Hambre
UPDATE Libros SET Descripcion = 'En Panem, una sociedad profundamente desigual organiza un espectáculo anual que transforma la supervivencia en entretenimiento. Katniss Everdeen debe enfrentarse a un escenario donde las decisiones personales están condicionadas por un sistema implacable. Suzanne Collins presenta una novela de ritmo intenso sobre poder, desigualdad, solidaridad y resistencia, con una protagonista que busca conservar su humanidad en medio de situaciones extremas.' WHERE Titulo = 'Los Juegos del Hambre' AND Autor = 'Suzanne Collins' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Sherlock Holmes: Estudio en Escarlata
UPDATE Libros SET Descripcion = 'En el Londres victoriano, un médico conoce a un investigador de métodos poco habituales y extraordinaria capacidad de observación. Juntos se aproximan a un caso que exige conectar pistas aparentemente inconexas. Arthur Conan Doyle presenta el primer encuentro literario con Sherlock Holmes y John Watson, combinando intriga, deducción y una atmósfera urbana que invita a resolver el enigma junto con sus protagonistas.' WHERE Titulo = 'Sherlock Holmes: Estudio en Escarlata' AND Autor = 'Arthur Conan Doyle' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Los Primeros 90 Días
UPDATE Libros SET Descripcion = 'Asumir un nuevo puesto de responsabilidad implica aprender rápido, comprender a las personas y tomar decisiones con información incompleta. Michael D. Watkins presenta un marco práctico para organizar la transición profesional, reconocer prioridades y establecer relaciones de trabajo efectivas. Un libro dirigido a quienes cambian de rol o empiezan a liderar equipos y buscan transformar sus primeras semanas en una etapa de aprendizaje estructurado.' WHERE Titulo = 'Los Primeros 90 Días' AND Autor = 'Michael D. Watkins' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Absolute Batman: The Zoo
UPDATE Libros SET Descripcion = 'Esta obra forma parte de una reinterpretación del universo de Batman dentro de la línea Absolute de DC. Su propuesta invita a reencontrarse con elementos reconocibles del héroe desde una perspectiva distinta, visualmente intensa y orientada al conflicto. Una opción para lectores que disfrutan los cómics de superhéroes, las atmósferas oscuras y las nuevas lecturas de personajes clásicos, sin necesidad de conocer aquí los giros de la historia.' WHERE Titulo = 'Absolute Batman: The Zoo' AND Autor = 'Scott Snyder' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Actos Humanos
UPDATE Libros SET Descripcion = 'A partir de la violencia que marcó Gwangju, Han Kang construye una narración sensible sobre las personas que vivieron la represión y quienes intentan preservar su memoria. La novela explora el duelo, la dignidad, el silencio y los efectos que dejan los acontecimientos históricos en la vida cotidiana. Una lectura exigente y conmovedora, narrada con delicadeza y centrada en preguntas profundamente humanas.' WHERE Titulo = 'Actos Humanos' AND Autor = 'Han Kang' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Código Limpio
UPDATE Libros SET Descripcion = 'Escribir software que funcione es importante; escribirlo de manera clara y fácil de mantener también lo es. Robert C. Martin reúne principios, ejemplos y reflexiones sobre nombres, funciones, organización y hábitos de programación. Este libro invita a observar el código desde la perspectiva de quienes deberán leerlo y mejorarlo, y resulta útil para estudiantes y desarrolladores interesados en buenas prácticas de ingeniería.' WHERE Titulo = 'Código Limpio' AND Autor = 'Robert Cecil Martin' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Luz y Color
UPDATE Libros SET Descripcion = 'James Gurney explora cómo la luz transforma las superficies, los ambientes y la percepción del color. A través de explicaciones visuales y situaciones de observación, propone herramientas para comprender reflejos, temperatura de color, atmósfera y composición. Una guía útil para ilustradores, pintores y artistas digitales que desean enriquecer sus imágenes sin depender únicamente de la intuición al iluminar una escena.' WHERE Titulo = 'Luz y Color' AND Autor = 'James Gurney' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Conecta con el Dinero
UPDATE Libros SET Descripcion = 'Esta obra propone reflexionar sobre los hábitos, las decisiones y las ideas que influyen en la relación personal con el dinero. Mediante recomendaciones orientadas a la acción, invita a revisar objetivos económicos, formas de organización y actitudes frente a las oportunidades. Una lectura de desarrollo personal para quienes buscan pensar con más claridad sobre sus finanzas y construir una estrategia acorde con sus metas.' WHERE Titulo = 'Conecta con el Dinero' AND Autor = 'Brian Tracy' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Dibujo: Cómo Crear Objetos y Entornos con Imaginación
UPDATE Libros SET Descripcion = 'Diseñar objetos y escenarios convincentes exige comprender perspectiva, estructura y volumen. Scott Robertson presenta un enfoque técnico del dibujo aplicado a la creación visual, con herramientas para pasar de formas básicas a propuestas más elaboradas. Una referencia para estudiantes de diseño, concept artists e ilustradores que quieren ampliar sus recursos para representar ideas imaginadas con solidez y coherencia espacial.' WHERE Titulo = 'Dibujo: Cómo Crear Objetos y Entornos con Imaginación' AND Autor = 'Scott Robertson' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Computación Cuántica: Circuitos y Algoritmos
UPDATE Libros SET Descripcion = 'La computación cuántica utiliza principios físicos poco intuitivos para plantear nuevas formas de procesar información. Este libro ofrece una aproximación a conceptos, circuitos y algoritmos del campo, buscando conectar la teoría con su representación técnica. Está orientado a quienes desean explorar un área de la informática donde matemáticas, física y programación se encuentran, sin prometer soluciones mágicas a todos los problemas.' WHERE Titulo = 'Computación Cuántica: Circuitos y Algoritmos' AND Autor = 'Jean Pierre Deschamps' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Dune (Nueva edición)
UPDATE Libros SET Descripcion = 'En Arrakis, un planeta desértico de enorme valor estratégico, distintas fuerzas políticas, culturales y económicas compiten por el control de recursos esenciales. Frank Herbert construye un universo de ciencia ficción rico en tradiciones, paisajes y tensiones de poder, en el que los personajes deben aprender a interpretar un entorno hostil. Una lectura envolvente para quienes disfrutan mundos complejos, intriga y reflexiones sobre ecología y destino.' WHERE Titulo = 'Dune (Nueva edición)' AND Autor = 'Frank Herbert' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Frankenstein o el Moderno Prometeo
UPDATE Libros SET Descripcion = 'Esta edición del clásico de Mary Shelley invita a reencontrarse con una de las preguntas más inquietantes de la literatura: ¿qué responsabilidades nacen cuando alguien decide crear vida? A través de escenarios góticos y voces enfrentadas, la novela explora el conocimiento, el aislamiento y la empatía. Una obra fundamental que combina imaginación científica con un profundo interés por los límites de la condición humana.' WHERE Titulo = 'Frankenstein o el Moderno Prometeo' AND Autor = 'Mary Shelley' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Narrativa Completa, Vol. 1 (Gótica)
UPDATE Libros SET Descripcion = 'Este volumen permite recorrer distintas facetas de la narrativa de H. P. Lovecraft y sus atmósferas inquietantes. Sus relatos suelen situar a personajes curiosos ante documentos, espacios o acontecimientos que desafían lo que creían comprender. Una lectura para quienes disfrutan el misterio oscuro, la sugestión y la sensación de que el universo es mucho más extraño de lo que parece.' WHERE Titulo = 'Narrativa Completa, Vol. 1 (Gótica)' AND Autor = 'H. P. Lovecraft' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- God of Malice (Legado de Dioses 1)
UPDATE Libros SET Descripcion = 'En un entorno universitario atravesado por rivalidades, deseo y relaciones intensas, Rina Kent plantea un romance oscuro con personajes de motivaciones complejas. La historia explora tensiones emocionales y dinámicas de poder desde un tono provocador, pensado para lectores adultos del género dark romance. Es recomendable revisar las advertencias de contenido de la edición antes de elegirlo, ya que aborda temas sensibles.' WHERE Titulo = 'God of Malice (Legado de Dioses 1)' AND Autor = 'Rina Kent' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Henry Gray's Anatomy: Surgical and Descriptive
UPDATE Libros SET Descripcion = 'Una referencia clásica para el estudio de la anatomía humana, organizada alrededor de estructuras corporales y sus relaciones. Su enfoque descriptivo permite comprender la terminología anatómica y observar cómo se han presentado históricamente los conocimientos médicos. Puede resultar valiosa para estudiantes interesados en la historia de la anatomía, aunque debe complementarse con fuentes clínicas y científicas contemporáneas.' WHERE Titulo = 'Henry Gray''s Anatomy: Surgical and Descriptive' AND Autor = 'Henry Gray' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- La Guerra de los Mundos
UPDATE Libros SET Descripcion = 'Un acontecimiento extraordinario altera la vida cotidiana y enfrenta a la humanidad con la posibilidad de no ocupar el lugar central que imagina en el universo. H. G. Wells narra la incertidumbre y el desconcierto que acompañan una amenaza de origen extraterrestre. Un clásico de ciencia ficción que combina aventura y crítica social, invitando a preguntarse cómo reaccionamos ante lo desconocido.' WHERE Titulo = 'La Guerra de los Mundos' AND Autor = 'H. G. Wells' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Guerra Mundial Z: Una Historia Oral de la Guerra Zombi
UPDATE Libros SET Descripcion = 'A través de testimonios procedentes de distintos lugares del mundo, Max Brooks imagina cómo una crisis zombi podría transformar gobiernos, comunidades y vidas personales. El formato de historia oral permite escuchar múltiples puntos de vista y observar consecuencias sociales más allá del miedo inmediato. Una propuesta original para quienes buscan terror, ciencia ficción y un enfoque coral sobre la supervivencia.' WHERE Titulo = 'Guerra Mundial Z: Una Historia Oral de la Guerra Zombi' AND Autor = 'Max Brooks' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- It (Eso)
UPDATE Libros SET Descripcion = 'En una pequeña localidad, varios jóvenes descubren que ciertos temores parecen adquirir una presencia mucho más real de lo que nadie quisiera aceptar. Stephen King combina la inquietud sobrenatural con la amistad y el peso de los recuerdos, construyendo una atmósfera que mezcla lo cotidiano con lo inexplicable. Una novela extensa y envolvente para lectores que disfrutan personajes cercanos y terror psicológico.' WHERE Titulo = 'It (Eso)' AND Autor = 'Stephen King' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- La Niebla
UPDATE Libros SET Descripcion = 'Una niebla repentina envuelve un pueblo y convierte lo familiar en un territorio incierto. Un grupo de personas intenta entender lo que sucede mientras el miedo y la desconfianza comienzan a transformar sus relaciones. Stephen King utiliza una premisa sencilla para explorar cómo reaccionan las comunidades ante una amenaza desconocida. Un relato intenso, cargado de suspenso y preguntas sobre la conducta humana.' WHERE Titulo = 'La Niebla' AND Autor = 'Stephen King' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Antología del Terror
UPDATE Libros SET Descripcion = 'Esta selección de relatos de H. P. Lovecraft propone un recorrido por escenarios extraños, hallazgos perturbadores y misterios que parecen escapar a cualquier explicación cotidiana. El autor destaca por crear atmósferas en las que la curiosidad humana se encuentra con algo inmenso y difícil de comprender. Ideal para quienes quieren probar el terror cósmico en lecturas breves, sugerentes y llenas de inquietud.' WHERE Titulo = 'Antología del Terror' AND Autor = 'H. P. Lovecraft' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Meditaciones
UPDATE Libros SET Descripcion = 'Marco Aurelio reúne reflexiones personales sobre el carácter, la responsabilidad, la serenidad y la manera de afrontar situaciones fuera de nuestro control. Lejos de ser una narración, este texto invita a leer con calma y volver sobre ideas que siguen siendo relevantes para la vida diaria. Una puerta de entrada al estoicismo y al ejercicio de examinar las propias decisiones.' WHERE Titulo = 'Meditaciones' AND Autor = 'Marco Aurelio' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Padre Rico Padre Pobre
UPDATE Libros SET Descripcion = 'Robert T. Kiyosaki presenta dos perspectivas educativas sobre el dinero para discutir hábitos de ahorro, ingresos, activos y decisiones financieras. A través de ejemplos y comparaciones, busca cuestionar ideas habituales sobre trabajo y riqueza. Es una lectura introductoria de finanzas personales que puede servir como punto de partida para reflexionar, contrastando sus planteamientos con información financiera actual y otras fuentes.' WHERE Titulo = 'Padre Rico Padre Pobre' AND Autor = 'Robert T. Kiyosaki' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Spiderman: La Última Cacería de Kraven
UPDATE Libros SET Descripcion = 'Este cómic de Spider-Man se presenta como una historia de tono oscuro y psicológico en torno a la rivalidad entre el héroe y Kraven. Más allá de la acción, pone el foco en las ideas de identidad, orgullo y obsesión que suelen atravesar a los personajes del universo arácnido. Una propuesta para lectores que buscan una aventura de superhéroes con atmósfera intensa y peso emocional.' WHERE Titulo = 'Spiderman: La Última Cacería de Kraven' AND Autor = 'Mike Zeck' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- All-Star Superman: DC Compact Comics Edition
UPDATE Libros SET Descripcion = 'Grant Morrison propone una mirada luminosa y reflexiva al universo de Superman, acompañada por un fuerte sentido de aventura y maravilla. La obra recupera elementos clásicos del personaje para explorar qué representa para quienes lo rodean y para los lectores. Una lectura ideal tanto para aficionados al cómic como para quienes quieran acercarse a la esencia del héroe desde una narración emotiva.' WHERE Titulo = 'All-Star Superman: DC Compact Comics Edition' AND Autor = 'Grant Morrison' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Figure Drawing: Design and Invention
UPDATE Libros SET Descripcion = 'Michael Hampton aborda el dibujo de la figura humana desde la construcción de formas, los gestos y las relaciones anatómicas. Su propuesta busca que el artista comprenda cómo diseñar cuerpos convincentes, en lugar de limitarse a copiar contornos. Un recurso útil para ilustración, animación, diseño de personajes y estudio artístico, especialmente para quienes desean fortalecer estructura y movimiento.' WHERE Titulo = 'Figure Drawing: Design and Invention' AND Autor = 'Michael Hampton' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

-- Diccionario de Símbolos
UPDATE Libros SET Descripcion = 'Juan-Eduardo Cirlot propone una obra de consulta sobre el lenguaje simbólico que aparece en el arte, los relatos, las imágenes y las tradiciones culturales. Sus entradas permiten explorar asociaciones entre objetos, figuras, colores e ideas, y abrir nuevas preguntas sobre su interpretación. Una herramienta de referencia para lectores interesados en literatura, historia del arte, mitología y estudios culturales.' WHERE Titulo = 'Diccionario de Símbolos' AND Autor = 'Juan-Eduardo Cirlot Laporta' AND (Descripcion IS NULL OR CHAR_LENGTH(Descripcion) < 260);

COMMIT;
