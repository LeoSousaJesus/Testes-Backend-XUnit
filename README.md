# Testes-Back-end com XUnit

Este repositório contém um projeto de exemplo para a prática de **Testes de Unidade** em aplicações back-end, utilizando a linguagem **C#** e o framework de testes **XUnit**.

O foco principal é a implementação de testes para a lógica de negócio de uma **Calculadora de Índice de Massa Corporal (IMC)**.

## 🚀 Tecnologias Utilizadas

*   **Linguagem:** C#
*   **Framework de Testes:** XUnit
*   **Plataforma de Desenvolvimento:** .NET ( .NET 6.0, conforme a estrutura do projeto)

## 💡 Sobre o Projeto

O projeto consiste em duas partes principais, representadas nos arquivos de código:

1.  **Lógica de Negócio (`imc.cs`):** Contém a classe `IMC` responsável por:
    *   `Calcular_IMC()`: Realiza o cálculo do IMC com base no peso e altura fornecidos.
    *   `Classificar_IMC()`: Classifica o valor do IMC em diferentes categorias de saúde.

2.  **Projeto de Testes (`UnitTest1.cs`):** Contém os testes de unidade que validam o comportamento da classe `IMC`.

### Classificação do IMC

A classificação do IMC segue a tabela padrão:

| IMC | Categoria |
| :--- | :--- |
| **< 18.5** | Abaixo do peso |
| **18.5 a < 25** | Peso normal |
| **25 a < 30** | Sobrepeso |
| **30 a < 35** | Obesidade Grau I |
| **35 a < 40** | Obesidade Grau II |
| **>= 40** | Obesidade Grau III |

## 🛠️ Como Executar os Testes

Para executar os testes de unidade, siga os passos abaixo:

### Pré-requisitos

Certifique-se de ter o **SDK do .NET** instalado em sua máquina.

### Passos

1.  **Clone o repositório:**
    ```bash
    git clone https://github.com/LeoSousaJesus/Testes-Backend-XUnit.git
    cd Testes-Backend-XUnit/atividade_imc_xunit
    ```

2.  **Execute os testes:**
    A partir da pasta do projeto (`atividade_imc_xunit`), utilize o comando `dotnet test`:
    ```bash
    dotnet test
    ```
    
## 📄 Licença

Este projeto está sob a licença [MIT](https://choosealicense.com/licenses/mit/).