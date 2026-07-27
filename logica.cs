

using System.Diagnostics;

namespace validador_de_cpf
{
    class Cpf
    {
        public string cpfEnviado;

        public string Calculo_cpf(string cpfEntrada)

        {
            string cpfVerificado = cpfEntrada.Replace(".", "" )[0..9];
            int calc1 = 0;
            int i = 10; 
            foreach ( var indice in cpfVerificado)
            {
                calc1 += int.Parse(indice.ToString()) * i;
                i -= 1;

            }

            if (calc1 % 11 == 0 || calc1 % 11 == 1) 
            {
                cpfVerificado += "0";
                
            }

            else
            {

                cpfVerificado += (11 - (calc1 % 11)).ToString();
            }

            int calc2 = 0;
            i = 11; 

            foreach ( var indice in cpfVerificado)
            {
                calc2 += int.Parse(indice.ToString()) * i;
                i -= 1;
            }

            if (calc2 % 11 == 0 || calc2 % 11 == 1)
            {
                cpfVerificado += "0"; 
            }
            else
            {
                cpfVerificado += (11 - (calc2 % 11)).ToString(); 
            }


            
            if (cpfEntrada.Replace(".", "").Replace("-","") == cpfVerificado)
            {
                Console.WriteLine(cpfEnviado);
                return "CPF valído"; 
            }
            else
            {
                Console.WriteLine(cpfEnviado);
                return "CPF invalído";
            }
        }
    }
}
