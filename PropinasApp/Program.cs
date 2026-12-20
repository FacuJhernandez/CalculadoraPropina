
using Spectre.Console;
using PropinasCore;


CalculadoraPropinas calculadora = new CalculadoraPropinas();
var tabla = new Table();
double cuenta= 25000;
tabla.AddColumn("Monto");
tabla.AddColumn("Porcentaje Propina");
tabla.AddColumn("Propina");
tabla.AddColumn("Total a pagar");
tabla.AddRow(cuenta.ToString(),"10%", calculadora.CalcularPropina(cuenta,10).ToString(),calculadora.CalcularTotal(cuenta,calculadora.CalcularPropina(cuenta,10)).ToString());
tabla.AddRow(cuenta.ToString(),"15%", calculadora.CalcularPropina(cuenta,15).ToString(),calculadora.CalcularTotal(cuenta,calculadora.CalcularPropina(cuenta,15)).ToString());
tabla.AddRow(cuenta.ToString(),"20%", calculadora.CalcularPropina(cuenta,20).ToString(),calculadora.CalcularTotal(cuenta,calculadora.CalcularPropina(cuenta,20)).ToString());
AnsiConsole.Write(tabla);
