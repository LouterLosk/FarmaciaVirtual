using System.Collections.ObjectModel;

namespace FarmaciaVirtual;

public partial class MenuPage : ContentPage
{
    private ObservableCollection<Medicina> _medicinas;
    private readonly DatabaseService _databaseService;

    public MenuPage()
    {
        InitializeComponent();
        _databaseService = new DatabaseService();
        _medicinas = new ObservableCollection<Medicina>();
        MedicinasCollectionView.ItemsSource = _medicinas;
        LoadMedicinas();
    }

    private async void LoadMedicinas()
    {
        var medicinas = await _databaseService.GetMedicinasAsync();
        _medicinas.Clear();
        foreach (var medicina in medicinas)
        {
            medicina.PropertyChanged += OnMedicinaPropertyChanged;
            _medicinas.Add(medicina);
        }
    }

    private void OnMedicinaPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Medicina.Subtotal))
            UpdateTotal();
    }

    private void OnIncrementClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Medicina medicina)
            medicina.Cantidad++;
    }

    private void OnDecrementClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Medicina medicina)
            if (medicina.Cantidad > 0)
                medicina.Cantidad--;
    }

    private void UpdateTotal()
    {
        var subtotal = _medicinas.Sum(m => m.Subtotal);
        var descuento = subtotal > 50m ? Math.Round(subtotal * 0.05m, 2) : 0m;
        lblTotal.Text = $"Total: ${subtotal:F2}";
        lblDescuento.Text = descuento > 0
            ? $"Descuento aplicado (5%): -${descuento:F2}"
            : "Descuento (5% por compras > $50): $0.00";
    }

    private async void OnGenerarFacturaClicked(object sender, EventArgs e)
    {
        var medicinasSeleccionadas = _medicinas.Where(m => m.Cantidad > 0).ToList();

        if (!medicinasSeleccionadas.Any())
        {
            await DisplayAlert("Error", "Seleccione al menos una medicina", "OK");
            return;
        }

        var subtotal = medicinasSeleccionadas.Sum(m => m.Subtotal);
        var descuento = subtotal > 50m ? Math.Round(subtotal * 0.05m, 2) : 0m;
        var baseImponible = subtotal - descuento;
        var impuesto = Math.Round(baseImponible * 0.15m, 2);

        var factura = new Factura
        {
            NumeroFactura = $"FAC-{DateTime.Now:yyyyMMddHHmmss}",
            Fecha = DateTime.Now,
            Subtotal = subtotal,
            Descuento = descuento,
            Impuesto = impuesto,
            Total = baseImponible + impuesto
        };

        var facturaId = await _databaseService.SaveFacturaAsync(factura, medicinasSeleccionadas);
        factura.Id = facturaId;

        await Navigation.PushAsync(new FacturaPage(factura));
    }
}