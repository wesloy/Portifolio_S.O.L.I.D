public abstract class Veiculo
{
    private readonly string modelo;

    // Um único campo, na base: as subclasses leem o modelo
    // pela propriedade protegida, sem redeclarar o campo.
    protected string Modelo => modelo;

    public Veiculo(string modelo)
    {
        this.modelo = modelo;
    }

    public virtual void Movimentar()
    {
        Console.WriteLine(modelo + " está movimentando..");
    }

    public virtual void Estacionar()
    {
        Console.WriteLine(modelo + " está estacionado(a)..");
    }

}
