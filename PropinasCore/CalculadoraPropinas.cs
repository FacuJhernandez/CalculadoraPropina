namespace PropinasCore;

public  class CalculadoraPropinas
{
    
    public double CalcularPropina(double monto, int porcentaje)
    {
        return (monto * porcentaje) /100;
    }

     public double CalcularTotal(double monto, int porcentaje)
    {
        return monto + CalcularPropina(monto, porcentaje);
    }


}

