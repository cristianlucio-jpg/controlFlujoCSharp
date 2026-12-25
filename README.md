# Proyecto: controlFlujoCSharp

## Descripción
Este proyecto contiene ejercicios en C# que aplican **estructuras de control de flujo** y conceptos básicos de programación orientada a objetos.  
El ejercicio modela mediciones climáticas y genera reportes con estadísticas, aplicando condicionales, iteraciones y polimorfismo.

---

## Objetivos
- Aplicar condicionales simples, compuestos y múltiples.
- Manejar estructuras de control de flujo iterativas (`for`).
- Modelar situaciones reales con clases y objetos.
- Demostrar polimorfismo mediante clases derivadas y sobrescritura de métodos.

---

## Pilares aplicados
- **Encapsulación:** La clase `Medicion` organiza y protege los datos climáticos mediante propiedades.  
- **Abstracción:** Se modela el concepto de una medición climática como entidad del mundo real.  
- **Polimorfismo:** La clase `MedicionAvanzada` sobrescribe el método `GenerarReporte` para mostrar información extendida.  
- **Responsabilidad Única (SRP):** Cada clase cumple una función específica (`Medicion` almacena datos, `Programa` gestiona la ejecución, `MedicionAvanzada` extiende funcionalidad).  

---

## Conversiones
- **Implícitas:** Uso de `DateTime.Parse` para transformar cadenas en fechas.  
- **Explícitas:** Uso de `double.Parse` para convertir entradas de usuario en valores numéricos.  
- **Casting:** Conversión explícita de valores `double` a `int` para mostrar fuerza del viento en formato entero.

---

## Principios aplicados
- **SRP (Responsabilidad Única):** La clase `Medicion` se encarga únicamente de almacenar datos climáticos, mientras que `Programa` gestiona la ejecución y los reportes.  
- **OCP (Abierto/Cerrado):** El sistema puede extenderse fácilmente añadiendo nuevas métricas o clases derivadas sin modificar el código existente.  
- **LSP (Sustitución de Liskov):** `MedicionAvanzada` puede sustituir a `Medicion` sin alterar el comportamiento esperado.  
- **KISS:** Código simple y directo, fácil de entender.  
- **YAGNI:** Solo se implementan los atributos necesarios para el ejercicio, evitando complejidad innecesaria.  

---

## Contenido del proyecto
| Ejercicio | Clase/Archivo | Descripción |
|-----------|---------------|-------------|
| Clima     | Medicion.cs, MedicionAvanzada.cs, Programa.cs | Registro de mediciones climáticas, validaciones y reportes con polimorfismo. |

---

## Tecnologías usadas
- C#
- .NET SDK
- Visual Studio / Visual Studio Code


## Estructura del proyecto
```text
controlFlujoCSharp/
├── src/
│   └── ejercicio01Clima/
│       ├── Medicion.cs
│       ├── MedicionAvanzada.cs
│       └── Programa.cs
├── .gitignore
├── LICENSE
├── README.md
└── ejercicio01Clima.csproj

Ingrese la cantidad de mediciones: 2
Fecha (dd/MM/yyyy): 30/07/2026
Hora (HH:mm): 8:37
Temperatura (°C): 23
Fuerza del viento (Km/h): 10
Dirección del viento (grados): 135
Temperatura dentro de rango normal.

Fecha (dd/MM/yyyy): 30/07/2026
Hora (HH:mm): 14:15
Temperatura (°C): 36
Fuerza del viento (Km/h): 12
Dirección del viento (grados): 90
Temperatura alta detectada.

Tiempo atmosférico: Soleado

Cantidad de mediciones: 2
Promedio de temperatura: 29,50°

Reportes de viento:
FechaHora: 30/07/2026 8:37:00, Temp: 23°C, Viento: 10 Km/h, Dirección: 135°
FechaHora: 30/07/2026 14:15:00, Temp: 36°C, Viento: 12 Km/h, Dirección: 90°, Clima: Soleado

Autor
Cristian Alexis Lucio Narváez
Proyecto académico y portafolio profesional en C#.
*Compilación de ejercicios prácticos de lógica; algunos parten de ejemplos o
enunciados estándar trabajados en clase.*
## Licencia
Este proyecto se distribuye bajo la licencia [MIT](LICENSE).

  


