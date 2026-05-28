using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace AvaloniaApplication9;

public partial class MainWindow : Window
{
    public record TextStats(int Sentences, int Symbols, int Words, int QuestionSentences, int InterrogativeSentences);
    public MainWindow()
    {
        InitializeComponent();
    }
    private string filePath = "";
    private TextStats? _stats;

    private async Task HideAll()
    {
        await Dispatcher.InvokeAsync(() =>
        {
            
            TextBlockText.IsVisible = false;
            TextBoxTextField.IsVisible = false;
            TextBlockSentence.IsVisible = false;
            TextBlockSymbols.IsVisible = false;
            TextBlockWords.IsVisible = false;
            TextBlockInterrogativeSentences.IsVisible = false;
            TextBlockQuestionSentences.IsVisible = false;
            CheckBoxSentence.IsVisible = false;
            CheckBoxSymbols.IsVisible = false;
            CheckBoxWords.IsVisible = false;
            CheckBoxInterrogativeSentences.IsVisible = false;
            CheckBoxQuestionSentences.IsVisible = false;
            ButtonShow.IsVisible = false;
            ButtonFile.IsVisible = false;
            ButtonSave.IsVisible = false;
        });
    }
    

    private string _savedText = "";
    private void ButtonSave_OnClick(object? sender, RoutedEventArgs e)
    {
            _savedText = TextBoxTextField.Text ?? "";
            _stats = null;
            TextBlockText.IsVisible = false;
            TextBoxTextField.IsVisible = false;
            ButtonSave.IsVisible = false;
            ButtonShow.IsVisible = false;
            TextBlockFilePath.IsVisible = true;
            TextBoxFileField.IsVisible = true;
            ButtonFile.IsVisible = true;
            ButtonSaveConfirm.IsVisible = true;
        

    }

    private async void ButtonChoose_OnClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open Text File",
            AllowMultiple = false
        });

        if (files.Count >= 1)
        {
            await using var stream = await files[0].OpenReadAsync();
            using var streamReader = new StreamReader(stream);
            var fileContent = await streamReader.ReadToEndAsync();
            filePath = files[0].Path.LocalPath;
            await Dispatcher.InvokeAsync(() =>
            {
                TextBoxFileField.Text = filePath;
            });
        }
        
    }

    private async void ButtonShow_OnClick(object? sender, RoutedEventArgs e)
    {
        await HideAll();
        StackPanelLog.IsVisible = true;
        var text = TextBoxTextField.Text ?? "";

        _stats = await Task.Run(() => new TextStats(
            Sentences:              text.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Length,
            Symbols:                text.Length,
            Words:                  text.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length,
            QuestionSentences:      text.Split("?").Length - 1,
            InterrogativeSentences: text.Split("!").Length - 1
        ));

        TextBlockSentencesCount.Text= CheckBoxSentence.IsChecked == true? _stats.Sentences.ToString():"—";
        TextBlockSymbolsCount.Text= CheckBoxSymbols.IsChecked == true? _stats.Symbols.ToString(): "—";
        TextBlockWordsCount.Text= CheckBoxWords.IsChecked == true? _stats.Words.ToString(): "—";
        TextBlockInterrogativeSentencesCount.Text= CheckBoxInterrogativeSentences.IsChecked == true? _stats.InterrogativeSentences.ToString() : "—";
        TextBlockQuestionSentencesCount.Text= CheckBoxQuestionSentences.IsChecked == true? _stats.QuestionSentences.ToString(): "—";
    }
    private async void ButtonSaveConfirm_OnClick(object? sender, RoutedEventArgs e)
    {
        _stats ??= await Task.Run(() => new TextStats(
            Sentences:              _savedText.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Length,
            Symbols:                _savedText.Length,
            Words:                  _savedText.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length,
            QuestionSentences:      _savedText.Split("?").Length - 1,
            InterrogativeSentences: _savedText.Split("!").Length - 1
        ));

        using var sw = new StreamWriter(filePath,append:false);
        await sw.WriteAsync(
            (CheckBoxSentence.IsChecked == true             ? $"Sentences: {_stats.Sentences}\n" : "") +
            (CheckBoxSymbols.IsChecked == true              ? $"Symbols: {_stats.Symbols}\n" : "") +
            (CheckBoxWords.IsChecked == true                ? $"Words: {_stats.Words}\n" : "") +
            (CheckBoxQuestionSentences.IsChecked == true    ? $"Question sentences: {_stats.QuestionSentences}\n" : "") +
            (CheckBoxInterrogativeSentences.IsChecked == true ? $"Interrogative sentences: {_stats.InterrogativeSentences}\n" : "")
        );
        
            ButtonFile.IsVisible = false;
            TextBlockFilePath.IsVisible = false;
            TextBoxFileField.IsVisible = false;
            CheckBoxInterrogativeSentences.IsVisible = false;
            CheckBoxQuestionSentences.IsVisible = false;
            CheckBoxSentence.IsVisible = false;
            CheckBoxWords.IsVisible = false;
            CheckBoxSymbols.IsVisible = false;
            TextBlockInterrogativeSentences.IsVisible = false;
            TextBlockQuestionSentences.IsVisible = false;
            TextBlockSymbols.IsVisible = false;
            TextBlockWords.IsVisible = false;
            TextBlockSentence.IsVisible = false;
            ButtonSaveConfirm.IsVisible =  false;
       
        TextBlockSaveMessage.IsVisible =  true;
    }
    
    
    
}


    
