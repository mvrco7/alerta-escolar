
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlertaEscolar.Shared.Models;

namespace AlertaEscolar.Desktop
{
    public partial class FrmListadoCasos : Form
    {
        // CLIENTE HTTP PARA COMUNICARSE CON LA API
        private static readonly HttpClient clienteHttp =
            new HttpClient();

        public FrmListadoCasos()
        {
            InitializeComponent();
        }

        // CONSULTAR CASOS REGISTRADOS
        private async Task CargarCasosAsync()
        {
            // VERIFICAR SESIÓN
            if (string.IsNullOrWhiteSpace(SesionUsuario.Token))
            {
                MessageBox.Show(
                    "Debe iniciar sesión para consultar los casos.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // PREPARAR SOLICITUD GET
                using var solicitud = new HttpRequestMessage(
                    HttpMethod.Get,
                    ApiConfig.ObtenerUrl("api/casos"));

                // AGREGAR TOKEN JWT
                solicitud.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SesionUsuario.Token);

                // ENVIAR SOLICITUD A LA API
                using var respuesta =
                    await clienteHttp.SendAsync(solicitud);

                // VERIFICAR AUTENTICACIÓN
                if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show(
                        "La sesión ha expirado. Inicie sesión nuevamente.",
                        "Alerta Escolar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // VERIFICAR ERRORES HTTP
                if (!respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        $"Error al consultar casos. Código HTTP: {(int)respuesta.StatusCode}",
                        "Alerta Escolar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                // CONVERTIR RESPUESTA JSON EN LISTA DE CASOS
                var casos = await respuesta.Content
                    .ReadFromJsonAsync<List<Caso>>();

                // MOSTRAR CASOS EN LA TABLA
                dgvCasos.DataSource = null;
                dgvCasos.DataSource = casos ?? new List<Caso>();

                // PERSONALIZAR ENCABEZADOS DE LA TABLA
                ConfigurarColumna("Id", "N° Caso");
                ConfigurarColumna("Titulo", "Título");
                ConfigurarColumna("Descripcion", "Descripción");
                ConfigurarColumna("FechaRegistro", "Fecha de registro");
                ConfigurarColumna("Estado", "Estado");
                ConfigurarColumna("UsuarioResponsableId", "Responsable");

                // CONFIGURAR FORMATO DE FECHA
                if (dgvCasos.Columns["FechaRegistro"]
                    is DataGridViewColumn columnaFecha)
                {
                    columnaFecha.DefaultCellStyle.Format =
                        "dd-MM-yyyy HH:mm";
                }
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "No se pudo conectar con la API remota. Verifique su conexión a Internet.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show(
                    "La consulta tardó demasiado.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (System.Text.Json.JsonException)
            {
                MessageBox.Show(
                    "La API devolvió datos con un formato incorrecto.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CONFIGURAR ENCABEZADOS DE FORMA SEGURA
        private void ConfigurarColumna(
            string nombre, string encabezado)
        {
            if (dgvCasos.Columns[nombre]
                is DataGridViewColumn columna)
            {
                columna.HeaderText = encabezado;
            }
        }

        // CARGAR CASOS AUTOMÁTICAMENTE AL ABRIR
        private async void FrmListadoCasos_Shown(
            object sender, EventArgs e)
        {
            btnVerDetalle.Enabled = false;
            btnVolver.Enabled = false;

            try
            {
                await CargarCasosAsync();
            }
            finally
            {
                btnVerDetalle.Enabled = true;
                btnVolver.Enabled = true;
            }
        }

        // APLICAR COLORES SEGÚN EL ESTADO
        private void dgvCasos_CellFormatting(
            object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvCasos.Columns[e.ColumnIndex].Name == "Estado"
                && e.Value != null)
            {
                string estado = e.Value.ToString() ?? string.Empty;

                switch (estado)
                {
                    case "Pendiente":
                        e.CellStyle.BackColor =
                            System.Drawing.Color.LightYellow;

                        e.CellStyle.ForeColor =
                            System.Drawing.Color.DarkGoldenrod;
                        break;

                    case "En seguimiento":
                        e.CellStyle.BackColor =
                            System.Drawing.Color.LightBlue;

                        e.CellStyle.ForeColor =
                            System.Drawing.Color.DarkBlue;
                        break;

                    case "Cerrado":
                        e.CellStyle.BackColor =
                            System.Drawing.Color.LightGreen;

                        e.CellStyle.ForeColor =
                            System.Drawing.Color.DarkGreen;
                        break;
                }
            }
        }

        // BOTÓN VOLVER AL MENÚ
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // BOTÓN VER DETALLES
        private async void btnVerDetalle_Click(
            object sender, EventArgs e)
        {
            if (dgvCasos.CurrentRow?.DataBoundItem is not Caso caso)
            {
                MessageBox.Show(
                    "Debe seleccionar un caso del listado.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            btnVerDetalle.Enabled = false;
            btnVolver.Enabled = false;

            try
            {
                using (FrmDetalleCaso formulario =
                    new FrmDetalleCaso(caso))
                {
                    formulario.ShowDialog(this);
                }

                // ACTUALIZAR AUTOMÁTICAMENTE EL LISTADO
                await CargarCasosAsync();
            }
            finally
            {
                btnVerDetalle.Enabled = true;
                btnVolver.Enabled = true;
            }
        }

        private void FrmListadoCasos_Load(object sender, EventArgs e)
        {

        }
    }
}