using System;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DesktopAIChat.Interfaces;

namespace DesktopAIChat.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
   private readonly IOllamaService _service;

   public MainWindowViewModel(IOllamaService service)
   {
      _service = service;
   }

   [ObservableProperty]
   string userInput;

   [ObservableProperty]
   string aiResponse;

   [RelayCommand]
   public async void AskAsync()
   {
      try
      {
          var response = await _service.AskAsync(UserInput);
          
          AiResponse = JsonSerializer.Serialize(response);
      }
      catch (Exception e)
      {
         Console.WriteLine(e);
      }
   }
   
}