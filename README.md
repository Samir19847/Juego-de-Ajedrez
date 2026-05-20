# Juego de Estrategia en Tablero - Pensamiento Computacional

Este proyecto consiste en un **juego de estrategia por turnos en consola**  en C# como parte del curso de Pensamiento Computacional de la Facultad de Ingeniería de la Universidad Rafael Landívar. El sistema aplica conceptos de Programación Orientada a Objetos (POO), estructuras de datos y validación de lógicas.

---

## Características del Proyecto

* **Acceso Seguro (Login):** Módulo que valida una contraseña predefinida, y la oculta con asteriscos en tiempo de real.
* **Interfaz en Consola:** Menú que permite iniciar la partida, consultar las reglas  y visualizar el récord del sistema.
* **Motor de Juego:** Matriz que muestra el estado del tablero en cada turno, coordinando las piezas por jugador: 1 Rey, 2 Torres y 4 Soldados.
* **Sistema de Movimiento y Ataque:** Movimientos validados por cada pieza (el Rey se mueve un paso, la Torre en línea recta sin saltar piezas, y el Soldado avanza hacia adelante o ataca en diagonal).
* **Cálculo de Puntajes:** El sistema asigna 10 puntos por cada soldado o torre eliminada, y 60 puntos por capturar al rey rival.
* **Récords:** Se registra en la memoria los 3 puntaje más altos obtenidos.

---

## Requisitos Implementados

El código fuente demuestra la aplicación de:
* **Ciclos e Iteraciones:** `for`, `while` y `do-while` para el control de menús, turnos y movimientos en la matriz.
* **Estructuras Condicionales:** `if` anidados y encadenados para la validación de límites, propiedad de las piezas e interacciones entre ellas.
* **Programación Orientada a Objetos (POO):** Programación por partes que dividide el sistema en clases clave: `Jugador`, `Tablero`, y las clases herederas basadas en la clase abstracta `Pieza`.

---

## Estructura del Código

El proyecto no se encuentra en un solo bloque de código, sino que se consolida bajo la siguiente estructura:

* **`Menu Principal`:** Controla todo el flujo del proyecto (Login, Incio de partida y Visualizacióp de los Puntajes).
* **`Tablero`:** Gestiona de la matriz, imprime el tablero en la consola y procesa la lógica del juego.
* **`Jugador`:** El que encapsula los datos del usuario y protege el puntaje (`private set`).
* **`Pieza` (Clase Abstracta):** Molde base para el movimiento de las demás piezas.
    * `Rey`: Implementa movimiento de 1 casilla a cualquier lado.
    * `Torre`: Implementa el movimiento lineal sin saltos en el tablero.
    * `Soldado`: Implementa avance solo hacia el frente y ataque diagonal.

---

## Integrantes del Grupo
* *Isaac Gerber Antonio Ramírez Rodríguez*
* *Allan Daniel Ramirez Cajas*
* *Emanuel Isaac Ramírez Rodríguez*

