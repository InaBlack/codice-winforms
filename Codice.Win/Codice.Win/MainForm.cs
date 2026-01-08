using Codice.Core.Domain;
using Codice.Core.Repositories;
using Codice.Core.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Codice.Win
{
    public partial class MainForm : Form
    {
        // ===== Repositorios in-memory =====
        private readonly InMemoryRepository<Estudiante> _repoEstudiantes =
            new(getId: e => e.Id, setId: (e, id) => e.Id = id);

        private readonly InMemoryRepository<Asignatura> _repoAsignaturas =
            new(getId: a => a.Id, setId: (a, id) => a.Id = id);

        private readonly InMemoryRepository<Matricula> _repoMatriculas =
            new(getId: m => m.Id, setId: (m, id) => m.Id = id);

        private readonly InMemoryRepository<Asistencia> _repoAsistencias =
            new(getId: a => a.Id, setId: (a, id) => a.Id = id);

        private readonly InMemoryRepository<Calificacion> _repoCalificaciones =
            new(getId: c => c.Id, setId: (c, id) => c.Id = id);

        private readonly NotaService _notaService = new();

        public MainForm()
        {
            InitializeComponent();

            // Estudiantes
            InicializarGrillaEstudiantes();
            RefrescarGrillaEstudiantes();

            // Asignaturas
            InicializarGrillaAsignaturas();
            RefrescarGrillaAsignaturas();

            // Asistencia
            InicializarGrillaAsistencia();
            InicializarComboAsistenciaEstado();
            RefrescarGrillaAsistencia();

            // Calificaciones
            InicializarGrillaCalificaciones();
            RefrescarGrillaCalificaciones();

            // Reportes
            InicializarGrillaReportes();

            // Datos de apoyo (opcionales) para probar
            SeedDatosMinimos();
        }

        private void SeedDatosMinimos()
        {
            if (!_repoEstudiantes.GetAll().Any())
            {
                var e = new Estudiante { Rut = "11.111.111-1", Nombre = "Ana Pérez", Email = "ana@correo.com" };
                _repoEstudiantes.Add(e);
            }
            if (!_repoAsignaturas.GetAll().Any())
            {
                var a = new Asignatura { Codigo = "PRO101", Nombre = "Programación I", Docente = "J. Silva" };
                _repoAsignaturas.Add(a);
            }
            if (!_repoMatriculas.GetAll().Any())
            {
                var est = _repoEstudiantes.GetAll().First();
                var asig = _repoAsignaturas.GetAll().First();
                _repoMatriculas.Add(new Matricula { EstudianteId = est.Id, AsignaturaId = asig.Id, Anio = DateTime.Now.Year, Semestre = 2 });
            }
        }

        // =========================================================
        // ==================== ESTUDIANTES ========================
        // =========================================================

        private void InicializarGrillaEstudiantes()
        {
            dgvEstudiantes.AutoGenerateColumns = false;
            dgvEstudiantes.Columns.Clear();
            dgvEstudiantes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            dgvEstudiantes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "RUT", DataPropertyName = "Rut", Width = 120 });
            dgvEstudiantes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 180 });
            dgvEstudiantes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email", DataPropertyName = "Email", Width = 220 });
            dgvEstudiantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstudiantes.MultiSelect = false;
        }

        private void RefrescarGrillaEstudiantes(IEnumerable<Estudiante>? src = null)
        {
            var lista = (src ?? _repoEstudiantes.GetAll()).ToList();
            dgvEstudiantes.DataSource = null;
            dgvEstudiantes.DataSource = lista;
        }

        private bool ValidarEstudianteInputs(out string mensaje)
        {
            mensaje = string.Empty;
            if (string.IsNullOrWhiteSpace(txtRut.Text))
                mensaje = "El RUT es obligatorio.";
            else if (string.IsNullOrWhiteSpace(txtNombre.Text))
                mensaje = "El Nombre es obligatorio.";
            else if (string.IsNullOrWhiteSpace(txtEmail.Text))
                mensaje = "El Email es obligatorio.";
            else
            {
                var e = new Estudiante { Email = txtEmail.Text.Trim() };
                if (!e.ValidarEmail())
                    mensaje = "Formato de email inválido (debe contener @ y dominio).";
            }
            return string.IsNullOrEmpty(mensaje);
        }

        private void LimpiarEstudianteInputs()
        {
            txtIdEstudiante.Text = "";
            txtRut.Text = "";
            txtNombre.Text = "";
            txtEmail.Text = "";
            txtBuscar.Text = "";
        }

        private void btnNuevo_Click(object sender, EventArgs e) => LimpiarEstudianteInputs();

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarEstudianteInputs(out var msg))
                {
                    MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var idTxt = txtIdEstudiante.Text.Trim();

                if (string.IsNullOrEmpty(idTxt))
                {
                    var nuevo = new Estudiante
                    {
                        Rut = txtRut.Text.Trim(),
                        Nombre = txtNombre.Text.Trim(),
                        Email = txtEmail.Text.Trim()
                    };
                    _repoEstudiantes.Add(nuevo);
                    MessageBox.Show("Estudiante creado con éxito.", "Información");
                }
                else
                {
                    if (!int.TryParse(idTxt, out var id))
                    {
                        MessageBox.Show("Id inválido.", "Error");
                        return;
                    }

                    var existente = _repoEstudiantes.GetById(id);
                    if (existente == null)
                    {
                        MessageBox.Show("No se encontró el estudiante.", "Error");
                        return;
                    }

                    existente.Rut = txtRut.Text.Trim();
                    existente.Nombre = txtNombre.Text.Trim();
                    existente.Email = txtEmail.Text.Trim();
                    _repoEstudiantes.Update(existente);
                    MessageBox.Show("Estudiante actualizado.", "Información");
                }

                RefrescarGrillaEstudiantes();
                LimpiarEstudianteInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvEstudiantes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una fila.", "Atención");
                return;
            }
            var est = dgvEstudiantes.SelectedRows[0].DataBoundItem as Estudiante;
            if (est == null) return;

            txtIdEstudiante.Text = est.Id.ToString();
            txtRut.Text = est.Rut;
            txtNombre.Text = est.Nombre;
            txtEmail.Text = est.Email;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEstudiantes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una fila.", "Atención");
                return;
            }
            var est = dgvEstudiantes.SelectedRows[0].DataBoundItem as Estudiante;
            if (est == null) return;

            var resp = MessageBox.Show($"¿Eliminar estudiante {est.Nombre}?", "Confirmación",
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.Yes)
            {
                _repoEstudiantes.Delete(est.Id);
                RefrescarGrillaEstudiantes();
                LimpiarEstudianteInputs();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var term = txtBuscar.Text.Trim().ToLower();
            var lista = _repoEstudiantes.GetAll()
                .Where(e => e.Rut.ToLower().Contains(term) || e.Nombre.ToLower().Contains(term));
            RefrescarGrillaEstudiantes(lista);
        }

        // =========================================================
        // =============== ASIGNATURAS (CRUD) ======================
        // =========================================================

        private void InicializarGrillaAsignaturas()
        {
            dgvAsignaturas.AutoGenerateColumns = false;
            dgvAsignaturas.Columns.Clear();

            dgvAsignaturas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            dgvAsignaturas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Código", DataPropertyName = "Codigo", Width = 120 });
            dgvAsignaturas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 180 });
            dgvAsignaturas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Docente", DataPropertyName = "Docente", Width = 150 });
        }

        private void RefrescarGrillaAsignaturas(IEnumerable<Asignatura>? fuente = null)
        {
            var lista = (fuente ?? _repoAsignaturas.GetAll()).ToList();
            dgvAsignaturas.DataSource = null;
            dgvAsignaturas.DataSource = lista;
        }

        private bool ValidarAsignaturaInputs(out string msg)
        {
            msg = string.Empty;
            if (string.IsNullOrWhiteSpace(txtCodAsig.Text)) msg = "El Código es obligatorio.";
            else if (string.IsNullOrWhiteSpace(txtNomAsig.Text)) msg = "El Nombre es obligatorio.";
            else if (string.IsNullOrWhiteSpace(txtDocente.Text)) msg = "El Docente es obligatorio.";
            return string.IsNullOrEmpty(msg);
        }

        private void LimpiarAsignaturaInputs()
        {
            txtIdAsignatura.Text = "";
            txtCodAsig.Text = "";
            txtNomAsig.Text = "";
            txtDocente.Text = "";
            txtAsigBuscar.Text = "";
        }

        private void btnAsigNuevo_Click(object sender, EventArgs e) => LimpiarAsignaturaInputs();

        private void btnAsigGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarAsignaturaInputs(out var msg))
                {
                    MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var idTxt = txtIdAsignatura.Text.Trim();
                if (string.IsNullOrEmpty(idTxt))
                {
                    var nuevo = new Asignatura
                    {
                        Codigo = txtCodAsig.Text.Trim(),
                        Nombre = txtNomAsig.Text.Trim(),
                        Docente = txtDocente.Text.Trim()
                    };
                    _repoAsignaturas.Add(nuevo);
                    MessageBox.Show("Asignatura creada.", "Info");
                }
                else
                {
                    if (!int.TryParse(idTxt, out var id))
                    {
                        MessageBox.Show("Id inválido.", "Error");
                        return;
                    }
                    var existente = _repoAsignaturas.GetById(id);
                    if (existente == null)
                    {
                        MessageBox.Show("No se encontró la asignatura.", "Error");
                        return;
                    }
                    existente.Codigo = txtCodAsig.Text.Trim();
                    existente.Nombre = txtNomAsig.Text.Trim();
                    existente.Docente = txtDocente.Text.Trim();
                    _repoAsignaturas.Update(existente);
                    MessageBox.Show("Asignatura actualizada.", "Info");
                }

                RefrescarGrillaAsignaturas();
                LimpiarAsignaturaInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAsigEditar_Click(object sender, EventArgs e)
        {
            if (dgvAsignaturas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una fila.", "Atención");
                return;
            }
            var asig = dgvAsignaturas.SelectedRows[0].DataBoundItem as Asignatura;
            if (asig == null) return;

            txtIdAsignatura.Text = asig.Id.ToString();
            txtCodAsig.Text = asig.Codigo;
            txtNomAsig.Text = asig.Nombre;
            txtDocente.Text = asig.Docente;
        }

        private void btnAsigEliminar_Click(object sender, EventArgs e)
        {
            if (dgvAsignaturas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una fila.", "Atención");
                return;
            }
            var asig = dgvAsignaturas.SelectedRows[0].DataBoundItem as Asignatura;
            if (asig == null) return;

            var r = MessageBox.Show($"¿Eliminar {asig.Nombre}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                _repoAsignaturas.Delete(asig.Id);
                RefrescarGrillaAsignaturas();
                LimpiarAsignaturaInputs();
            }
        }

        private void btnAsigBuscar_Click(object sender, EventArgs e)
        {
            var t = txtAsigBuscar.Text.Trim().ToLower();
            var lista = _repoAsignaturas.GetAll()
                .Where(a => a.Codigo.ToLower().Contains(t) || a.Nombre.ToLower().Contains(t) || a.Docente.ToLower().Contains(t));
            RefrescarGrillaAsignaturas(lista);
        }

        // =========================================================
        // ================== ASISTENCIA (CRUD) ====================
        // =========================================================

        private void InicializarGrillaAsistencia()
        {
            dgvAsistencia.AutoGenerateColumns = false;
            dgvAsistencia.Columns.Clear();

            dgvAsistencia.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            dgvAsistencia.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "MatriculaId", DataPropertyName = "MatriculaId", Width = 90 });
            dgvAsistencia.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Fecha", Width = 140 });
            dgvAsistencia.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Estado", Width = 120 });
        }

        private void InicializarComboAsistenciaEstado()
        {
            cboAsistenciaEstado.Items.Clear();
            cboAsistenciaEstado.Items.AddRange(Enum.GetNames(typeof(EstadoAsistencia)));
            if (cboAsistenciaEstado.Items.Count > 0)
                cboAsistenciaEstado.SelectedIndex = 0;
        }

        private void RefrescarGrillaAsistencia(IEnumerable<Asistencia>? src = null)
        {
            var lista = (src ?? _repoAsistencias.GetAll()).ToList();
            dgvAsistencia.DataSource = null;
            dgvAsistencia.DataSource = lista;
        }

        private bool ValidarAsistenciaInputs(out string msg, out int matriculaId, out EstadoAsistencia estado)
        {
            msg = string.Empty;
            matriculaId = 0;
            estado = EstadoAsistencia.Presente;

            if (!int.TryParse(txtAsistMatriculaId.Text.Trim(), out matriculaId))
            {
                msg = "MatriculaId debe ser numérico.";
                return false;
            }
            if (_repoMatriculas.GetById(matriculaId) == null)
            {
                msg = "La matrícula no existe.";
                return false;
            }
            if (cboAsistenciaEstado.SelectedItem == null)
            {
                msg = "Selecciona un estado.";
                return false;
            }
            estado = Enum.Parse<EstadoAsistencia>(cboAsistenciaEstado.SelectedItem.ToString()!);
            return true;
        }

        private void LimpiarAsistenciaInputs()
        {
            txtAsistMatriculaId.Text = "";
            dtpAsistenciaFecha.Value = DateTime.Today;
            if (cboAsistenciaEstado.Items.Count > 0) cboAsistenciaEstado.SelectedIndex = 0;
            txtAsistBuscar.Text = "";
        }

        private void btnAsistNuevo_Click(object sender, EventArgs e) => LimpiarAsistenciaInputs();

        private void btnAsistGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarAsistenciaInputs(out var msg, out var matId, out var estado))
                {
                    MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var nueva = new Asistencia
                {
                    MatriculaId = matId,
                    Fecha = dtpAsistenciaFecha.Value.Date,
                    Estado = estado
                };
                _repoAsistencias.Add(nueva);
                MessageBox.Show("Asistencia registrada.", "Info");

                RefrescarGrillaAsistencia();
                LimpiarAsistenciaInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAsistEditar_Click(object sender, EventArgs e)
        {
            if (dgvAsistencia.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una fila.", "Atención");
                return;
            }

            var a = dgvAsistencia.SelectedRows[0].DataBoundItem as Asistencia;
            if (a == null) return;

            txtAsistMatriculaId.Text = a.MatriculaId.ToString();
            dtpAsistenciaFecha.Value = a.Fecha;
            cboAsistenciaEstado.SelectedItem = a.Estado.ToString();

            _repoAsistencias.Delete(a.Id);
        }

        private void btnAsistEliminar_Click(object sender, EventArgs e)
        {
            if (dgvAsistencia.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una fila.", "Atención");
                return;
            }
            var a = dgvAsistencia.SelectedRows[0].DataBoundItem as Asistencia;
            if (a == null) return;

            var r = MessageBox.Show($"¿Eliminar asistencia {a.Id} del {a.Fecha:yyyy-MM-dd}?", "Confirmación",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                _repoAsistencias.Delete(a.Id);
                RefrescarGrillaAsistencia();
                LimpiarAsistenciaInputs();
            }
        }

        private void btnAsistBuscar_Click(object sender, EventArgs e)
        {
            var t = txtAsistBuscar.Text.Trim().ToLower();
            var lista = _repoAsistencias.GetAll()
                .Where(a => a.MatriculaId.ToString().Contains(t) || a.Fecha.ToString("yyyy-MM-dd").Contains(t));
            RefrescarGrillaAsistencia(lista);
        }

        // Handlers vacíos por si quedaron enganchados en el Diseñador:
        private void dtpAsistenciaFecha_ValueChanged(object sender, EventArgs e) { }
        private void cboAsistenciaEstado_SelectedIndexChanged(object sender, EventArgs e) { }

        // =========================================================
        // ================ CALIFICACIONES (CRUD) ==================
        // =========================================================

        private void InicializarGrillaCalificaciones()
        {
            dgvCalificaciones.AutoGenerateColumns = false;
            dgvCalificaciones.Columns.Clear();

            dgvCalificaciones.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            dgvCalificaciones.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "MatriculaId", DataPropertyName = "MatriculaId", Width = 90 });
            dgvCalificaciones.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Evaluación", DataPropertyName = "Evaluacion", Width = 160 });
            dgvCalificaciones.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nota", DataPropertyName = "Nota", Width = 80 });
        }

        private void RefrescarGrillaCalificaciones(IEnumerable<Calificacion>? src = null)
        {
            var lista = (src ?? _repoCalificaciones.GetAll()).ToList();
            dgvCalificaciones.DataSource = null;
            dgvCalificaciones.DataSource = lista;
        }

        private bool ValidarCalificacionInputs(out string msg, out int matId, out string eval, out decimal nota)
        {
            msg = string.Empty;
            matId = 0; eval = ""; nota = 0m;

            if (!int.TryParse(txtCalMatriculaId.Text.Trim(), out matId))
            {
                msg = "MatriculaId debe ser numérico.";
                return false;
            }
            if (_repoMatriculas.GetById(matId) == null)
            {
                msg = "La matrícula no existe.";
                return false;
            }
            eval = txtCalEvaluacion.Text.Trim();
            if (string.IsNullOrWhiteSpace(eval))
            {
                msg = "La evaluación es obligatoria.";
                return false;
            }
            if (!decimal.TryParse(txtCalNota.Text.Trim().Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out nota))
            {
                msg = "La nota debe ser numérica (usa 4.5).";
                return false;
            }
            if (!_notaService.EsNotaValida(nota))
            {
                msg = "La nota debe estar entre 1.0 y 7.0.";
                return false;
            }
            return true;
        }

        private void LimpiarCalificacionInputs()
        {
            txtCalMatriculaId.Text = "";
            txtCalEvaluacion.Text = "";
            txtCalNota.Text = "";
            txtCalBuscar.Text = "";
            lblCalPromedio.Text = "Promedio: -";
        }

        private void btnCalNuevo_Click(object sender, EventArgs e) => LimpiarCalificacionInputs();

        private void btnCalGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCalificacionInputs(out var msg, out var matId, out var eval, out var nota))
                {
                    MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var nueva = new Calificacion { MatriculaId = matId, Evaluacion = eval, Nota = nota };
                _repoCalificaciones.Add(nueva);
                MessageBox.Show("Calificación guardada.", "Info");

                RefrescarGrillaCalificaciones();
                LimpiarCalificacionInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCalEditar_Click(object sender, EventArgs e)
        {
            if (dgvCalificaciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una fila.", "Atención");
                return;
            }
            var c = dgvCalificaciones.SelectedRows[0].DataBoundItem as Calificacion;
            if (c == null) return;

            txtCalMatriculaId.Text = c.MatriculaId.ToString();
            txtCalEvaluacion.Text = c.Evaluacion;
            txtCalNota.Text = c.Nota.ToString(System.Globalization.CultureInfo.InvariantCulture);

            _repoCalificaciones.Delete(c.Id);
        }

        private void btnCalEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCalificaciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una fila.", "Atención");
                return;
            }
            var c = dgvCalificaciones.SelectedRows[0].DataBoundItem as Calificacion;
            if (c == null) return;

            var r = MessageBox.Show($"¿Eliminar calificación {c.Evaluacion}?", "Confirmación",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                _repoCalificaciones.Delete(c.Id);
                RefrescarGrillaCalificaciones();
                LimpiarCalificacionInputs();
            }
        }

        private void btnCalBuscar_Click(object sender, EventArgs e)
        {
            var t = txtCalBuscar.Text.Trim().ToLower();
            var lista = _repoCalificaciones.GetAll()
                .Where(c => c.MatriculaId.ToString().Contains(t) || c.Evaluacion.ToLower().Contains(t));
            RefrescarGrillaCalificaciones(lista);
        }

        private void btnCalPromedio_Click(object sender, EventArgs e)
        {
            var actual = dgvCalificaciones.DataSource as List<Calificacion>;
            var prom = _notaService.CalcularPromedio(actual ?? Enumerable.Empty<Calificacion>());
            lblCalPromedio.Text = $"Promedio: {prom:0.00}";
        }

        // =========================================================
        // ===================== REPORTES ==========================
        // =========================================================

        private void InicializarGrillaReportes()
        {
            dgvReportes.AutoGenerateColumns = false;
            dgvReportes.Columns.Clear();
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estudiante", DataPropertyName = "Estudiante", Width = 180 });
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Asignatura", DataPropertyName = "Asignatura", Width = 160 });
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Promedio", DataPropertyName = "Promedio", Width = 90 });
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Asistencias", DataPropertyName = "Asistencias", Width = 90 });
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ausencias", DataPropertyName = "Ausencias", Width = 90 });
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Justificados", DataPropertyName = "Justificados", Width = 90 });
        }

        private void btnRepGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                int? filtroEstudiante = null;
                if (int.TryParse(txtRepEstId.Text.Trim(), out var estId))
                    filtroEstudiante = estId;

                var query =
                    from m in _repoMatriculas.GetAll()
                    join est in _repoEstudiantes.GetAll() on m.EstudianteId equals est.Id
                    join asig in _repoAsignaturas.GetAll() on m.AsignaturaId equals asig.Id
                    let califs = _repoCalificaciones.GetAll().Where(c => c.MatriculaId == m.Id)
                    let prom = _notaService.CalcularPromedio(califs)
                    let asists = _repoAsistencias.GetAll().Where(a => a.MatriculaId == m.Id)
                    let cntP = asists.Count(a => a.Estado == EstadoAsistencia.Presente)
                    let cntA = asists.Count(a => a.Estado == EstadoAsistencia.Ausente)
                    let cntJ = asists.Count(a => a.Estado == EstadoAsistencia.Justificado)
                    select new
                    {
                        Estudiante = est.Nombre,
                        Asignatura = asig.Nombre,
                        Promedio = prom,
                        Asistencias = cntP,
                        Ausencias = cntA,
                        Justificados = cntJ
                    };

                if (filtroEstudiante.HasValue)
                    query = query.Where(r => _repoEstudiantes.GetAll().Any(e => e.Nombre == r.Estudiante && e.Id == filtroEstudiante.Value));

                var lista = query.ToList();
                dgvReportes.DataSource = null;
                dgvReportes.DataSource = lista;

                if (!lista.Any())
                    MessageBox.Show("Sin datos para el criterio indicado.", "Reporte", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =================== Exportar CSV ========================

        private void btnRepExportar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReportes.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos para exportar.", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var sfd = new SaveFileDialog
                {
                    Title = "Exportar reporte a CSV",
                    Filter = "CSV (*.csv)|*.csv",
                    FileName = $"reporte_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                    OverwritePrompt = true,
                    AddExtension = true
                };

                if (sfd.ShowDialog() != DialogResult.OK) return;

                ExportDataGridViewToCsv(dgvReportes, sfd.FileName, ';');  // separador ';' recomendado en es-CL
                MessageBox.Show("Exportación completada.", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al exportar: {ex.Message}", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportDataGridViewToCsv(DataGridView grid, string filePath, char separator = ';')
        {
            var sb = new StringBuilder();

            // Encabezados
            var headers = new List<string>();
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Visible)
                    headers.Add(CsvEscape(col.HeaderText, separator));
            }
            sb.AppendLine(string.Join(separator, headers));

            // Filas
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;

                var cells = new List<string>();
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (!col.Visible) continue;

                    var val = row.Cells[col.Index].Value;
                    var text = val?.ToString() ?? string.Empty;
                    cells.Add(CsvEscape(text, separator));
                }
                sb.AppendLine(string.Join(separator, cells));
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)); // con BOM
        }

        private string CsvEscape(string input, char separator)
        {
            if (input == null) return string.Empty;

            bool mustQuote = input.Contains(separator)
                             || input.Contains('"')
                             || input.Contains('\n')
                             || input.Contains('\r');

            if (!mustQuote) return input;

            var escaped = input.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
    }
}
