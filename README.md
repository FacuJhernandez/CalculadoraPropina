# CalculadoraPropinas

Calcula la propina de una cuenta según el porcentaje elegido y el total a pagar, y lo muestra en una tabla por consola.

## Requisitos

- SDK de .NET 10

## Cómo ejecutarlo

Desde una terminal:

```bash
git clone https://github.com/FacuJhernandez/CalculadoraPropinas.git
cd CalculadoraPropinas
dotnet run --project PropinasApp
```

## Estructura

- `PropinasCore`: contiene la lógica de negocio que realiza los cálculos.
- `PropinasApp`: contiene el código que muestra la información por consola.

Los proyectos están separados para que, si en el futuro se quiere mostrar la información de otra forma (por ejemplo, en una página web), ese cambio no afecte las reglas de negocio.