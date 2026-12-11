public class Carro : VeiculoMotorizado
{
    public Carro(string modelo) : base(modelo)
    {
    }

    public override void Abastecer()
    {
        Console.WriteLine(Modelo + " está abastecido com Etanol..");
    }
}
