    class Program
    {
        static void Main(string[] args)
        {
            string numeroDaTabuada; //Cria uma váriavel do tipo string | Creates a string variable

            int i; //Cria uma váriavel do tipo int | Creates a int variable

            Console.WriteLine("Digite o número da tabuáda que você deseja"); //Escreve no console "Digite o número da tabuáda que você deseja" | Write to the console "Digite o número da tabuáda que você deseja"
            numeroDaTabuada = Console.ReadLine(); //Armazena o input do usuário na váriavel "numeroDaTabuada" | Stores user input in the variable "numeroDaTabuada"

            for (i = 0; i < 11; i++) //Cria um looping usando "for" | Creates a loop using "for"
            {
                Console.WriteLine($"{numeroDaTabuada} x {i} = {float.Parse(numeroDaTabuada) * i}"); //Escreve no console "{valor armazenado na váriavel "numeroDaTabuada"} x {valor armazenado na váriavel "i"} = {valor transformado em float armazenado na váriavel "numeroDaTabuada" multiplicado pelo valor armazenado na váriavel "i"}" } | Write to the console "{value stored in the variable "numberInTablet"} x {value stored in the variable "i"} = {value transformed into float stored in the variable "numberInTablet" multiplied by the value stored in the variable "i"}" }
            }
        }
    }
