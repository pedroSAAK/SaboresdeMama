using SaboresdeMama.Models;
using SaboresdeMama.Services;

namespace SaboresdeMama
{
    public partial class CarritoPage : ContentPage
    {
        private List<CarritoItem> _carrito;
        private readonly DatabaseService _databaseService;

        public CarritoPage()
        {
            InitializeComponent();
            _databaseService = new DatabaseService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            _carrito = ProductosPage.GetCarrito();
            await CargarProductos();
            CargarCarrito();
        }

        private async Task CargarProductos()
        {
            foreach (var item in _carrito)
            {
                var productoActual = await _databaseService.GetProductoByIdAsync(item.Producto.Id);
                if (productoActual != null)
                {
                    item.Producto = productoActual;
                }
            }
        }

        private void CargarCarrito()
        {
            CarritoCollectionView.ItemsSource = null;
            CarritoCollectionView.ItemsSource = _carrito;
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            var total = _carrito.Sum(item => item.Total);
            TotalLabel.Text = $"${total:F2}";
            ComprarButton.IsEnabled = _carrito.Count > 0;
        }

        private async void OnIncrementarClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is CarritoItem item)
            {
                var productoActual = await _databaseService.GetProductoByIdAsync(item.Producto.Id)
                                     ?? item.Producto;

                if (productoActual != null && item.Cantidad >= productoActual.Stock)
                {
                    await DisplayAlert("Error", $"No hay suficiente stock. Disponible: {productoActual.Stock}", "OK");
                    return;
                }
                item.Cantidad++;
                CargarCarrito();
            }
        }

        private void OnDecrementarClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is CarritoItem item)
            {
                if (item.Cantidad > 1)
                {
                    item.Cantidad--;
                }
                else
                {
                    _carrito.Remove(item);
                }
                CargarCarrito();
            }
        }

        private async void OnComprarClicked(object sender, EventArgs e)
        {
            if (_carrito.Count == 0)
            {
                await DisplayAlert("Error", "El carrito está vacío", "OK");
                return;
            }

            var total = _carrito.Sum(item => item.Total);
            var confirmacion = await DisplayAlert(
                "Confirmar Compra",
                $"¿Desea realizar la compra por un total de ${total:F2}?",
                "Sí",
                "No");

            if (confirmacion)
            {
                var usuarioActual = AuthService.UsuarioActual;
                var nombreCliente = usuarioActual?.Nombre ?? "Cliente";

                foreach (var item in _carrito)
                {
                    var productoActual = await _databaseService.GetProductoByIdAsync(item.Producto.Id)
                                           ?? item.Producto;

                    if (productoActual == null || productoActual.Stock < item.Cantidad)
                    {
                        var stockDisponible = productoActual?.Stock ?? item.Producto.Stock;
                        await DisplayAlert("Error", $"No hay suficiente stock para {item.Producto.Nombre}. Stock disponible: {stockDisponible}", "OK");
                        await CargarProductos();
                        return;
                    }
                }

                var detallesPedido = string.Join("\n", _carrito.Select(item => 
                    $"{item.Producto.Nombre} x{item.Cantidad} - ${item.Total:F2}"));

                var descripcionProducto = string.Join(", ", _carrito.Select(item => 
                    $"{item.Producto.Nombre} x{item.Cantidad}"));

                var nuevoPedido = new Pedido
                {
                    ClienteNombre = nombreCliente,
                    DescripcionProducto = descripcionProducto,
                    DetallesPedido = detallesPedido,
                    Total = total,
                    Estado = "Pendiente",
                    FechaCreacion = DateTime.Now,
                    FechaEntrega = DateTime.Now.AddDays(1) // Fecha de entrega por defecto: mañana
                };

                await _databaseService.AddPedidoAsync(nuevoPedido);

                ProductosPage.LimpiarCarrito();
                _carrito.Clear();

                await DisplayAlert("Éxito", "Pedido realizado exitosamente. El administrador lo revisará pronto.", "OK");
                await Navigation.PopAsync();
            }
        }
    }
}

