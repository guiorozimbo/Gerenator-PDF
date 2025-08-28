using Microsoft.Win32;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;



namespace GeratorPDF
{
    public partial class MainWindow : Window
    {
        private List<string> _pdfFiles = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
        }



private void AddFiles_Click(object sender, RoutedEventArgs e)
    {
        // Crie e configure o OpenFileDialog
        OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Multiselect = true; // Permite selecionar múltiplos arquivos
        openFileDialog.Filter = "Arquivos PDF (*.pdf)|*.pdf"; // Filtra apenas arquivos PDF

        // Mostra a janela e processa o resultado
        if (openFileDialog.ShowDialog() == true)
        {
            foreach (string file in openFileDialog.FileNames)
            {
                _pdfFiles.Add(file);
                FileList.Items.Add(file);
            }
        }
    }
    private void ClearList_Click(object sender, RoutedEventArgs e)
        {
            _pdfFiles.Clear();
            FileList.Items.Clear();
            MessageBox.Show("Lista de arquivos limpa!");
        }

        private void Merge_Click(object sender, RoutedEventArgs e)
        {
            if (_pdfFiles.Count < 2)
            {
                MessageBox.Show("Por favor, adicione pelo menos dois arquivos para fazer o merge.");
                return;
            }

            // Cria a caixa de diálogo para salvar o arquivo
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Arquivos PDF (*.pdf)|*.pdf"; // Filtra apenas arquivos PDF
            saveFileDialog.DefaultExt = ".pdf";
            saveFileDialog.FileName = "merged_output"; // Sugere um nome de arquivo padrão

            // Mostra a janela e verifica se o usuário clicou em OK
            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Cria um novo documento PDF
                    PdfDocument outputDocument = new PdfDocument();

                    // Itera sobre cada arquivo PDF e importa as páginas
                    foreach (string file in _pdfFiles)
                    {
                        // Garante que o arquivo existe antes de tentar abrir
                        if (!File.Exists(file))
                        {
                            MessageBox.Show($"O arquivo não foi encontrado: {file}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                            continue;
                        }

                        using (PdfDocument inputDocument = PdfReader.Open(file, PdfDocumentOpenMode.Import))
                        {
                            foreach (PdfPage page in inputDocument.Pages)
                            {
                                outputDocument.AddPage(page);
                            }
                        }
                    }

                    // Verifica se há páginas para salvar
                    if (outputDocument.PageCount == 0)
                    {
                        MessageBox.Show("Nenhuma página válida foi encontrada para fazer o merge.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Salva o documento combinado no caminho escolhido pelo usuário
                    outputDocument.Save(saveFileDialog.FileName);

                    MessageBox.Show($"Merge concluído com sucesso! O arquivo foi salvo em:\n{saveFileDialog.FileName}", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocorreu um erro durante o merge:\n{ex.Message}\nDetalhes: {ex.StackTrace}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void DropZone_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                foreach (string file in files)
                {
                    if (file.ToLower().EndsWith(".pdf"))
                    {
                        _pdfFiles.Add(file);
                        FileList.Items.Add(file);
                    }
                }
            }
        }
    }
}