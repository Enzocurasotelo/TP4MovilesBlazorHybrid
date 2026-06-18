# BlazorHybridTP4 - Trabajo Práctico 4

Este proyecto es una aplicación para celular y computadora hecha con **.NET MAUI** y **Blazor Hybrid**. La app se conecta a internet para usar una API de pruebas (JSONPlaceholder), que es la misma que usamos y probamos en el TP3 usando Postman.

---

## ¿Qué hace la aplicación?

* Usamos **.NET MAUI con Blazor Hybrid** para armar las pantallas de la app usando HTML y C#.
* Para el diseño visual usamos **Bootstrap**, logrando que los botones y tablas se acomoden bien a cualquier pantalla.
* Separamos el código que maneja los datos en un archivo aparte (`PostService.cs`). Así las páginas solo se encargan de mostrar la información y este servicio de buscarla en internet.

---

## Endpoints Consumidos (JSONPlaceholder)

Para conectarnos a internet usamos la herramienta `HttpClient` apuntando a la dirección segura: `https://jsonplaceholder.typicode.com/`. 

Hicimos pruebas con los 4 métodos que pidió el profesor:

1. **GET (Traer todo):** Entra a `/posts` para buscar las publicaciones y mostrarlas en una lista (Devuelve `200 OK`).
2. **GET por ID (Buscar una sola):** Entra a `/posts/1` para leer los datos de una publicación específica (Devuelve `200 OK`).
3. **POST (Crear):** Envía los datos que escribimos en el formulario hacia `/posts` para simular que guardamos una publicación nueva (Devuelve `201 Created`). Si dejamos campos vacíos, la app nos avisa y no nos deja enviar.
4. **PUT (Modificar):** Envía los datos editados a `/posts/1` para simular que cambiamos el título o el contenido (Devuelve `200 OK`).
5. **DELETE (Borrar):** Conéctandose a `/posts/1` simula que elimina la publicación del sistema (Devuelve `200 OK`).

---

## Las pantallas de la aplicación

Cambiamos el menú de la izquierda (`NavMenu.razor`) para poder entrar a estas secciones:

* **Inicio (`/`):** La pantalla principal que da la bienvenida al trabajo práctico.
* **Gestión Operativa (`/listado-publicaciones`):** Acá pusimos los botones para probar el GET, PUT y DELETE. Abajo hay un cuadro que te va mostrando en texto real qué nos responde la API cada vez que tocamos un botón.
* **Ingresar Publicación (`/nueva-publicacion`):** Es el formulario para probar el POST. Controla que el título y el contenido tengan un largo correcto antes de mandarlo.

---

## Red y Seguridad (HTTPS)

Como vimos en la investigación del TP3, la API usa sí o sí **HTTPS**. Esto significa que toda la información viaja encriptada (como metida dentro de un sobre cerrado). Si alguien intentara espiar nuestra conexión a internet, no podría leer ni cambiar los datos que enviamos o recibimos.

---

## ¿Cómo se usa?

1. Se abre con **Visual Studio** teniendo instalado el paquete de .NET MAUI.
2. Se le da al botón de arrancar usando el emulador o directamente en Windows.
3. Se necesita internet para que las funciones de los botones respondan con la API.