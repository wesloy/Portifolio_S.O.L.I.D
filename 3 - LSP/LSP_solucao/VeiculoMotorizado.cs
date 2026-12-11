public abstract class VeiculoMotorizado : Veiculo
{
    public VeiculoMotorizado(string modelo) : base(modelo: modelo)
    {
    }

    public void Ligar()
    {
        Console.WriteLine(Modelo + " está ligado(a)..");
    }

    public virtual void Abastecer()
    {
        Console.WriteLine(Modelo + " está abastecido(a)..");
    }

    public virtual void Desligar()
    {
        Console.WriteLine(Modelo + " está desligado(a)..");
    }
}
