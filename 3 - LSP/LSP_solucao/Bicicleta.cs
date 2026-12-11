public class Bicicleta : Veiculo
{
    public Bicicleta(string modelo) : base(modelo)
    {
    }

    public override void Movimentar()
    {
        Console.WriteLine(Modelo + " está pedalando..");
    }

    public override void Estacionar()
    {
        Console.WriteLine(Modelo + " está no tripé..");
    }
}
