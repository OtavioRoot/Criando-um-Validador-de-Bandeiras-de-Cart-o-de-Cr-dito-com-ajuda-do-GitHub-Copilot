
using System;
using System.Text.RegularExpressions;

Console.Title = "Identificador de Bandeira";

        Console.WriteLine("==================================");
        Console.WriteLine("   IDENTIFICADOR DE BANDEIRA");
        Console.WriteLine("==================================");

        while (true)
        {
            Console.Write("\nDigite o número do cartão (ou 'sair'): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Entrada inválida.");
                Console.ResetColor();
                continue;
            }

            if (input.Equals("sair", StringComparison.OrdinalIgnoreCase))
                break;

            // Remove caracteres não numéricos
            string cleanNumber = Regex.Replace(input, @"\D", "");

            if (cleanNumber.Length < 13 || cleanNumber.Length > 19)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Número inválido (tamanho incorreto).");
                Console.ResetColor();
                continue;
            }

            string bandeira = CreditCardValidator.GetCardBrand(cleanNumber);

            Console.ForegroundColor = bandeira == "Bandeira desconhecida"
                ? ConsoleColor.Red
                : ConsoleColor.Green;

            Console.WriteLine($"Bandeira identificada: {bandeira}");

            Console.ResetColor();
        }

        Console.WriteLine("\nPrograma finalizado.");