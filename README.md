# FitLab.Ordenes — Repo starter P1 (Prog III)

> **Este repositorio es el punto de partida para la Práctica 1.**  
> Contiene código con problemas de diseño intencionales. Tu trabajo es mejorarlos.

## El problema

La clase `OrdenServicio` funciona correctamente — los tests pasan.  
Sin embargo, viola el principio **SRP (Single Responsibility Principle)**  
porque mezcla varias responsabilidades en un solo lugar.

Tu tarea es refactorizarla sin romper los tests.

## Instrucciones

1. Haz **fork** de este repositorio a tu cuenta.
2. Clona tu fork: `git clone <url-de-tu-fork>`
3. Crea una rama: `git checkout -b feature/refactor-srp`
4. Verifica que los tests pasan: `dotnet test`
5. Lee `OrdenServicio.cs` e identifica las responsabilidades mezcladas.
6. Refactoriza. Después de cada cambio: `dotnet test`.
7. Commits atómicos (mínimo 5) con [conventional commits](https://www.conventionalcommits.org/).
8. Abre un Pull Request hacia el `main` de **este repositorio** (no el tuyo).
9. Escribe la descripción del PR (What / Why / How tested).
10. Envía el link al PR por el canal general de Teams.

## Correr los tests

```bash
cd FitLab.Ordenes.sln
dotnet test
```

## Reglas

- IA permitida con declaración (`[ai-assisted]` en el commit).
- El código que entregues debe ser explicable por ti (defensa oral aleatoria).
- Los tests deben seguir pasando. Si están en rojo, el refactor no está completo.
