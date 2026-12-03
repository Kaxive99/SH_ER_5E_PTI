using System.Collections.ObjectModel;

namespace NotatkiMobilne;

public partial class MainPage : ContentPage
{
	public ObservableCollection<string> Notatki { get; set; }

	public MainPage()
	{
		InitializeComponent();

		Notatki = new ObservableCollection<string>
		{
			"Kupić pieczywo i owoce",
			"Przygotować prezentację na spotkanie",
			"Wymienić opony w samochodzie"
		};

		NotatkiListView.ItemsSource = Notatki;
	}

	private void OnDodajClicked(object? sender, EventArgs e)
	{
		string? tekst = WprowadzNotatkeEntry.Text;

		if (!string.IsNullOrWhiteSpace(tekst))
		{
			Notatki.Add(tekst.Trim());

			WprowadzNotatkeEntry.Text = string.Empty;
		}
	}
}