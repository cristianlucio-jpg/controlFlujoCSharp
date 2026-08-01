Proyecto: controlFlujoCSharp

Descripción
Este proyecto contiene ejercicios en C# que aplican estructuras de control de flujo.

Objetivos
- Aplicar condicionales simples, compuestos y múltiples.
- Manejar estructura de control de flujo iterativa (for).
- Modelar situaciones reales con clases y objetos.

## Pilares aplicados
- **Encapsulación:** La clase `medicion` organiza y protege los datos climáticos mediante propiedades.  
- **Abstracción:** Se modela el concepto de una medición climática como entidad del mundo real.  
- **Polimorfismo:** Métodos que permiten generar diferentes reportes y cálculos sobre las mediciones.  
- **Responsabilidad Única (SRP):** Cada clase cumple una función específica (`medicion` almacena datos, `Programa` gestiona la ejecución).  

## Conversiones
- **Implícitas:** Uso de `DateTime.Parse` para transformar cadenas en fechas.  
- **Explícitas:** Uso de `double.Parse` para convertir entradas de usuario en valores numéricos.  

## Principios aplicados
- **SOLID:**  
- **SRP (Responsabilidad Única):** La clase `medicion` se encarga únicamente de almacenar datos climáticos, mientras que `programa` gestiona la ejecución y los reportes.  
- **OCP (Abierto/Cerrado):** El sistema puede extenderse fácilmente añadiendo nuevas métricas o reportes sin modificar el código existente.  
- **LSP (Sustitución de Liskov):** Si se crean nuevas clases derivadas de `medicion` (por ejemplo, `medicionAvanzada`), pueden sustituir a la clase base sin alterar el comportamiento esperado.  
- **ISP (Segregación de Interfaces):** Aunque el ejercicio es sencillo, se mantiene la idea de separar responsabilidades en clases específicas, evitando dependencias innecesarias.  
- **DIP (Inversión de Dependencias):** El programa depende de la abstracción de la clase `medicion` y no de implementaciones rígidas, lo que permite mayor flexibilidad en la evolución del sistema.  

- **KISS:** Código simple y directo, fácil de entender.  
- **YAGNI:** Solo se implementan los atributos necesarios para el ejercicio, evitando complejidad innecesaria.  
  
Contenido del proyecto
Ejercicio | Clase/Archivo | Descripción
Clima | medicion.cs, programa.cs | Registro de mediciones climáticas y estadísticas.

Estructura del proyecto
```text
controlFlujoCSharp/
├── src/
│   ├── ejercicio01Clima/
├── .gitignore
├── LICENSE
├── README.md
└── ejercicio01Clima.csproj

# Ejemplo de ejecución
Ingrese la cantidad de mediciones: 1
Fecha (dd/MM/yyyy): 30/07/2026
Hora (HH:mm): 8:37
Temperatura (°C): 23
Fuerza del viento(Km/h): 10
Dirección del viento(grados): 135    

Cantidad de mediciones: 1
Promedio de temperatura: 23,00°

Reportes de viento:
FechaHora: 30/07/2026 8:37:00, Fuerza: 10, Dirección: 135°

Autor
Cristian Alexis Lucio Narváez
Proyecto académico y portafolio profesional en C#.
