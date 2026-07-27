using validador_de_cpf;

Cpf igor =  new Cpf();
Console.Write("Digite seu CPF: ");
igor.cpfEnviado = Console.ReadLine();
string resultado =  igor.Calculo_cpf(igor.cpfEnviado);
Console.WriteLine(resultado);
