# Reto: App consola C# + MongoDB + API (Código base defectuoso)

Este repositorio contiene un reto avanzado para estudiantes: una app consola en C# con conexión a MongoDB y una API minimal.
El código base incluye malas prácticas y bugs intencionales que los estudiantes deben identificar y corregir.

Contenido:
- src/RetoSeguridadConsole: código fuente (con errores intencionales)
- enunciado.md: enunciado completo listo para convertir a PDF
- docker-compose.yml: para levantar MongoDB localmente
- mongo-init/init.js: datos de ejemplo para poblar la DB

Instrucciones rápidas:
1. Levanta MongoDB: `docker-compose up -d`
2. En `src/RetoSeguridadConsole` restaura paquetes y ejecuta.
3. Revisa `enunciado.md` para tareas y rúbrica.



# Corrección de proyecto

1.- Añadido un archivo config.env con las variables de entorno del string de conexion de la base de datos y llave de Cryptography.

2.- Incluida la libreria Cryptography para asegurar datos en la base de datos y recuperarlas para el usuario transformadas

3.- Añadido a los servicios de Docker una imagen con DotNET instalado para instanciar la aplicacion REST y el motor de MongoDB.
