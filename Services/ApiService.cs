using Newtonsoft.Json;
using StockManagerAPP.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace StockManagerAPP.Services
{
    public class ApiService
    {
        public ApiService() { }

        private HttpClient CreateClient()
        {
            var baseUrl = GetBaseUrl();
            return new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(2)
            };
        }

        private string GetBaseUrl()
        {
            var savedUrl = Preferences.Get("ApiBaseUrl", null);
            if (!string.IsNullOrEmpty(savedUrl))
                return savedUrl;

#if ANDROID
        if (DeviceInfo.DeviceType == DeviceType.Virtual)
            return "http://10.0.2.2:5000/";
        else
            return "http://0.0.0.0/";
#else
            return "http://localhost:5000/";
#endif
        }

        // LOGIN
        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var client = CreateClient();

                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/login/loginUsuario", content);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    return null;

                if (!response.IsSuccessStatusCode)
                    return null;

                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<LoginResponse>(responseJson);
            }
            catch (TaskCanceledException)
            {
                // Timeout → servidor inaccesible
                throw new Exception("CONNECTION_ERROR");
            }
            catch (HttpRequestException)
            {
                // Error real de red
                throw new Exception("CONNECTION_ERROR");
            }
        }

        // Restablecer contraseña
        public async Task<bool> RestablecerContraseñaAsync(RestablecerContraseñaRequest nUsuario)
        {
            var client = CreateClient();

            var json = JsonConvert.SerializeObject(nUsuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/Usuario/restablecerContraseña", content);
            return response.IsSuccessStatusCode;
        }

        // Restablecer contraseña ADMIN
        public async Task<bool> AdminRestablecerContraseñaAsync(AdminRestablecerContraseñaRequest request)
        {
            var client = CreateClient();

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/Usuario/restablecerContraseña", content);
            return response.IsSuccessStatusCode;
        }

        // Insertar usuario
        public async Task<bool> InsertarUsuarioAsync(string nombre, string apellido, string contraseña)
        {
            var client = CreateClient();

            var usuario = new { Nombre = nombre, Apellido = apellido, Contraseña = contraseña };
            var json = JsonConvert.SerializeObject(usuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/Usuario/insertar", content);
            return response.IsSuccessStatusCode;
        }

        // Obtener usuario
        public async Task<Usuario> ObtenerUsuarioAsync(int idUsuario, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"api/Usuario/obtener?id_Usuario={idUsuario}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Usuario>(json);
        }

        // Actualizar usuario
        public async Task<bool> ActualizarUsuarioAsync(object modelo, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(modelo);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/Usuario/actualizar", content);
            return response.IsSuccessStatusCode;
        }

        // Listar usuarios
        public async Task<List<Usuario>> ListarUsuariosAsync(string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("api/Usuario/listar");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Usuario>>(json);
        }

        // Cambiar rol
        public async Task<bool> CambiarRolAsync(object modelo, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(modelo);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/Usuario/rol", content);
            return response.IsSuccessStatusCode;
        }

        // Eliminar usuario
        public async Task<bool> EliminarUsuarioAsync(int idUsuario, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var modelo = new { id_Usuario = idUsuario };
            var json = JsonConvert.SerializeObject(modelo);

            var request = new HttpRequestMessage(HttpMethod.Delete, "api/Usuario/eliminar")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        // Listar categorías
        public async Task<List<Categoria>> ListarCategoriasAsync(string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("api/Categoria/listar");

            if (!response.IsSuccessStatusCode)
                return new List<Categoria>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Categoria>>(json);
        }

        // Obtener categoría
        public async Task<Categoria> ObtenerCategoriaAsync(int id, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"api/Categoria/obtener?id_Categoria={id}");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Categoria>(json);
        }

        // Insertar categoría
        public async Task<bool> InsertarCategoriaAsync(Categoria categoria, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(categoria);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/Categoria/insertar", content);
            return response.IsSuccessStatusCode;
        }

        // Modificar categoría
        public async Task<bool> ModificarCategoriaAsync(Categoria categoria, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(categoria);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/Categoria/modificar", content);
            return response.IsSuccessStatusCode;
        }

        // Eliminar categoría
        public async Task<bool> EliminarCategoriaAsync(int idCategoria, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var modelo = new { id_Categoria = idCategoria };
            var json = JsonConvert.SerializeObject(modelo);

            var request = new HttpRequestMessage(HttpMethod.Delete, "api/Categoria/eliminar")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        // Listar productos activos
        public async Task<List<Producto>> ListarProductosActivosAsync(string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("api/Producto/activos");

            if (!response.IsSuccessStatusCode)
                return new List<Producto>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Producto>>(json);
        }

        // Listar productos desactivados
        public async Task<List<Producto>> ListarProductosDesactivadosAsync(string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("api/Producto/desactivados");

            if (!response.IsSuccessStatusCode)
                return new List<Producto>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Producto>>(json);
        }

        // Insertar producto
        public async Task<bool> InsertarProductoAsync(Producto producto, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(producto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/Producto/insertar", content);
            return response.IsSuccessStatusCode;
        }

        // Obtener producto
        public async Task<Producto> ObtenerProductoAsync(int id, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"api/Producto/obtenerid?id_Producto={id}");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Producto>(json);
        }

        // Actualizar producto
        public async Task<bool> ActualizarProductoAsync(Producto producto, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(producto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/Producto/actualizar", content);
            return response.IsSuccessStatusCode;
        }

        // Categorizar producto
        public async Task<bool> CategorizarProductoAsync(int idProducto, int idCategoria, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var modelo = new { id_Producto = idProducto, id_Categoria = idCategoria };

            var json = JsonConvert.SerializeObject(modelo);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/Producto/categorizar", content);
            return response.IsSuccessStatusCode;
        }

        // Activar producto
        public async Task<bool> ActivarProductoAsync(int idProducto, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var modelo = new { id_Producto = idProducto };
            var json = JsonConvert.SerializeObject(modelo);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/Producto/activar", content);
            return response.IsSuccessStatusCode;
        }

        // Desactivar producto
        public async Task<bool> DesactivarProductoAsync(int idProducto, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var modelo = new { id_Producto = idProducto };
            var json = JsonConvert.SerializeObject(modelo);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/Producto/desactivar", content);
            return response.IsSuccessStatusCode;
        }

        // Modificar precio
        public async Task<bool> ModificarPrecioProductoAsync(int idProducto, decimal precio, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var modelo = new { id_Producto = idProducto, Precio = precio };

            var json = JsonConvert.SerializeObject(modelo);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/Producto/precio", content);
            return response.IsSuccessStatusCode;
        }

        // Listar movimientos
        public async Task<List<MovimientoInventario>> ListarMovimientosAsync(string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("api/MovimientoInventario/listarMovimientos");

            if (!response.IsSuccessStatusCode)
                return new List<MovimientoInventario>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<MovimientoInventario>>(json);
        }

        // Insertar movimiento
        public async Task<bool> InsertarMovimientoAsync(InsertarMovimientoRequest req, string token)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonConvert.SerializeObject(req);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/MovimientoInventario/insertarMovimiento", content);
            return response.IsSuccessStatusCode;
        }
    }
}
