
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlertaEscolar.Desktop
{
    public partial class FrmUsuarios : Form
    {
        private static readonly HttpClient clienteHttp =
            new HttpClient();

        public FrmUsuarios()
        {
            InitializeComponent();
        }

        public class UsuarioListado
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = string.Empty;
            public string Correo { get; set; } = string.Empty;
            public string Rol { get; set; } = string.Empty;
            public bool Activo { get; set; }
        }

        // VERIFICAR PERMISOS DE ADMINISTRADOR
        private bool VerificarPermisos()
        {
            if (string.IsNullOrWhiteSpace(SesionUsuario.Token) ||
                SesionUsuario.Rol != "Administrador")
            {
                MessageBox.Show(
                    "No tiene permisos o debe iniciar sesión nuevamente.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        // HABILITAR O DESHABILITAR BOTONES
        private void HabilitarBotones(bool habilitar)
        {
            btnActualizar.Enabled = habilitar;
            btnNuevoUsuario.Enabled = habilitar;
            btnEliminarUsuario.Enabled = habilitar;
            btnVolver.Enabled = habilitar;
        }

        // CONSULTAR USUARIOS REGISTRADOS
        private async Task CargarUsuariosAsync()
        {
            if (!VerificarPermisos())
            {
                return;
            }

            try
            {
                string url =
                    ApiConfig.ObtenerUrl("api/usuarios");

                using var solicitud = new HttpRequestMessage(
                    HttpMethod.Get, url);

                solicitud.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer", SesionUsuario.Token);

                using var respuesta =
                    await clienteHttp.SendAsync(solicitud);

                if (respuesta.StatusCode ==
                    HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show(
                        "La sesión no es válida. Inicie sesión nuevamente.",
                        "Alerta Escolar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (respuesta.StatusCode ==
                    HttpStatusCode.Forbidden)
                {
                    MessageBox.Show(
                        "No tiene permisos para consultar los usuarios.",
                        "Alerta Escolar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (!respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        $"Error al consultar usuarios. Código HTTP: " +
                        $"{(int)respuesta.StatusCode}",
                        "Alerta Escolar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                var usuarios = await respuesta.Content
                    .ReadFromJsonAsync<List<UsuarioListado>>();

                dgvUsuarios.DataSource = null;

                dgvUsuarios.DataSource =
                    (usuarios ?? new List<UsuarioListado>())
                    .Select(u => new
                    {
                        u.Id,
                        u.Nombre,
                        u.Correo,
                        u.Rol,
                        Estado = u.Activo ? "Activo" : "Inactivo"
                    }).ToList();

                if (dgvUsuarios.Columns["Id"]
                    is DataGridViewColumn id)
                {
                    id.HeaderText = "ID";
                    id.FillWeight = 8;
                }

                if (dgvUsuarios.Columns["Nombre"]
                    is DataGridViewColumn nombre)
                {
                    nombre.HeaderText = "Nombre";
                    nombre.FillWeight = 22;
                }

                if (dgvUsuarios.Columns["Correo"]
                    is DataGridViewColumn correo)
                {
                    correo.HeaderText = "Correo electrónico";
                    correo.FillWeight = 30;
                }

                if (dgvUsuarios.Columns["Rol"]
                    is DataGridViewColumn rol)
                {
                    rol.HeaderText = "Rol";
                    rol.FillWeight = 30;

                    rol.DefaultCellStyle.WrapMode =
                        DataGridViewTriState.True;
                }

                if (dgvUsuarios.Columns["Estado"]
                    is DataGridViewColumn estado)
                {
                    estado.HeaderText = "Estado";
                    estado.FillWeight = 10;
                }

                dgvUsuarios.AutoSizeRowsMode =
                    DataGridViewAutoSizeRowsMode.AllCells;
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "No se pudo conectar con la API.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show(
                    "La consulta de usuarios tardó demasiado.",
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

        // CARGAR USUARIOS AL ABRIR EL FORMULARIO
        private async void FrmUsuarios_Shown(
            object sender, EventArgs e)
        {
            HabilitarBotones(false);

            try
            {
                await CargarUsuariosAsync();
            }
            finally
            {
                HabilitarBotones(true);
            }
        }

        // BOTON ACTUALIZAR
        private async void btnActualizar_Click(
            object sender, EventArgs e)
        {
            HabilitarBotones(false);

            try
            {
                await CargarUsuariosAsync();
            }
            finally
            {
                HabilitarBotones(true);
            }
        }

        // BOTON NUEVO USUARIO
        private async void btnNuevoUsuario_Click(
            object sender, EventArgs e)
        {
            if (!VerificarPermisos())
            {
                return;
            }

            HabilitarBotones(false);

            try
            {
                using (FrmNuevoUsuario formulario =
                    new FrmNuevoUsuario())
                {
                    if (formulario.ShowDialog(this) ==
                        DialogResult.OK)
                    {
                        await CargarUsuariosAsync();
                    }
                }
            }
            finally
            {
                HabilitarBotones(true);
            }
        }

        // BOTON VOLVER AL MENU
        private void btnVolver_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }

        // BOTON ELIMINAR USUARIO
        private async void btnEliminarUsuario_Click(
            object sender, EventArgs e)
        {
            // VERIFICAR PERMISOS
            if (!VerificarPermisos())
            {
                return;
            }

            // VERIFICAR USUARIO SELECCIONADO
            var fila = dgvUsuarios.CurrentRow;

            if (fila == null || fila.IsNewRow)
            {
                MessageBox.Show(
                    "Debe seleccionar un usuario del listado.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // OBTENER IDENTIFICADOR DEL USUARIO
            if (!int.TryParse(
                    fila.Cells["Id"].Value?.ToString(),
                    out int usuarioId) ||
                usuarioId <= 0)
            {
                MessageBox.Show(
                    "No se pudo identificar al usuario seleccionado.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string nombre =
                fila.Cells["Nombre"].Value?.ToString()
                ?? string.Empty;

            string correo =
                fila.Cells["Correo"].Value?.ToString()
                ?? string.Empty;

            string estado =
                fila.Cells["Estado"].Value?.ToString()
                ?? string.Empty;

            // IMPEDIR ELIMINAR LA PROPIA CUENTA
            if (usuarioId == SesionUsuario.Id)
            {
                MessageBox.Show(
                    "No puede eliminar su propia cuenta.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // VERIFICAR SI EL USUARIO YA ESTA INACTIVO
            if (estado != "Activo")
            {
                MessageBox.Show(
                    "El usuario no se encuentra activo.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // SOLICITAR CONFIRMACION
            DialogResult confirmacion = MessageBox.Show(
                $"¿Está seguro de eliminar al siguiente usuario?\n\n" +
                $"ID: {usuarioId}\n" +
                $"Nombre: {nombre}\n" +
                $"Correo: {correo}\n\n" +
                "El usuario quedará inactivo y perderá el acceso " +
                "al sistema.\n\n" +
                "Sus casos y registros históricos se conservarán.",
                "Confirmar eliminación de usuario",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmacion != DialogResult.Yes)
            {
                return;
            }

            HabilitarBotones(false);
            dgvUsuarios.Enabled = false;

            try
            {
                // PREPARAR SOLICITUD DELETE
                string url = ApiConfig.ObtenerUrl(
                    $"api/usuarios/{usuarioId}");

                using var solicitud = new HttpRequestMessage(
                    HttpMethod.Delete, url);

                // AGREGAR TOKEN JWT
                solicitud.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer", SesionUsuario.Token);

                // ENVIAR SOLICITUD A LA API
                using var respuesta =
                    await clienteHttp.SendAsync(solicitud);

                // VERIFICAR AUTENTICACION
                if (respuesta.StatusCode ==
                    HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show(
                        "La sesión no es válida. Inicie sesión nuevamente.",
                        "Alerta Escolar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // VERIFICAR AUTORIZACION
                if (respuesta.StatusCode ==
                    HttpStatusCode.Forbidden)
                {
                    MessageBox.Show(
                        "No tiene permisos para eliminar usuarios.",
                        "Alerta Escolar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // VERIFICAR USUARIO INEXISTENTE
                if (respuesta.StatusCode ==
                    HttpStatusCode.NotFound)
                {
                    MessageBox.Show(
                        "No se encontró el usuario o el servicio " +
                        "de eliminación no está disponible.",
                        "Alerta Escolar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    await CargarUsuariosAsync();

                    return;
                }

                // VERIFICAR CONFLICTOS Y RESTRICCIONES
                if (respuesta.StatusCode ==
                    HttpStatusCode.Conflict ||
                    respuesta.StatusCode ==
                    HttpStatusCode.BadRequest)
                {
                    string mensaje =
                        await respuesta.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(mensaje)
                            ? "No se pudo eliminar al usuario."
                            : mensaje,
                        "Alerta Escolar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    await CargarUsuariosAsync();

                    return;
                }

                // VERIFICAR OTROS ERRORES
                if (!respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        $"Error al eliminar usuario. Código HTTP: " +
                        $"{(int)respuesta.StatusCode}",
                        "Alerta Escolar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                // CONFIRMAR ELIMINACION LOGICA
                MessageBox.Show(
                    "Usuario eliminado correctamente.\n\n" +
                    "Su cuenta ha quedado inactiva.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ACTUALIZAR AUTOMATICAMENTE EL LISTADO
                await CargarUsuariosAsync();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "No se pudo confirmar la operación. " +
                    "Actualice el listado antes de volver a intentarlo.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show(
                    "La operación tardó demasiado. " +
                    "Actualice el listado para verificar el estado del usuario.",
                    "Alerta Escolar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                dgvUsuarios.Enabled = true;
                HabilitarBotones(true);
            }
        }
    }
}