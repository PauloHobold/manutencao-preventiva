using System.Data;
public class Equipamento
{
    public string codigo;
    public string descricao;
    public string categoria;
    public string localizacao;
    public string dataAquisicao;
    public string status;
    public string fabricante;
    public string modelo;
    public string NumSerie;

    public Equipamento(string cod, string desc, string cate, string loc, string aquisi, string stat, string fabr, string mod, string nSeri)
    {
        codigo = cod;
        descricao = desc;
        categoria = cate;
        localizacao = loc;
        dataAquisicao = aquisi;
        status = stat;
        fabricante = fabr;
        modelo = mod;
        NumSerie = nSeri;
    }
    public Equipamento()
    {
        this.codigo = "";
        this.descricao = "";
        this.categoria = "";
        this.localizacao = "";
        this.dataAquisicao = "";
        this.status = "";
        this.fabricante = "";
        this.modelo = "";
        this.NumSerie = "";
    }
    public void ImprimirDados()
    {
        Console.WriteLine("Dados do Equipamento:");
        Console.WriteLine($"Código            : {codigo}");
        Console.WriteLine($"Descrição         : {descricao}");
        Console.WriteLine($"Categoria         : {categoria}");
        Console.WriteLine($"Localização       : {localizacao}");
        Console.WriteLine($"Data de Aquisição : {dataAquisicao}");
        Console.WriteLine($"Status            : {status}");
        Console.WriteLine($"Fabricante        : {fabricante}");
        Console.WriteLine($"Modelo            : {modelo}");
        Console.WriteLine($"Número de Serie   : {NumSerie}");
    }
}