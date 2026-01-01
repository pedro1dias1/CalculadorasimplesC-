using System.ComponentModel.Design;

namespace Calculadorasimples;
public class program
{

    public static void Main()
    {


        Console.WriteLine("=======Calculadora simples=======");
        Console.WriteLine("Digite o primeiro número: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite o segundo número: ");
        double num2 = Convert.ToDouble(Console.ReadLine());


        Console.WriteLine("\nEscolha uma operação: ");
        Console.WriteLine("1. Adição (+)");
        Console.WriteLine("2. Subtração (-)");
        Console.WriteLine("3. Multiplicação (*)");
        Console.WriteLine("4. Divisão (/)");
        Console.WriteLine("Digite o número da operação");
        int operacao = Convert.ToInt32(Console.ReadLine());

        double result = 0;

        if (operacao== 1)
        {
            result = num1 + num2;
        }
        else if (operacao == 2)
        {
            result = num1 - num2;
        }
        else if (operacao == 3)
        {
            result = num1 * num2;
        }     
        else if (operacao == 4)
        {
            if(num2 != 0)
            {
                result = num1 / num2;
            }
            else
            {
                Console.WriteLine("ERRO: Não é possível dividir um número por 0");
                return;
            }      
 
        }
        else
        {
            Console.WriteLine("Operação inválida");

        }
        Console.WriteLine("Resultado: " + result);
        

    }   


}