using Geco.ViewModels;

namespace Geco.Views;

public partial class SearchPage : ContentPage
{
	public SearchPage(SearchViewModel vm)
	{
		BindingContext = vm;
		CurrentViewModel = vm;
		InitializeComponent();
	}

	SearchViewModel CurrentViewModel { get; }

	void SearchEntry_OnTextChanged(object? sender, TextChangedEventArgs e) =>
		CurrentViewModel.SearchTextChanged(e.NewTextValue);
}
