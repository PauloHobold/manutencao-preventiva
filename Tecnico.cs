public class Tecnico
{


    public string matricula;
    public string tecnome;
    public string especialidade;
    public string tecstatus;

    public string ValorHora;


    public Tecnico(string codg, string tecn, string espc, string tecst, string vhora)
    {
        matricula = codg;
        tecnome = tecn;
        especialidade = tecn;
        tecstatus = tecst;
        ValorHora = vhora;

    }

    public Tecnico()
    {
        this.matricula = "";
        this.tecnome = "";
        this.especialidade = "";
        this.tecstatus = "";
        this.ValorHora = "";
    }
    
    public void ImprimirDadosTec()
    {
        Console.WriteLine($"Dados dos Tecnico:");
        Console.WriteLine($"Matricula        :{matricula}");
        Console.WriteLine($"Nome             :{tecnome}");
        Console.WriteLine($"Especialidade    :{especialidade}");
        Console.WriteLine($"Status           :{tecstatus}");
        Console.WriteLine($"Valor da hora    :{ValorHora}");
        

    }

    


    
    






} 