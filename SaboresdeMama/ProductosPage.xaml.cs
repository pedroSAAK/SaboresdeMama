using SaboresdeMama.Models;
using SaboresdeMama.Services;

namespace SaboresdeMama
{
    public partial class ProductosPage : ContentPage
    {
        private readonly DatabaseService _databaseService;
        private List<Producto> _todosLosProductos;

        // CAMBIO: Ahora usamos un diccionario para guardar carritos separados por ID de usuario
        private static Dictionary<string, List<CarritoItem>> _carritosPorUsuario = new Dictionary<string, List<CarritoItem>>();

        public ProductosPage()
        {
            InitializeComponent();
            _databaseService = new DatabaseService();
            _todosLosProductos = new List<Producto>();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CargarProductos();
        }

        private async Task CargarProductos()
        {
            _todosLosProductos = await _databaseService.GetProductosDisponiblesAsync();
            ProductosCollectionView.ItemsSource = _todosLosProductos;
        }

        private async void OnSearchButtonPressed(object sender, EventArgs e)
        {
            await BuscarProductos();
        }

        private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            await BuscarProductos();
        }

        private async Task BuscarProductos()
        {
            var searchTerm = ProductoSearchBar.Text;
            var productos = await _databaseService.SearchProductosAsync(searchTerm);
            // Filtrar solo los disponibles (con stock > 0)
            productos = productos.Where(p => p.Stock > 0).ToList();
            ProductosCollectionView.ItemsSource = productos;
        }

        private async void OnVerDetallesClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Producto producto)
            {
                var detalles = $"Nombre: {producto.Nombre}\n\n" +
                              $"Descripción: {producto.Descripcion}\n\n" +
                              $"Precio: ${producto.Precio:F2}\n\n" +
                              $"Stock disponible: {producto.Stock}\n\n" +
                              $"Categoría: {producto.Categoria ?? "Sin categoría"}\n\n" +
                              $"Información Extra: {producto.InformacionExtra ?? "N/A"}";

                await DisplayAlert("Detalles del Producto", detalles, "OK");
            }
        }

        private void OnAgregarAlCarritoClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Producto producto)
            {
                if (producto.Stock <= 0)
                {
                    DisplayAlert("Error", "Este producto no está disponible en stock", "OK");
                    return;
                }

                // 1. Obtenemos el carrito ESPECÍFICO del usuario actual
                var carritoActual = GetCarritoDelUsuarioActual();

                var itemExistente = carritoActual.FirstOrDefault(c => c.Producto.Id == producto.Id);

                if (itemExistente != null)
                {
                    if (itemExistente.Cantidad >= producto.Stock)
                    {
                        DisplayAlert("Error", $"No hay suficiente stock. Disponible: {producto.Stock}", "OK");
                        return;
                    }
                    itemExistente.Cantidad++;
                }
                else
                {
                    carritoActual.Add(new CarritoItem
                    {
                        Producto = producto,
                        Cantidad = 1
                    });
                }

                DisplayAlert("Éxito", $"{producto.Nombre} agregado al carrito", "OK");
            }
        }

        private async void OnCarritoClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(CarritoPage));
        }

        // ==============================================================
        // MÉTODOS ESTÁTICOS CORREGIDOS PARA MANEJAR MÚLTIPLES USUARIOS
        // ==============================================================

        // Método auxiliar privado para obtener la lista correcta
        private static List<CarritoItem> GetCarritoDelUsuarioActual()
        {
            // Obtenemos el ID del usuario logueado actualmente
            // Si por alguna razón es nulo (no debería), usamos "invitado"
            var userId = AuthService.UsuarioActual?.Id ?? "invitado";

            // Si este usuario no tiene carrito todavía, le creamos una lista nueva
            if (!_carritosPorUsuario.ContainsKey(userId))
            {
                _carritosPorUsuario[userId] = new List<CarritoItem>();
            }

            return _carritosPorUsuario[userId];
        }

        // Este método lo llama CarritoPage.xaml.cs
        public static List<CarritoItem> GetCarrito()
        {
            return GetCarritoDelUsuarioActual();
        }

        // Este método lo llama CarritoPage.xaml.cs al comprar
        public static void LimpiarCarrito()
        {
            var userId = AuthService.UsuarioActual?.Id ?? "invitado";
            if (_carritosPorUsuario.ContainsKey(userId))
            {
                _carritosPorUsuario[userId].Clear();
            }
        }
    }
}