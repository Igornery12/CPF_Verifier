

using System.Diagnostics;
using System.Drawing;
using System.Dynamic;
using System.Xml;

namespace validador_de_cpf
{

    public class Cnpj
    {
        public static void ReceberCnpj(string cnpjEntrada)
        {
            CalculoCnpj(cnpjEntrada);
        }
        private static void CalculoCnpj(string cnpjEntrada)
        {
            cnpjEntrada = cnpjEntrada.ToUpper();
            cnpjEntrada = cnpjEntrada.Replace(".","").Replace("-","").Replace("/","");
            string cnpjverificado = cnpjEntrada[0..12];
            int peso ; 
            int digitoConvertido;
            while(cnpjverificado.Length < 14)
            {
                peso = 6;
                int digitoDeVerificacao = 0; 
                if (cnpjverificado.Length < 13)
                    {
                        peso = 5;
                    }
                
                foreach(var digito in cnpjverificado)

                {
                    if (char.IsLetter(digito))
                    {
                        digitoConvertido = (digito - 48)* peso;
                    }
                    else
                    {
                        digitoConvertido = int.Parse(digito.ToString()) * peso;  
                    }
                    digitoDeVerificacao += digitoConvertido;
                    peso -- ;
                    
                    if(peso < 2)
                    {
                        peso = 9;
                    }

                }   

                digitoDeVerificacao = digitoDeVerificacao % 11; 
                if(digitoDeVerificacao < 2)
                {
                    cnpjverificado += '0';
                }
                else
                {
                    cnpjverificado += (11 - digitoDeVerificacao).ToString();
                }
            }

            if(cnpjEntrada == cnpjverificado)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("CNPJ válido");
                Console.ResetColor();
            }
            
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("CNPJ Inválido");
                Console.ResetColor();
            }
            
        }

    }

    public class Cpf
    {
        public static void ReceberCpf(string cpfEntrada)
        {
            CalculoCpf(cpfEntrada);
        }
        private static void CalculoCpf(string cpfEntrada)
        {
            cpfEntrada = cpfEntrada.Replace("-","").Replace(".","");
            string CpfVerificado = cpfEntrada[0..9];
            int razao ;
            
            while(CpfVerificado.Length < 11)
                {
                    int digitoDeVerificacao = 0 ;

                    if(CpfVerificado.Length 
                    <= 9 )
                    {
                        razao = 10;
                    }
                    else
                    {
                        razao = 11;
                    }

                    foreach (var number in CpfVerificado)

                    {
                        digitoDeVerificacao += int.Parse(number.ToString()) * razao;
                        razao -- ;
                    }
                    
                    digitoDeVerificacao = digitoDeVerificacao % 11 ;
                    if(digitoDeVerificacao < 2)
                    {
                        CpfVerificado += '0';
                    }

                    else
                    {
                        CpfVerificado += (11- digitoDeVerificacao).ToString();
                    }
                }

            if(cpfEntrada == CpfVerificado)
            {
                Console.ForegroundColor = ConsoleColor.Green; 
                Console.WriteLine("CPf Válido");
                Console.ResetColor();
            }

            else
            {
                Console.ForegroundColor = ConsoleColor.Red; 
                Console.WriteLine("CPf Inválido");
                Console.ResetColor();
            }

            
        }  
    }
}