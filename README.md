# 💳 Credit Card Validator - C#

Validador de cartão de crédito em C# utilizando o **Algoritmo de Luhn** com identificação automática da bandeira.

## 🚀 Funcionalidades

- ✅ Validação pelo Algoritmo de Luhn
- ✅ Identificação automática da bandeira
- ✅ Suporte às principais bandeiras:
  - Visa
  - MasterCard
  - Elo
  - American Express
  - Discover
  - HiperCard
  - Diners Club
  - Aura
  - JCB
  - EnRoute
  - Voyager

---

## 🧠 Como funciona

### ✔ Algoritmo de Luhn
O algoritmo realiza:

1. Percorre os dígitos da direita para esquerda
2. Dobra valores alternados
3. Subtrai 9 quando o resultado for maior que 9
4. Soma todos os valores
5. Se o total for divisível por 10 → cartão válido

---

## 📦 Estrutura do Projeto


CreditCardValidator.cs


---

## 🧪 Exemplo de uso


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


🛠 Tecnologias

.NET

C#

Regex

Luhn Algorithm


📌 Objetivo

Projeto desenvolvido para estudo de:

Validação de dados

Expressões regulares

Boas práticas em C#

Lógica de programação

Algoritmos clássicos

👨‍💻 Autor

Luiz Otávio de Oliviera 

Desenvolvido para fins educacionais.