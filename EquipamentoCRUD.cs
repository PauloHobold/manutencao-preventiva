public class EquipamentoCRUD
{
    public List<Equipamento> equipamentos;
    public Equipamento equipamento;
    public int posicao;
    private List<string> dados;
    private int coluna, linha, largura;
    private int larguraDados, colunaDados, linhaDados;
    private EquipamentoCRUD equipamentoCRUD;
    private Tela tela;

    public EquipamentoCRUD(Tela tela)
    {
        this.equipamentos = new List<Equipamento>();
        this.equipamento = new Equipamento();
        this.posicao = -1;

        this.dados = new List<string>();
        this.dados.Add("Código.............:  ");
        this.dados.Add("Descrição..........: ");
        this.dados.Add("Categoria..........: ");
        this.dados.Add("Localização........:  ");
        this.dados.Add("Data de Aquisição..: ");
        this.dados.Add("Status.............: ");
        this.dados.Add("Fabricante.........:  ");
        this.dados.Add("Modelo.............: ");
        this.dados.Add("Número de Serie....: ");

        this.tela = tela;
        this.coluna = 15;
        this.linha = 5;
        this.largura = 50;

        this.larguraDados = this.largura - dados[0].Length - 2;
        this.colunaDados = this.coluna + dados[0].Length + 1;
        this.linhaDados = this.linha + 2;

        this.equipamentos.Add(new Equipamento("001", "Impressora", "T.I.", "Setor de T.I.", "03.11.2025", "Operacional", "LG do Brasil", "XT113 - 11", "1112351656"));
    }

    public void ExecutarCRUD()
    {
        string resp;

        this.tela.MontarJanela("Cadastro/Consulta de Equipamentos", this.dados, this.coluna, this.linha, this.largura);
        this.EntrarDados(1);
        bool achou = this.ProcurarCodigo();
        if (!achou)
        {
            resp = this.tela.Perguntar("Código não encontrado, Deseja Cadastrar? (S/N) :");
            if (resp.ToLower() == "s")
            {
                this.tela.MontarJanela("Cadastro de Equipamento", this.dados, this.coluna, this.linha, this.largura);
                this.EntrarDados(0);
                resp = this.tela.Perguntar("Confirma cadastro? (S/N) : ");
                if (resp.ToLower() == "s")
                {
                    this.equipamentos.Add(new Equipamento(this.equipamento.codigo, this.equipamento.descricao, this.equipamento.categoria, this.equipamento.localizacao, this.equipamento.dataAquisicao, this.equipamento.status, this.equipamento.fabricante, this.equipamento.modelo, this.equipamento.NumSerie));
                }
            }
        }
        else
        {
            this.MostrarDados();
            resp = this.tela.Perguntar("Deseja alterar, excluir ou voltar? (A/E/V) : ");
            if(resp.ToLower() == "a")
            {
                this.tela.MontarJanela("Alteração de Equipamento", this.dados, this.coluna, this.linha + this.dados.Count - 9, this.largura);
                this.tela.MostrarMensagem("Informe os novos dados");
                this.EntrarDados(2, true);
                resp = this.tela.Perguntar("Confirma alteração? (S/N) : ");
                if (resp.ToLower() == "s")
                {
                    this.equipamentos[this.posicao].descricao = this.equipamento.descricao;
                    this.equipamentos[this.posicao].categoria = this.equipamento.categoria;
                    this.equipamentos[this.posicao].localizacao = this.equipamento.localizacao;
                    this.equipamentos[this.posicao].dataAquisicao = this.equipamento.dataAquisicao;
                    this.equipamentos[this.posicao].status = this.equipamento.status;
                    this.equipamentos[this.posicao].fabricante = this.equipamento.fabricante;
                    this.equipamentos[this.posicao].modelo = this.equipamento.modelo;
                    this.equipamentos[this.posicao].NumSerie = this.equipamento.NumSerie;
                }
            }
            else if (resp.ToLower() == "e")
            {
                resp = this.tela.Perguntar("Confirma exclusão? (S/N) : ");
                if (resp.ToLower() == "s")
                {
                    this.equipamentos.RemoveAt(this.posicao);
                }
            }
        }
    }

    public void EntrarDados(int qual, bool alteracao = false)
    {
        if (qual == 1)
        {
            Console.SetCursorPosition(this.colunaDados, this.linhaDados);
            this.equipamento.codigo = Console.ReadLine();
        }
        else
        {
            int deslocamentoLinha = alteracao ? this.dados.Count + 2 : 0;
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 1);
            this.equipamento.descricao = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 2);
            this.equipamento.categoria = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 3);
            this.equipamento.localizacao = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 4);
            this.equipamento.dataAquisicao = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 5);
            this.equipamento.status = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 6);
            this.equipamento.fabricante = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 7);
            this.equipamento.modelo = Console.ReadLine();
            Console.SetCursorPosition(this.colunaDados, this.linhaDados + deslocamentoLinha + 8);
            this.equipamento.NumSerie = Console.ReadLine();
        }
    }

    public bool ProcurarCodigo()
    {
        bool encontrei = false;
        for (int i = 0; i < this.equipamentos.Count; i++)
        {
            if (this.equipamento.codigo == this.equipamentos[i].codigo)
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
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 1, this.equipamentos[this.posicao].descricao);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 2, this.equipamentos[this.posicao].categoria);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 3, this.equipamentos[this.posicao].localizacao);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 4, this.equipamentos[this.posicao].dataAquisicao);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 5, this.equipamentos[this.posicao].status);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 6, this.equipamentos[this.posicao].fabricante);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 7, this.equipamentos[this.posicao].modelo);
        this.tela.MostrarMensagem(this.colunaDados, this.linhaDados + 8, this.equipamentos[this.posicao].NumSerie);

    }

}