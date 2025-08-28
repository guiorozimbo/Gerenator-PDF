# 📑 PDF Merger App

[![.NET](https://img.shields.io/badge/.NET-8.0-blueviolet?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)  
[![WPF](https://img.shields.io/badge/WPF-Desktop%20App-lightblue?logo=windows&logoColor=white)](https://learn.microsoft.com/dotnet/desktop/wpf/)  
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)  
[![Build](https://img.shields.io/badge/Build-Passing-brightgreen?logo=github)](#)  

Um aplicativo de **desktop simples e moderno** para unir arquivos PDF, construído com **WPF e C#**.  

---

## 📖 Sobre o Projeto
Este é um aplicativo **leve** e **fácil de usar**, desenvolvido para **combinar múltiplos arquivos PDF em um único documento**.  
Ele oferece uma **interface intuitiva**, permitindo adicionar arquivos **arrastando e soltando** ou **selecionando manualmente**.  

---

## ✨ Funcionalidades
- 🖱️ **Arrastar e Soltar (Drag & Drop):** Adicione arquivos PDF facilmente.  
- 📂 **Adicionar Arquivos:** Clique no botão **"➕ Adicionar Arquivos"** para buscar PDFs em qualquer pasta.  
- 🧹 **Limpar Lista:** Remova todos os arquivos da lista com um clique.  
- 🔗 **Merge de PDFs:** Combine os arquivos na **ordem em que foram adicionados**.  
- 💾 **Salvar Arquivo:** Escolha o **local** e o **nome** do PDF final.  

---

## 🚀 Como Usar
1. ▶️ **Inicie o aplicativo.**  
2. ➕ **Adicione os arquivos PDF:**
   - Arraste e solte os arquivos na área **"Arraste e solte seus arquivos PDF aqui"**.  
   - Ou clique no botão **"➕ Adicionar Arquivos"**.  
3. ✨ **Inicie o Merge:** Clique em **"✨ Iniciar Merge"**.  
4. 💾 **Escolha o local:** Selecione onde deseja salvar o PDF final.  

---

## 🛠️ Requisitos
Para rodar este projeto a partir do código-fonte, você precisará de:  

- 💻 **Visual Studio 2022** (ou mais recente)  
- ⚙️ **.NET 8.0 SDK**  

---

## 📦 Instalação e Execução
1. ⬇️ **Clone o repositório** ou baixe o código-fonte.  
2. 📂 **Abra a solução** (`.sln`) no **Visual Studio**.  
3. 📚 **Instale a biblioteca PdfSharp** usando o Console do Gerenciador de Pacotes NuGet:  

   ```powershell
   Install-Package PdfSharp
