class Animal
{
    //Atributos 
    public string Nombre {get; set;}
    public int PuntosDeVida{get; set;}

    // Metodos
    // Metodo Constructor
    public Animal(string nombre, int vida)
    {
        Nombre = nombre;
        PuntosDeVida = vida;
    }

    // 'virtual' permite que lo hijos cambien este metodo 
    public virtual void Atacar()
    {
        Console.WriteLine($"{Nombre} ataca genericamente... PUM!");
    }

    public virtual void HacerSonido()
    {
        Console.WriteLine($"¡{Nombre} hace un ruido generico ...  !!");
    }

}


class Dragon : Animal
{
    // Atributos

    // Metodos
    // Metodo Constructor 
    public Dragon(string nombre) : base(nombre,100){} // Llama al metodo Constructor Padre

    // Sobreescribir = override
    public override void Atacar()
    {
        Console.WriteLine($"¡{Nombre} lanza una llama de Fuego ! 🔥");
    }

    public override void HacerSonido()
    {
        Console.WriteLine($"¡{Nombre} ruge !!");
    }
}

class Lobo : Animal
{
    //Atributos

    //Meotodos
    // Metodo Constructor
    public Lobo(string nombre) : base(nombre,50){}

    public override void Atacar()
    {
        Console.WriteLine($"{Nombre} muerde ferozmente ! ");
    }

    public override void HacerSonido()
    {
        Console.WriteLine($"{Nombre} aullar !! ");
    }
}