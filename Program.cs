using System;
using System.Collections.Generic;

Tela tela = new Tela();
EquipamentoCRUD equipamentoCRUD = new EquipamentoCRUD(tela);
TecnicoCRUD tecnicoCRUD = new TecnicoCRUD(tela);

string opcao;
List<string> opcoes = new List<string>();
opcoes.Add("1 - Equipamentos.........: ");
opcoes.Add("2 - Planos de Manutenção.: ");
opcoes.Add("3 - Ordens de Serviço....: ");
opcoes.Add("4 - Técnicos.............: ");
opcoes.Add("5 - Relatórios...........: ");
opcoes.Add("0 - Sair.................: ");

while (true)
{
    
    tela.PrepararTela("Sistema de Manutenção de Equipamentos");
    opcao = tela.MostrarMenu(opcoes, 2, 2);

    if (opcao == "0") break;
    else if (opcao == "1")
    {
        List<string> menuEquip = new List<string>();
        menuEquip.Add("1 - Cadastrar/Consultar Equipamentos....: ");
        menuEquip.Add("2 - Garantia de Equipamentos............: ");
        menuEquip.Add("3 - Voltar ao Menu Principal............: ");

        tela.PrepararTela("Menu De Equipamentos");
        string escolha = tela.MostrarMenu(menuEquip, 2, 2);

        if (escolha == "1") equipamentoCRUD.ExecutarCRUD();
        else if (escolha == "2"){
            
        }
    }
    else if (opcao == "2")
    {
        
        opcoes.Add("1 - Criar Plano de Manuteção......: ");
        opcoes.Add("2 - Consultar Plano de Manutenção.: ");
        opcoes.Add("3 - Editar Planos de Manutenção...: ");
        opcoes.Add("4 - Voltar ao Menu Principal......: ");
    }
    else if (opcao == "3")
    {
        opcoes.Add("1 - Abrir Nova OS............: ");
        opcoes.Add("2 - Consultar OS.............: ");
        opcoes.Add("3 - Concluir/Cancelar OS.....: ");
        opcoes.Add("4 - Voltar ao Menu Principal.: ");
    }
    else if (opcao == "4")
    {
        List<string> menuTEC = new List<string>();
        menuTEC.Add("1 - Cadastrar Novo Técnico......: ");
        menuTEC.Add("2 - Consultar Técnicos..........: ");
        menuTEC.Add("3 - Atualizar Status do Técnico.: ");
        menuTEC.Add("4 - Voltar ao Menu Principal....: ");
        tela.PrepararTela("Menu de Técnicos");
        string escolha = tela.MostrarMenu(menuTEC, 2, 2);
        if (escolha == "1") tecnicoCRUD.ExecutarCRUD();
        else if (escolha == "2")
        {
            
        }
        
    }
    else if (opcao == "5")
    {
        opcoes.Add("1 - ");
        opcoes.Add("2 - ");
        opcoes.Add("3 - ");
        opcoes.Add("4 - Voltar ao Menu Principal....: ");
    }
    else
    {
        tela.MostrarMensagem("Opção inválida. Pressione uma tecla para continuar...");
        Console.ReadKey();
    }
}