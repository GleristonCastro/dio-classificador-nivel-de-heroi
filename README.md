# 🎮 Classificador de Nível de Herói

Projeto desenvolvido como parte do desafio de lógica de programação da DIO (Digital Innovation One).

## 📋 Descrição

Este programa classifica heróis em diferentes níveis com base na quantidade de experiência (XP) acumulada. Utiliza conceitos fundamentais de programação como variáveis, operadores, estruturas de decisão e laços de repetição.

## 🎯 Objetivo

Criar um sistema que recebe o nome e a quantidade de XP de um herói e retorna sua classificação de nível de acordo com as seguintes regras:

| XP              | Nível      |
| --------------- | ---------- |
| Menor que 1.000 | Ferro      |
| 1.001 a 2.000   | Bronze     |
| 2.001 a 5.000   | Prata      |
| 5.001 a 7.000   | Ouro       |
| 7.001 a 8.000   | Platina    |
| 8.001 a 9.000   | Ascendente |
| 9.001 a 10.000  | Imortal    |
| 10.001 ou mais  | Radiante   |

## 🛠️ Tecnologias Utilizadas

- **C#**: Linguagem de programação
- **.NET**: Framework para execução

## 📚 Conceitos Aplicados

- ✅ **Variáveis**: Armazenamento de nome, XP e nível do herói
- ✅ **Operadores**: Comparação e operadores lógicos
- ✅ **Estruturas de Decisão**: `if-else if` para classificação
- ✅ **Laços de Repetição**: `while` para processar múltiplos heróis
- ✅ **Validação de Entrada**: Tratamento de dados inválidos

## 🚀 Como Executar

### Pré-requisitos

- .NET SDK instalado ([Download aqui](https://dotnet.microsoft.com/download))

### Passos

1. Clone o repositório:

```bash
git clone https://github.com/GleristonCastro/dio-classificador-nivel-de-heroi.git
```

2. Navegue até o diretório do projeto:

```bash
cd dio-classificador-nivel-de-heroi
```

3. Execute o programa:

```bash
dotnet run
```

Ou compile primeiro e depois execute:

```bash
dotnet build
dotnet run
```

## 💻 Exemplo de Uso

```
=== Classificador de Nível de Herói ===

Digite o nome do herói: Thor
Digite a quantidade de XP do herói: 6500

O Herói de nome Thor está no nível de Ouro

Deseja classificar outro herói? (S/N): S

----------------------------------------

Digite o nome do herói: Loki
Digite a quantidade de XP do herói: 9500

O Herói de nome Loki está no nível de Imortal

Deseja classificar outro herói? (S/N): N

Programa finalizado. Pressione qualquer tecla para sair...
```

## 📝 Funcionalidades

- 🎯 Classificação automática de heróis por XP
- 🔄 Possibilidade de classificar múltiplos heróis em uma única execução
- ✔️ Validação de entrada para evitar erros
- 📊 Interface de console simples e intuitiva

## 🎓 Aprendizados

Este projeto reforça conceitos fundamentais de programação:

- Tomada de decisões baseada em condições múltiplas
- Controle de fluxo com estruturas condicionais
- Uso de laços de repetição para melhorar a experiência do usuário
- Validação e tratamento de entradas do usuário

## 👨‍💻 Autor

**Gleriston Castro**

- GitHub: [@GleristonCastro](https://github.com/GleristonCastro)

## 📄 Licença

Este projeto foi desenvolvido para fins educacionais como parte do bootcamp da DIO.

---

⭐ Se este projeto foi útil para você, considere dar uma estrela no repositório!
