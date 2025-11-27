using SaboresdeMama.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.IO;

namespace SaboresdeMama.Services
{
    // Se asume que usted tiene una clase estática 'FirebaseService' con métodos de conexión.
    public class DatabaseService
    {
        private bool _initialized = false;
        private static readonly List<Producto> _productosLocales = new();

        public DatabaseService()
        {
        }

        private async Task InitializeAsync()
        {
            if (_initialized)
                return;

            // Lógica de inicialización
            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                System.Diagnostics.Debug.WriteLine("Firebase no está configurado. Usando modo local.");
                _initialized = true;
                return;
            }

            try
            {
                await InitializeDefaultUsersAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error inicializando Firebase: {ex.Message}");
            }

            _initialized = true;
        }

        // ===============================================
        // ===== MÉTODOS PARA GESTIÓN DE IMÁGENES (CS1061 Resuelto) =====
        // ===============================================

        public async Task<string> UploadImageAsync(string imagePath)
        {
            // ⚠️ PLACEHOLDER: ESTE MÉTODO DEBE IMPLEMENTAR LA LÓGICA DE SUBIDA A FIREBASE STORAGE.

            if (string.IsNullOrEmpty(imagePath))
                return string.Empty;

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                System.Diagnostics.Debug.WriteLine("Firebase no configurado. Subida de imagen cancelada.");
                return string.Empty;
            }

            try
            {
                await Task.Delay(1000); // Simular tiempo de subida

                // Devolvemos una URL simulada:
                return $"https://saboresdemama.com/storage/{Path.GetFileName(imagePath)}?t={DateTime.Now.Ticks}";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error subiendo imagen: {ex.Message}");
                return string.Empty;
            }
        }

        // ===============================================
        // ===== MÉTODOS PARA GESTIÓN DE USUARIOS =====
        // ===============================================

        public async Task AddUsuarioAsync(Usuario usuario)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                System.Diagnostics.Debug.WriteLine("Firebase no configurado. No se puede registrar usuario remotamente.");
                usuario.Id = Guid.NewGuid().ToString();
                return;
            }

            try
            {
                var dict = new Dictionary<string, object>
                {
                    { "Nombre", usuario.Nombre ?? "" },
                    { "Username", usuario.Username ?? "" },
                    { "Password", usuario.Password ?? "" },
                    { "TipoUsuario", usuario.TipoUsuario ?? "Cliente" },
                    { "FechaRegistro", DateTime.Now }
                };

                usuario.Id = await FirebaseService.AddDocumentAsync("usuarios", dict);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error registrando usuario: {ex.Message}");
                throw;
            }
        }

        public async Task<Usuario> GetUsuarioByUsernameAsync(string username)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                return null;
            }

            try
            {
                var usuarios = await FirebaseService.GetCollectionAsync<Usuario>("usuarios");
                return usuarios.FirstOrDefault(u => u.Username == username);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo usuario de Firebase: {ex.Message}");
                return null;
            }
        }

        private async Task InitializeDefaultUsersAsync()
        {
            try
            {
                var usuarios = await FirebaseService.GetCollectionAsync<Usuario>("usuarios");

                if (usuarios.Count == 0)
                {
                    var adminDict = new Dictionary<string, object>
                    {
                        { "Username", "admin" },
                        { "Password", "admin123" },
                        { "TipoUsuario", "Admin" },
                        { "Nombre", "Administrador" }
                    };
                    await FirebaseService.AddDocumentAsync("usuarios", adminDict);

                    var clienteDict = new Dictionary<string, object>
                    {
                        { "Username", "cliente" },
                        { "Password", "cliente123" },
                        { "TipoUsuario", "Cliente" },
                        { "Nombre", "Cliente" }
                    };
                    await FirebaseService.AddDocumentAsync("usuarios", clienteDict);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error inicializando usuarios por defecto: {ex.Message}");
            }
        }

        public async Task<List<Usuario>> GetUsuariosAsync()
        {
            await InitializeAsync();
            return await FirebaseService.GetCollectionAsync<Usuario>("usuarios");
        }

        // ===============================================
        // ===== MÉTODOS PARA GESTIÓN DE PEDIDOS =====
        // ===============================================

        public async Task<List<Pedido>> GetPedidosAsync()
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                return new List<Pedido>();
            }

            try
            {
                var allPedidos = await FirebaseService.GetCollectionAsync<Pedido>("pedidos");
                return allPedidos.OrderByDescending(p => p.FechaCreacion).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo pedidos: {ex.Message}");
                return new List<Pedido>();
            }
        }

        public async Task<List<Pedido>> GetAllPedidosAsync()
        {
            return await GetPedidosAsync();
        }

        public async Task<Pedido> GetPedidoByIdAsync(string id)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                return null;
            }

            try
            {
                return await FirebaseService.GetDocumentAsync<Pedido>("pedidos", id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo pedido por ID: {ex.Message}");
                return null;
            }
        }

        public async Task UpdatePedidoAsync(Pedido pedido)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                return;
            }

            try
            {
                var dict = new Dictionary<string, object>
                {
                    { "DescripcionProducto", pedido.DescripcionProducto ?? "" },
                    { "ClienteNombre", pedido.ClienteNombre ?? "" },
                    { "FechaEntrega", pedido.FechaEntrega },
                    { "FechaCreacion", pedido.FechaCreacion },
                    { "Estado", pedido.Estado ?? "" },
                    { "Total", pedido.Total },
                    { "DetallesPedido", pedido.DetallesPedido ?? "" }
                };
                await FirebaseService.UpdateDocumentAsync("pedidos", pedido.Id, dict);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error actualizando pedido: {ex.Message}");
                throw;
            }
        }

        public async Task AddPedidoAsync(Pedido pedido)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                pedido.Id = Guid.NewGuid().ToString();
                return;
            }

            try
            {
                var dict = new Dictionary<string, object>
                {
                    { "DescripcionProducto", pedido.DescripcionProducto ?? "" },
                    { "ClienteNombre", pedido.ClienteNombre ?? "" },
                    { "FechaEntrega", pedido.FechaEntrega },
                    { "FechaCreacion", pedido.FechaCreacion },
                    { "Estado", pedido.Estado ?? "" },
                    { "Total", pedido.Total },
                    { "DetallesPedido", pedido.DetallesPedido ?? "" }
                };
                pedido.Id = await FirebaseService.AddDocumentAsync("pedidos", dict);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error agregando pedido: {ex.Message}");
                throw;
            }
        }

        public async Task DeletePedidoAsync(Pedido pedido)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                return;
            }

            try
            {
                await FirebaseService.DeleteDocumentAsync("pedidos", pedido.Id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error eliminando pedido: {ex.Message}");
                throw;
            }
        }

        // ===============================================
        // ===== MÉTODOS PARA GESTIÓN DE PRODUCTOS (ACTUALIZACIÓN URL) =====
        // ===============================================

        public async Task AddProductoAsync(Producto producto)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                producto.Id = Guid.NewGuid().ToString();
                producto.FechaCreacion = DateTime.Now;
                _productosLocales.Add(producto);
                return;
            }

            try
            {
                producto.FechaCreacion = DateTime.Now;
                var dict = new Dictionary<string, object>
                {
                    { "Nombre", producto.Nombre ?? "" },
                    { "Descripcion", producto.Descripcion ?? "" },
                    { "Precio", producto.Precio },
                    { "Stock", producto.Stock },
                    { "InformacionExtra", producto.InformacionExtra ?? "" },
                    { "Categoria", producto.Categoria ?? "" },
                    { "FechaCreacion", producto.FechaCreacion },
                    { "ImageURL", producto.ImageURL ?? "" } // <-- Guardar URL
                };
                producto.Id = await FirebaseService.AddDocumentAsync("productos", dict);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error agregando producto en Firebase: {ex.Message}");
                if (string.IsNullOrEmpty(producto.Id))
                {
                    producto.Id = Guid.NewGuid().ToString();
                }
                if (producto.FechaCreacion == default)
                {
                    producto.FechaCreacion = DateTime.Now;
                }
                _productosLocales.Add(producto);
            }
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                return _productosLocales.OrderBy(p => p.Nombre).ToList();
            }

            try
            {
                var productos = await FirebaseService.GetCollectionAsync<Producto>("productos");
                return productos.OrderBy(p => p.Nombre).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo productos: {ex.Message}");
                return _productosLocales.OrderBy(p => p.Nombre).ToList();
            }
        }

        public async Task<List<Producto>> GetProductosDisponiblesAsync()
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                return _productosLocales
                    .Where(p => p.Stock > 0)
                    .OrderBy(p => p.Nombre)
                    .ToList();
            }

            try
            {
                var productos = await FirebaseService.GetCollectionAsync<Producto>("productos");
                return productos
                    .Where(p => p.Stock > 0)
                    .OrderBy(p => p.Nombre)
                    .ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo productos disponibles: {ex.Message}");
                return _productosLocales
                    .Where(p => p.Stock > 0)
                    .OrderBy(p => p.Nombre)
                    .ToList();
            }
        }

        public async Task<List<Producto>> SearchProductosAsync(string searchTerm)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                var query = _productosLocales.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var lower = searchTerm.ToLower();
                    query = query.Where(p =>
                        (p.Nombre ?? string.Empty).ToLower().Contains(lower) ||
                        (p.Descripcion ?? string.Empty).ToLower().Contains(lower));
                }
                return query.OrderBy(p => p.Nombre).ToList();
            }

            try
            {
                var allProductos = await FirebaseService.GetCollectionAsync<Producto>("productos");

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return allProductos.OrderBy(p => p.Nombre).ToList();
                }

                var lowerSearchTerm = searchTerm.ToLower();
                return allProductos
                    .Where(p => p.Nombre?.ToLower().Contains(lowerSearchTerm) == true ||
                               p.Descripcion?.ToLower().Contains(lowerSearchTerm) == true)
                    .OrderBy(p => p.Nombre)
                    .ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error buscando productos: {ex.Message}");
                var query = _productosLocales.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var lower = searchTerm.ToLower();
                    query = query.Where(p =>
                        (p.Nombre ?? string.Empty).ToLower().Contains(lower) ||
                        (p.Descripcion ?? string.Empty).ToLower().Contains(lower));
                }
                return query.OrderBy(p => p.Nombre).ToList();
            }
        }

        public async Task<Producto> GetProductoByIdAsync(string id)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                return _productosLocales.FirstOrDefault(p => p.Id == id);
            }

            try
            {
                return await FirebaseService.GetDocumentAsync<Producto>("productos", id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo producto por ID: {ex.Message}");
                return _productosLocales.FirstOrDefault(p => p.Id == id);
            }
        }

        public async Task UpdateProductoAsync(Producto producto)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                var existente = _productosLocales.FirstOrDefault(p => p.Id == producto.Id);
                if (existente != null)
                {
                    existente.Nombre = producto.Nombre;
                    existente.Descripcion = producto.Descripcion;
                    existente.Precio = producto.Precio;
                    existente.Stock = producto.Stock;
                    existente.InformacionExtra = producto.InformacionExtra;
                    existente.Categoria = producto.Categoria;
                    existente.FechaCreacion = producto.FechaCreacion;
                    existente.ImageURL = producto.ImageURL; // <-- Actualizar URL local
                }
                return;
            }

            try
            {
                var dict = new Dictionary<string, object>
                {
                    { "Nombre", producto.Nombre ?? "" },
                    { "Descripcion", producto.Descripcion ?? "" },
                    { "Precio", producto.Precio },
                    { "Stock", producto.Stock },
                    { "InformacionExtra", producto.InformacionExtra ?? "" },
                    { "Categoria", producto.Categoria ?? "" },
                    { "FechaCreacion", producto.FechaCreacion },
                    { "ImageURL", producto.ImageURL ?? "" } // <-- Guardar URL
                };
                await FirebaseService.UpdateDocumentAsync("productos", producto.Id, dict);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error actualizando producto: {ex.Message}");
                var existente = _productosLocales.FirstOrDefault(p => p.Id == producto.Id);
                if (existente != null)
                {
                    existente.Nombre = producto.Nombre;
                    existente.Descripcion = producto.Descripcion;
                    existente.Precio = producto.Precio;
                    existente.Stock = producto.Stock;
                    existente.InformacionExtra = producto.InformacionExtra;
                    existente.Categoria = producto.Categoria;
                    existente.FechaCreacion = producto.FechaCreacion;
                    existente.ImageURL = producto.ImageURL;
                }
            }
        }

        public async Task DeleteProductoAsync(Producto producto)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                _productosLocales.RemoveAll(p => p.Id == producto.Id);
                return;
            }

            try
            {
                await FirebaseService.DeleteDocumentAsync("productos", producto.Id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error eliminando producto: {ex.Message}");
                _productosLocales.RemoveAll(p => p.Id == producto.Id);
            }
        }

        public async Task<bool> ActualizarStockAsync(string productoId, int cantidad)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                var local = _productosLocales.FirstOrDefault(p => p.Id == productoId);
                if (local != null)
                {
                    local.Stock += cantidad;
                    if (local.Stock < 0) local.Stock = 0;
                    return true;
                }
                return false;
            }

            var producto = await GetProductoByIdAsync(productoId);
            if (producto != null)
            {
                producto.Stock += cantidad;
                if (producto.Stock < 0) producto.Stock = 0;
                await UpdateProductoAsync(producto);
                return true;
            }
            return false;
        }

        // ===============================================
        // ===== MÉTODOS PARA GESTIÓN DE RECETAS =====
        // ===============================================

        public async Task AddRecetaAsync(Receta receta)
        {
            await InitializeAsync();
            var dict = new Dictionary<string, object>
            {
                { "Nombre", receta.Nombre ?? "" },
                { "Ingredientes", receta.Ingredientes ?? "" },
                { "Procedimiento", receta.Procedimiento ?? "" }
            };
            receta.Id = await FirebaseService.AddDocumentAsync("recetas", dict);
        }

        public async Task<List<Receta>> GetRecetasAsync()
        {
            await InitializeAsync();
            var recetas = await FirebaseService.GetCollectionAsync<Receta>("recetas");
            return recetas.OrderBy(r => r.Nombre).ToList();
        }

        public async Task<List<Receta>> SearchRecetasAsync(string searchTerm)
        {
            await InitializeAsync();
            var allRecetas = await FirebaseService.GetCollectionAsync<Receta>("recetas");

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return allRecetas.OrderBy(r => r.Nombre).ToList();
            }

            var lowerSearchTerm = searchTerm.ToLower();
            return allRecetas
                .Where(r => r.Nombre?.ToLower().Contains(lowerSearchTerm) == true)
                .OrderBy(r => r.Nombre)
                .ToList();
        }

        public async Task DeleteRecetaAsync(Receta receta)
        {
            await InitializeAsync();
            await FirebaseService.DeleteDocumentAsync("recetas", receta.Id);
        }

        public async Task UpdateRecetaAsync(Receta receta)
        {
            await InitializeAsync();
            var dict = new Dictionary<string, object>
            {
                { "Nombre", receta.Nombre ?? "" },
                { "Ingredientes", receta.Ingredientes ?? "" },
                { "Procedimiento", receta.Procedimiento ?? "" }
            };
            await FirebaseService.UpdateDocumentAsync("recetas", receta.Id, dict);
        }

        // ===============================================
        // ===== MÉTODOS PARA GESTIÓN DE VENTAS =====
        // ===============================================

        public async Task AddVentaAsync(Venta venta)
        {
            await InitializeAsync();

            if (string.IsNullOrEmpty(FirebaseService.ProjectId) || FirebaseService.ProjectId == "TU_PROJECT_ID")
            {
                venta.Id = Guid.NewGuid().ToString();
                return;
            }

            try
            {
                var dict = new Dictionary<string, object>
                {
                    { "DescripcionProducto", venta.DescripcionProducto ?? "" },
                    { "ClienteNombre", venta.ClienteNombre ?? "" },
                    { "Total", venta.Total },
                    { "FechaCompletado", venta.FechaCompletado }
                };
                venta.Id = await FirebaseService.AddDocumentAsync("ventas", dict);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error agregando venta: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Venta>> GetVentasAsync()
        {
            await InitializeAsync();
            var ventas = await FirebaseService.GetCollectionAsync<Venta>("ventas");
            return ventas.OrderByDescending(v => v.FechaCompletado).ToList();
        }

        public async Task DeleteVentaAsync(Venta venta)
        {
            await InitializeAsync();
            await FirebaseService.DeleteDocumentAsync("ventas", venta.Id);
        }
    }
}