public class TecnicoCRUD
{

    public List<Tecnico> tecnicos;
    public Tecnico tecnico;
    public int posicao;
    private Tela tela;
    private List<string> dados;
    private int coluna, linha, largura;
    private int larguraDados, colunaDados, linhaDados;

    public TecnicoCRUD(Tela tela)
    {
        this.tecnicos = new List<Tecnico>();
        this.tecnico = new Tecnico();
        this.posicao = -1;

        this.dados = new List<string>();
        this.dados.Add("Matrícula...........:  ");
        this.dados.Add("Nome................:  ");
        this.dados.Add("Especialidade.......:  ");
        this.dados.Add("Valor da hora.......:  ");
        this.dados.Add("Status..............:  ");

        this.tela = tela;
        this.coluna = 15;
        this.linha = 5;
        this.largura = 50;

        this.larguraDados = this.largura - dados[0].Length - 2;
        this.colunaDados = this.coluna + dados[0].Length + 1;
        this.linha = this.linha + 2;

        this.tecnicos.Add(new Tecnico ("001","Joazinho", "Eletronica","Ativo","250"));
   
    }

    public void ExecutarCRUD()
    {
        string resp;
        this.tela.MontarJanela("Cadastrar/Consultar Técnico", this.dados, this.coluna, this.linha, this.largura);
        this.EntrarDados(1);
        bool achou = this.ProcurarMatricula();
        if (!achou)
        {
            resp = this.tela.Perguntar("Matrícula não encontrada, deseja cadastrar? (S/N) : ");
            if (resp.ToLower() == "s")
            {
                this.tela.MontarJanela("Cadastro de Técnico", this.dados, this.coluna, this.linha, this.largura);
                this.EntrarDados(0);
                resp = this.tela.Perguntar("Confirma cadastro? (S/N) : ");
                if (resp.ToLower() == "s")
                {
                    this.tecnicos.Add(new Tecnico(this.tecnico.matricula, this.tecnico.tecnome, this.tecnico.especialidade, this.tecnico.tecstatus, this.tecnico.ValorHora));
                }
            }
        }
        else
        {
            this.MostrarDados();
            resp = this.tela.Perguntar("Deseja alterar, excluir ou voltar? (A/E/V) : ");
            if(resp.ToLower()== "s")
            {
                this.tela.MontarJanela("Alteração de tecnico", this.dados, this.coluna, this.linha + this.dados.Count - 9, this.largura);
                this.tela.MostrarMensagem("Informe os novos dados");
                this.EntrarDados(3, true);
                resp = this.tela.Perguntar("Confirmar alteração? (S/N) : ");
                if (resp.ToLower() == "s")
                {
                    this.tecnicos[this.posicao].tecnome = this.tecnico.tecnome;
                }

            }
        }

    }
    public void EntrarDados(int qual, bool alteracao = false)
    {


        if (qual == 1)
        {
            Console.SetCursorPosition(this.colunaDados, this.linhaDados);
            this.tecnico.matricula = Console.ReadLine();

        }
        else
        {
            int deslocamentoLinha = alteracao ? this.dados.Count + 2 : 0;
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 1);
            this.tecnico.tecnome = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 2);
            this.tecnico.especialidade = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 3);
            this.tecnico.tecstatus = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 4);
            this.tecnico.ValorHora = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 5);
        }

    }

    public bool ProcurarMatricula()
    {
        bool encontrei = false;
        for (int i = 0; i < this.tecnicos.Count; i++)
        {
            if (this.tecnico.matricula == this.tecnicos[i].matricula)
            {
                encontrei = true;
                this.posicao = i;
                break;
            }

        }
        return encontrei;
    } 

    public void MostrarDados()
    {
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 1, this.tecnicos[this.posicao].matricula);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 2, this.tecnicos[this.posicao].tecnome);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 3, this.tecnicos[this.posicao].especialidade);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 4, this.tecnicos[this.posicao].tecstatus);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 5, this.tecnicos[this.posicao].ValorHora);
    }












}