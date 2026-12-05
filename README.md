# Proyecto final: Comb Sort

Solución para .NET 10 con una implementación propia del algoritmo, una aplicación de consola para benchmarking y una interfaz Windows Forms.

## Estructura

- \`src/CombSort.Core\`: Comb Sort genérico con dirección y contadores.
- \`src/CombSort.Console\`: pruebas de rendimiento con enteros aleatorios, ordenados e invertidos.
- \`src/CombSort.WinForms\`: interfaz para \`int\`, \`double\`, \`char\` y \`string\`.

## Ejecutar

Requiere el SDK .NET 10. Desde esta carpeta:

\`\`\`powershell
dotnet run --project src/CombSort.Console
dotnet run --project src/CombSort.Console -- 100000
dotnet run --project src/CombSort.WinForms
\`\`\`

La aplicación de escritorio requiere Windows. En Visual Studio abre \`CombSort.sln\` y selecciona \`CombSort.WinForms\` como proyecto de inicio para la demostración visual.

El benchmark usa la misma semilla para que los datos se puedan reproducir. El cronómetro rodea solamente \`CombSorter.Sort\`; la generación, ordenamiento de referencia y validación quedan fuera de esa medición. \`Array.Sort\` aparece únicamente como referencia de validación.

## Cómo leer las métricas

- **Comparaciones:** llamadas al comparador entre dos posiciones examinadas.
- **Intercambios:** pares de elementos que se permutaron.
- **Movimientos:** escrituras a posiciones del arreglo; cada intercambio cuenta dos.
- **Tiempo:** \`Stopwatch.Elapsed\` en milisegundos y ticks. Los ticks dependen de la frecuencia del temporizador del sistema.

## Diseño del algoritmo

Comb Sort mejora Bubble Sort comparando elementos separados por una brecha (*gap*). En cada pasada reduce esa brecha dividiéndola entre 1.3 (factor típico). Las brechas grandes mueven rápidamente los elementos que están muy lejos de su posición. Cuando \`gap\` llega a 1, se realizan pasadas adyacentes hasta completar una pasada sin intercambios.

Ejemplo ascendente \`[8, 3, 7, 4, 9, 2, 6, 1]\`:

\`\`\`text
gap inicial 8 → gap 6: compara i con i+6
gap 6 → 4: compara i con i+4
gap 4 → 3 → 2 → 1: reduce los desórdenes que quedan
gap 1: repite comparaciones adyacentes hasta una pasada sin cambios
resultado: [1, 2, 3, 4, 6, 7, 8, 9]
\`\`\`

Flujo: \`iniciar gap = n → reducir gap → comparar pares separados por gap → intercambiar si están fuera de orden → repetir mientras gap > 1 o la pasada haya intercambiado\`.

## Propiedades y complejidad

| Propiedad | Comb Sort |
|---|---|
| Estrategia | Iterativa, comparativa |
| Memoria auxiliar | O(1) |
| In-place | Sí: modifica el arreglo recibido |
| Estable | No: elementos iguales pueden cruzarse durante un salto |
| Mejor caso | Θ(n log n) comparaciones para datos ya ordenados: la implementación ejecuta Θ(log n) brechas y cada pasada compara Θ(n) pares |
| Caso promedio | No se conoce una cota Θ ajustada aceptada para la variante clásica; el mejor límite superior conocido es O(n²), aunque hay análisis experimentales que observan comportamiento cercano a n log n |
| Peor caso | O(n²), al quedar trabajo cuadrático en las pasadas de brecha 1 |

El factor de reducción cambia el comportamiento y las constantes. Una publicación técnica sobre Comb Sort resume el límite superior conocido para el promedio como O(n²) y señala que los resultados experimentales apuntan a un comportamiento promedio cercano a O(n log n): [Sahni y Kim, *Improving the performance of sorting algorithms on the Cell Broadband Engine*](https://www.cise.ufl.edu/~sahni/papers/spuSort.pdf). No presentes el promedio empírico como una cota Θ demostrada. Los resultados del benchmark miden esta implementación; no sustituyen el análisis matemático.

## Alcance y convenciones

El núcleo utiliza \`Comparer<T>.Default\` cuando no se pasa un comparador. La interfaz compara palabras sin distinguir mayúsculas/minúsculas (\`OrdinalIgnoreCase\`); \`char\` sigue el orden numérico de sus valores Unicode. Los decimales usan punto como separador al escribirlos, por ejemplo \`-3.25\`. Los elementos de texto se separan por coma, punto y coma, espacios o saltos de línea.

La consola enfoca el benchmark en enteros y tamaños prácticos hasta 50,000 por defecto. Puedes pasar tamaños mayores como argumentos. Comb Sort es cuadrático en el peor caso, así que evita tamaños masivos si el equipo se queda ocupado durante demasiado tiempo.
