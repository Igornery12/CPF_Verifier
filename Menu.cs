using System;
using System.Runtime.InteropServices;
using validador_de_cpf;

namespace CPF_Verifier;

public class Menu
{
    public static void ShowMenu()
    {
        Console.WriteLine("Olá Seja Bem Vindo");
        Console.WriteLine("------------------");
        Console.WriteLine("1- Validar CPF");
        Console.WriteLine("2- Validar CNPJ");
        Console.WriteLine("selecione uma opção: ");
        int option = int.Parse(Console.ReadLine());

        switch (option)
        {
            case 1:
                Console.Clear();
                Console.Write("Digite O CPF: ");
                string cpfEnvio = Console.ReadLine();
                Cpf.ReceberCpf(cpfEnvio);
                break;

            case 2: 
                Console.Clear();
                Console.Write("Digite O CNPJ: ");
                string cnpjEnvio = Console.ReadLine();
                Cnpj.ReceberCnpj(cnpjEnvio);
                break;

            default:
                Console.Clear();
                System.Console.WriteLine("Digite uma opçao válida");
                ShowMenu();
                break;

        }

    }
}

