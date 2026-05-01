// See https://aka.ms/new-console-template for more information
Console.WriteLine("BIENVENIDO AL PROGRAMA PARA SABER QUIEN PUEDE NETRAR A LOS DATOS");
Atajos.Opcion("1)agregar Aministrador", "2)agregar Docente", "3)Agregar Estudiante");
switch (Atajos.Opcion())
{
    case 1:
        break;

    case 2:
        break;
    case 3:
        break;
    default:
        break;

}
class Usuario
{
    private string nombre;
    private int edad;
    public Usuario(string nombre,int edad)
    {
        this.nombre = nombre;
        this.edad = edad;
    }
    public string Nombre
    {
        get { return nombre; }
        set { if (value.Length > 3) nombre = value;
            else Console.WriteLine("el valor es invalido");
        }
    }
    public int Edad
    {    get { return edad; }
        set
        {
            if (value > 15) edad = value;
            else Console.WriteLine("el valor es invalido");
        }
    }
    public virtual void Acceso()
    {
        Console.WriteLine(
         nombre + " tiene acceso básico"
        );
    }
    
}
class Administrador : Usuario
{
    private string numero_de_colegiado;
public Administrador (string nombre,int edad, string numero_de_colegiado):base (nombre,edad
    )
    {
        this.numero_de_colegiado = numero_de_colegiado;
    }
    public string Numero_de_colegiado
    {
        get { return numero_de_colegiado; }
        set {
            if (value.Length > 3 || !string.IsNullOrEmpty(value)) numero_de_colegiado = value;
            else Console.WriteLine("el valor es invalido");
        }
    }

    public override void Acceso()
    {
        Console.WriteLine(
         Nombre + "de edad" + Edad + "con el colegiado" + Numero_de_colegiado +" tiene acceso total por ser de area administrativa"
        );
    }
}
class Docente : Administrador
{  public Docente (string nombre,int edad,string numero_de_colegiado):base (nombre,edad,numero_de_colegiado)
    {
        
    }
    public override void Acceso()
    {
        Console.WriteLine(
         Nombre +"de edad"+Edad+ "con el colegiado"+ Numero_de_colegiado+"tiene acceso limitado por ser maestro"
        );
    }
}
class Estudiante : Usuario
{
    private string carnet_estudiantil;
    public Estudiante (string nombre,int edad,string carnet_estudiantil):base (nombre,edad)
    {
        this.carnet_estudiantil = carnet_estudiantil;
    }
    public string Carnet_estudiantil
    {
        get { return carnet_estudiantil; }
        set {
            if (value.Length > 3) carnet_estudiantil = value;
            else Console.WriteLine("el valor es invalido");
        }
    }
    public override void Acceso()
    {
        Console.WriteLine(
         Nombre + "de edad" + Edad + "con el carnet estudiantil" + carnet_estudiantil + "no tiene acceso por ser estudiante"
        );
    }
}
class Atajos
{



    static public int Validar_Entero(string mensaje)
    {
        int valor = 0;
        bool esENtero = true;

        do
        {
            Console.WriteLine(mensaje);
           if (int.TryParse(Console.ReadLine(),out valor)&& valor >0)
            {
                esENtero = false; return valor; 
                    }


        } while (esENtero);

        return valor;
    }
    static public string Validar_string (string mensaje,string dato,int n)
    {
        string valor;   
        Console.WriteLine(mensaje);
        valor = Console.ReadLine();
        if(string.IsNullOrEmpty(valor)&& valor.Length>n)
        {
            Console.WriteLine("el valor no se puede guardar ya "+dato+"no es vaido"
        }

    }
    static public int Opcion (params string[]mensaje)
    {
        int opcion = 0;
        do
        {
            Console.Clear();
            if (mensaje != null && mensaje.Length > 0)
            {
                foreach (var m in mensaje)
                {
                    Console.WriteLine(m);
                }
            }
            opcion = Validar_Entero("esciba opcion");
        } while (opcion != 3);
        Console.WriteLine("saliendo del programa");
        return opcion;
    }

    static public Administrador admin()
    {
        string nombre; int edad;string numero_de_colegiado;  
    }
}