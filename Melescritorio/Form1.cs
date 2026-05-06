using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Melescritorio
{
    public partial class Form1 : Form
    {
        private readonly string apiUrl = "https://localhost:7198/api/Tabla1";
        private readonly HttpClient _httpClient;

        public Form1()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await ListaRegistrosAsync();
        }

        private async Task ListaRegistrosAsync()
        {
            var registro = new global::Melescritorio.Tabla1
            {
                Id = 1,
                Nombre = "Registro 1",
                Cantidad = 10,
                Descripcion = "Descripción del registro 1"
            };

            string json = JsonConvert.SerializeObject(registro);
            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            {
                HttpResponseMessage response = await _httpClient.PostAsync(apiUrl, content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Registro creado correctamente.");
                }
                else
                {
                    MessageBox.Show($"Error al crear registro: {response.StatusCode}");
                }
            }
        }

        private async Task EliminarRegistroAsync(int id)
        {
            HttpResponseMessage response = await _httpClient.DeleteAsync($"{apiUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Registro eliminado correctamente.");
            }
            else
            {
                MessageBox.Show($"Error al eliminar el registro: {response.StatusCode}");
            }
        }

        private async Task ActualizarRegistroAsync(int id)
        {
            var registroActualizado = new global::Melescritorio.Tabla1
            {
                Id = id,
                Nombre = "Registro Actualizado",
                Cantidad = 20,
                Descripcion = "Descripción actualizada del registro"
            };

            string json = JsonConvert.SerializeObject(registroActualizado);
            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            {
                HttpResponseMessage response = await _httpClient.PutAsync($"{apiUrl}/{id}", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Registro actualizado correctamente.");
                }
                else
                {
                    MessageBox.Show($"Error al actualizar el registro: {response.StatusCode}");
                }
            }
        }
    }
}
                                