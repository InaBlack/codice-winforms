using System;
using System.Drawing;
using System.Windows.Forms;

namespace Codice.Win
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Tab principal
        private TabControl tabControl1;

        // --- Estudiantes
        private TabPage tabEstudiantes;
        private DataGridView dgvEstudiantes;
        private TextBox txtRut;
        private TextBox txtNombre;
        private TextBox txtEmail;
        private TextBox txtIdEstudiante;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private TextBox txtBuscar;
        private Button btnBuscar;

        // --- Asignaturas
        private TabPage tabAsignaturas;
        private DataGridView dgvAsignaturas;
        private Label lblIdAsig;
        private TextBox txtIdAsignatura;
        private Label lblCodAsig;
        private TextBox txtCodAsig;
        private Label lblNomAsig;
        private TextBox txtNomAsig;
        private Label lblDocente;
        private TextBox txtDocente;
        private Button btnAsigNuevo;
        private Button btnAsigGuardar;
        private Button btnAsigEditar;
        private Button btnAsigEliminar;
        private TextBox txtAsigBuscar;
        private Button btnAsigBuscar;

        // --- Asistencia
        private TabPage tabAsistencia;
        private DataGridView dgvAsistencia;
        private Label lblAsistMatriculaId;
        private Label lblAsistFecha;
        private Label lblAsistEstado;
        private TextBox txtAsistMatriculaId;
        private DateTimePicker dtpAsistenciaFecha;
        private ComboBox cboAsistenciaEstado;
        private Button btnAsistNuevo;
        private Button btnAsistGuardar;
        private Button btnAsistEditar;
        private Button btnAsistEliminar;
        private Button btnAsistBuscar;
        private TextBox txtAsistBuscar;

        // --- Calificaciones
        private TabPage tabCalificaciones;
        private DataGridView dgvCalificaciones;
        private Label lblCalMatriculaId;
        private Label lblCalEvaluacion;
        private Label lblCalNota;
        private Label lblCalPromedio;
        private TextBox txtCalMatriculaId;
        private TextBox txtCalEvaluacion;
        private TextBox txtCalNota;
        private Button btnCalNuevo;
        private Button btnCalGuardar;
        private Button btnCalEditar;
        private Button btnCalEliminar;
        private Button btnCalPromedio;
        private TextBox txtCalBuscar;
        private Button btnCalBuscar;

        // --- Reportes
        private TabPage tabReportes;
        private DataGridView dgvReportes;
        private Label lblRepEstId;
        private TextBox txtRepEstId;
        private Button btnRepGenerar;
        private Label lblRepAsigId;
        private TextBox txtRepAsigId;
        private Button btnRepExportar;
        private Label lblRepInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            tabControl1 = new TabControl();
            tabEstudiantes = new TabPage();
            dgvEstudiantes = new DataGridView();
            txtRut = new TextBox();
            txtNombre = new TextBox();
            txtEmail = new TextBox();
            txtIdEstudiante = new TextBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            txtBuscar = new TextBox();
            btnBuscar = new Button();

            tabAsignaturas = new TabPage();
            dgvAsignaturas = new DataGridView();
            lblIdAsig = new Label();
            txtIdAsignatura = new TextBox();
            lblCodAsig = new Label();
            txtCodAsig = new TextBox();
            lblNomAsig = new Label();
            txtNomAsig = new TextBox();
            lblDocente = new Label();
            txtDocente = new TextBox();
            btnAsigNuevo = new Button();
            btnAsigGuardar = new Button();
            btnAsigEditar = new Button();
            btnAsigEliminar = new Button();
            txtAsigBuscar = new TextBox();
            btnAsigBuscar = new Button();

            tabAsistencia = new TabPage();
            dgvAsistencia = new DataGridView();
            lblAsistMatriculaId = new Label();
            lblAsistFecha = new Label();
            lblAsistEstado = new Label();
            txtAsistMatriculaId = new TextBox();
            dtpAsistenciaFecha = new DateTimePicker();
            cboAsistenciaEstado = new ComboBox();
            btnAsistNuevo = new Button();
            btnAsistGuardar = new Button();
            btnAsistEditar = new Button();
            btnAsistEliminar = new Button();
            btnAsistBuscar = new Button();
            txtAsistBuscar = new TextBox();

            tabCalificaciones = new TabPage();
            dgvCalificaciones = new DataGridView();
            lblCalMatriculaId = new Label();
            lblCalEvaluacion = new Label();
            lblCalNota = new Label();
            lblCalPromedio = new Label();
            txtCalMatriculaId = new TextBox();
            txtCalEvaluacion = new TextBox();
            txtCalNota = new TextBox();
            btnCalNuevo = new Button();
            btnCalGuardar = new Button();
            btnCalEditar = new Button();
            btnCalEliminar = new Button();
            btnCalPromedio = new Button();
            txtCalBuscar = new TextBox();
            btnCalBuscar = new Button();

            tabReportes = new TabPage();
            dgvReportes = new DataGridView();
            lblRepEstId = new Label();
            txtRepEstId = new TextBox();
            btnRepGenerar = new Button();
            lblRepAsigId = new Label();
            txtRepAsigId = new TextBox();
            btnRepExportar = new Button();
            lblRepInfo = new Label();

            // =========================================
            // TabControl
            // =========================================
            tabControl1.Controls.Add(tabEstudiantes);
            tabControl1.Controls.Add(tabAsignaturas);
            tabControl1.Controls.Add(tabAsistencia);
            tabControl1.Controls.Add(tabCalificaciones);
            tabControl1.Controls.Add(tabReportes);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1116, 377);
            tabControl1.TabIndex = 0;

            // =========================================
            // TAB: Estudiantes
            // =========================================
            tabEstudiantes.Text = "Estudiantes";
            tabEstudiantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabEstudiantes.UseVisualStyleBackColor = true;

            dgvEstudiantes.Location = new Point(10, 10);
            dgvEstudiantes.Size = new Size(640, 220);
            dgvEstudiantes.RowHeadersWidth = 51;
            dgvEstudiantes.ColumnHeadersHeight = 29;

            txtIdEstudiante.Location = new Point(10, 240);
            txtIdEstudiante.Size = new Size(60, 27);
            txtIdEstudiante.PlaceholderText = "Id (auto)";
            txtIdEstudiante.ReadOnly = true;

            txtRut.Location = new Point(80, 240);
            txtRut.Size = new Size(140, 27);
            txtRut.PlaceholderText = "RUT";

            txtNombre.Location = new Point(230, 240);
            txtNombre.Size = new Size(170, 27);
            txtNombre.PlaceholderText = "Nombre";

            txtEmail.Location = new Point(410, 240);
            txtEmail.Size = new Size(240, 27);
            txtEmail.PlaceholderText = "Email";

            btnNuevo.Location = new Point(10, 280);
            btnNuevo.Size = new Size(75, 29);
            btnNuevo.Text = "Nuevo";
            btnNuevo.Click += btnNuevo_Click;

            btnGuardar.Location = new Point(100, 280);
            btnGuardar.Size = new Size(75, 29);
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;

            btnEditar.Location = new Point(200, 280);
            btnEditar.Size = new Size(75, 29);
            btnEditar.Text = "Editar";
            btnEditar.Click += btnEditar_Click;

            btnEliminar.Location = new Point(280, 280);
            btnEliminar.Size = new Size(75, 29);
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;

            txtBuscar.Location = new Point(380, 282);
            txtBuscar.Size = new Size(190, 27);
            txtBuscar.PlaceholderText = "RUT o Nombre...";

            btnBuscar.Location = new Point(580, 280);
            btnBuscar.Size = new Size(75, 29);
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;

            tabEstudiantes.Controls.AddRange(new Control[]
            {
                dgvEstudiantes, txtIdEstudiante, txtRut, txtNombre, txtEmail,
                btnNuevo, btnGuardar, btnEditar, btnEliminar, txtBuscar, btnBuscar
            });

            // =========================================
            // TAB: Asignaturas
            // =========================================
            tabAsignaturas.Text = "Asignaturas";
            tabAsignaturas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabAsignaturas.UseVisualStyleBackColor = true;

            dgvAsignaturas.Dock = DockStyle.Top;
            dgvAsignaturas.RowHeadersWidth = 51;
            dgvAsignaturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsignaturas.Size = new Size(1108, 220);

            lblIdAsig.Location = new Point(10, 240);
            lblIdAsig.AutoSize = true;
            lblIdAsig.Text = "Id";

            txtIdAsignatura.Location = new Point(50, 236);
            txtIdAsignatura.Size = new Size(50, 27);
            txtIdAsignatura.ReadOnly = true;

            lblCodAsig.Location = new Point(110, 240);
            lblCodAsig.AutoSize = true;
            lblCodAsig.Text = "Código";

            txtCodAsig.Location = new Point(170, 236);
            txtCodAsig.Size = new Size(120, 27);
            txtCodAsig.PlaceholderText = "Código";

            lblNomAsig.Location = new Point(300, 240);
            lblNomAsig.AutoSize = true;
            lblNomAsig.Text = "Nombre";

            txtNomAsig.Location = new Point(360, 236);
            txtNomAsig.Size = new Size(170, 27);
            txtNomAsig.PlaceholderText = "Nombre";

            lblDocente.Location = new Point(540, 240);
            lblDocente.AutoSize = true;
            lblDocente.Text = "Docente";

            txtDocente.Location = new Point(605, 236);
            txtDocente.Size = new Size(170, 27);
            txtDocente.PlaceholderText = "Docente";

            btnAsigNuevo.Location = new Point(10, 275);
            btnAsigNuevo.Size = new Size(75, 27);
            btnAsigNuevo.Text = "Nuevo";
            btnAsigNuevo.Click += btnAsigNuevo_Click;

            btnAsigGuardar.Location = new Point(90, 275);
            btnAsigGuardar.Size = new Size(75, 27);
            btnAsigGuardar.Text = "Guardar";
            btnAsigGuardar.Click += btnAsigGuardar_Click;

            btnAsigEditar.Location = new Point(170, 275);
            btnAsigEditar.Size = new Size(75, 27);
            btnAsigEditar.Text = "Editar";
            btnAsigEditar.Click += btnAsigEditar_Click;

            btnAsigEliminar.Location = new Point(250, 275);
            btnAsigEliminar.Size = new Size(75, 27);
            btnAsigEliminar.Text = "Eliminar";
            btnAsigEliminar.Click += btnAsigEliminar_Click;

            txtAsigBuscar.Location = new Point(340, 277);
            txtAsigBuscar.Size = new Size(220, 27);
            txtAsigBuscar.PlaceholderText = "Código o nombre...";

            btnAsigBuscar.Location = new Point(570, 275);
            btnAsigBuscar.Size = new Size(75, 27);
            btnAsigBuscar.Text = "Buscar";
            btnAsigBuscar.Click += btnAsigBuscar_Click;

            tabAsignaturas.Controls.AddRange(new Control[]
            {
                dgvAsignaturas, lblIdAsig, txtIdAsignatura, lblCodAsig, txtCodAsig,
                lblNomAsig, txtNomAsig, lblDocente, txtDocente,
                btnAsigNuevo, btnAsigGuardar, btnAsigEditar, btnAsigEliminar,
                txtAsigBuscar, btnAsigBuscar
            });

            // =========================================
            // TAB: Asistencia
            // =========================================
            tabAsistencia.Text = "Asistencia";
            tabAsistencia.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabAsistencia.UseVisualStyleBackColor = true;

            dgvAsistencia.Dock = DockStyle.Top;
            dgvAsistencia.RowHeadersWidth = 51;
            dgvAsistencia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsistencia.Size = new Size(1108, 220);

            lblAsistMatriculaId.Location = new Point(10, 240);
            lblAsistMatriculaId.AutoSize = true;
            lblAsistMatriculaId.Text = "Matrícula ID";

            txtAsistMatriculaId.Location = new Point(95, 236);
            txtAsistMatriculaId.Size = new Size(60, 27);

            lblAsistFecha.Location = new Point(170, 240);
            lblAsistFecha.AutoSize = true;
            lblAsistFecha.Text = "Fecha";

            dtpAsistenciaFecha.Location = new Point(220, 236);
            dtpAsistenciaFecha.Size = new Size(150, 27);
            dtpAsistenciaFecha.ValueChanged += dtpAsistenciaFecha_ValueChanged; // handler vacío en MainForm.cs

            lblAsistEstado.Location = new Point(380, 240);
            lblAsistEstado.AutoSize = true;
            lblAsistEstado.Text = "Estado";

            cboAsistenciaEstado.Location = new Point(440, 236);
            cboAsistenciaEstado.Size = new Size(140, 28);
            cboAsistenciaEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAsistenciaEstado.Items.AddRange(new object[] { "Presente", "Ausente", "Justificado" });
            cboAsistenciaEstado.SelectedIndexChanged += cboAsistenciaEstado_SelectedIndexChanged; // handler vacío en MainForm.cs

            btnAsistNuevo.Location = new Point(10, 275);
            btnAsistNuevo.Size = new Size(75, 27);
            btnAsistNuevo.Text = "Nuevo";
            btnAsistNuevo.Click += btnAsistNuevo_Click;

            btnAsistGuardar.Location = new Point(90, 275);
            btnAsistGuardar.Size = new Size(75, 27);
            btnAsistGuardar.Text = "Guardar";
            btnAsistGuardar.Click += btnAsistGuardar_Click;

            btnAsistEditar.Location = new Point(170, 275);
            btnAsistEditar.Size = new Size(75, 27);
            btnAsistEditar.Text = "Editar";
            btnAsistEditar.Click += btnAsistEditar_Click;

            btnAsistEliminar.Location = new Point(250, 275);
            btnAsistEliminar.Size = new Size(75, 27);
            btnAsistEliminar.Text = "Eliminar";
            btnAsistEliminar.Click += btnAsistEliminar_Click;

            txtAsistBuscar.Location = new Point(340, 277);
            txtAsistBuscar.Size = new Size(220, 27);
            txtAsistBuscar.PlaceholderText = "Matrícula o fecha...";

            btnAsistBuscar.Location = new Point(570, 275);
            btnAsistBuscar.Size = new Size(94, 29);
            btnAsistBuscar.Text = "Buscar";
            btnAsistBuscar.Click += btnAsistBuscar_Click;

            tabAsistencia.Controls.AddRange(new Control[]
            {
                dgvAsistencia, lblAsistMatriculaId, txtAsistMatriculaId,
                lblAsistFecha, dtpAsistenciaFecha, lblAsistEstado, cboAsistenciaEstado,
                btnAsistNuevo, btnAsistGuardar, btnAsistEditar, btnAsistEliminar,
                txtAsistBuscar, btnAsistBuscar
            });

            // =========================================
            // TAB: Calificaciones
            // =========================================
            tabCalificaciones.Text = "Calificaciones";
            tabCalificaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabCalificaciones.UseVisualStyleBackColor = true;

            dgvCalificaciones.Dock = DockStyle.Top;
            dgvCalificaciones.RowHeadersWidth = 51;
            dgvCalificaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCalificaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCalificaciones.MultiSelect = false;
            dgvCalificaciones.Size = new Size(1108, 220);

            lblCalMatriculaId.Location = new Point(10, 240);
            lblCalMatriculaId.AutoSize = true;
            lblCalMatriculaId.Text = "Matrícula ID";

            txtCalMatriculaId.Location = new Point(95, 236);
            txtCalMatriculaId.Size = new Size(60, 27);

            lblCalEvaluacion.Location = new Point(170, 240);
            lblCalEvaluacion.AutoSize = true;
            lblCalEvaluacion.Text = "Evaluación";

            txtCalEvaluacion.Location = new Point(245, 236);
            txtCalEvaluacion.Size = new Size(160, 27);

            lblCalNota.Location = new Point(415, 240);
            lblCalNota.AutoSize = true;
            lblCalNota.Text = "Nota";

            txtCalNota.Location = new Point(460, 236);
            txtCalNota.Size = new Size(60, 27);
            txtCalNota.MaxLength = 4;
            txtCalNota.TextAlign = HorizontalAlignment.Center;

            lblCalPromedio.Location = new Point(530, 240);
            lblCalPromedio.AutoSize = true;
            lblCalPromedio.ForeColor = Color.MidnightBlue;
            lblCalPromedio.Text = "Promedio: -";

            btnCalNuevo.Location = new Point(10, 275);
            btnCalNuevo.Size = new Size(75, 27);
            btnCalNuevo.Text = "Nuevo";
            btnCalNuevo.Click += btnCalNuevo_Click;

            btnCalGuardar.Location = new Point(90, 275);
            btnCalGuardar.Size = new Size(75, 27);
            btnCalGuardar.Text = "Guardar";
            btnCalGuardar.Click += btnCalGuardar_Click;

            btnCalEditar.Location = new Point(170, 275);
            btnCalEditar.Size = new Size(75, 27);
            btnCalEditar.Text = "Editar";
            btnCalEditar.Click += btnCalEditar_Click;

            btnCalEliminar.Location = new Point(250, 275);
            btnCalEliminar.Size = new Size(75, 27);
            btnCalEliminar.Text = "Eliminar";
            btnCalEliminar.Click += btnCalEliminar_Click;

            btnCalPromedio.Location = new Point(340, 275);
            btnCalPromedio.Size = new Size(130, 27);
            btnCalPromedio.Text = "Calcular Promedio";
            btnCalPromedio.BackColor = Color.LightSteelBlue;
            btnCalPromedio.UseVisualStyleBackColor = false;
            btnCalPromedio.Click += btnCalPromedio_Click;

            txtCalBuscar.Location = new Point(480, 277);
            txtCalBuscar.Size = new Size(160, 27);
            txtCalBuscar.PlaceholderText = "Evaluación o matrícula...";

            btnCalBuscar.Location = new Point(650, 275);
            btnCalBuscar.Size = new Size(75, 27);
            btnCalBuscar.Text = "Buscar";
            btnCalBuscar.Click += btnCalBuscar_Click;

            tabCalificaciones.Controls.AddRange(new Control[]
            {
                dgvCalificaciones, lblCalMatriculaId, txtCalMatriculaId,
                lblCalEvaluacion, txtCalEvaluacion, lblCalNota, txtCalNota,
                lblCalPromedio, btnCalNuevo, btnCalGuardar, btnCalEditar,
                btnCalEliminar, btnCalPromedio, txtCalBuscar, btnCalBuscar
            });

            // =========================================
            // TAB: Reportes
            // =========================================
            tabReportes.Text = "Reportes";
            tabReportes.UseVisualStyleBackColor = true;

            dgvReportes.Dock = DockStyle.Top;
            dgvReportes.RowHeadersWidth = 51;
            dgvReportes.ReadOnly = true;
            dgvReportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportes.Size = new Size(1108, 220);

            lblRepEstId.Location = new Point(10, 240);
            lblRepEstId.AutoSize = true;
            lblRepEstId.Text = "Estudiante ID";

            txtRepEstId.Location = new Point(110, 236);
            txtRepEstId.Size = new Size(60, 27);
            txtRepEstId.MaxLength = 8;
            txtRepEstId.TextAlign = HorizontalAlignment.Center;

            btnRepGenerar.Location = new Point(176, 236);
            btnRepGenerar.Size = new Size(120, 27);
            btnRepGenerar.Text = "Generar reporte";
            btnRepGenerar.Click += btnRepGenerar_Click;

            lblRepAsigId.Location = new Point(10, 270);
            lblRepAsigId.AutoSize = true;
            lblRepAsigId.Text = "Asignatura ID";

            txtRepAsigId.Location = new Point(110, 266);
            txtRepAsigId.Size = new Size(60, 27);

            btnRepExportar.Location = new Point(176, 265);
            btnRepExportar.Size = new Size(120, 27);
            btnRepExportar.Text = "Exportar CSV";
            btnRepExportar.Click += btnRepExportar_Click;

            lblRepInfo.Location = new Point(300, 240);
            lblRepInfo.AutoSize = true;
            lblRepInfo.ForeColor = Color.DimGray;
            lblRepInfo.Text = "“Sin datos para el criterio indicado.”";
            lblRepInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            tabReportes.Controls.AddRange(new Control[]
            {
                dgvReportes, lblRepEstId, txtRepEstId, btnRepGenerar,
                lblRepAsigId, txtRepAsigId, btnRepExportar, lblRepInfo
            });

            // =========================================
            // FORM
            // =========================================
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1116, 377);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Text = "Codice - Gestión Académica (WinForms)";
            StartPosition = FormStartPosition.CenterScreen;
        }
    }
}

