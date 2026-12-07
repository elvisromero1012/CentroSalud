namespace CentroSalud.UI.Utilities;

public static class Tema
{
    // Paleta: verde azulado (salud y calma), fondo claro y rojo solo para peligro
    public static readonly Color Primario = Color.FromArgb(0, 121, 107);
    public static readonly Color PrimarioOscuro = Color.FromArgb(0, 89, 79);
    public static readonly Color Fondo = Color.FromArgb(244, 247, 250);
    public static readonly Color Superficie = Color.White;
    public static readonly Color Texto = Color.FromArgb(38, 50, 56);
    public static readonly Color TextoSuave = Color.FromArgb(96, 125, 139);
    public static readonly Color Borde = Color.FromArgb(224, 228, 232);
    public static readonly Color Exito = Color.FromArgb(46, 125, 50);
    public static readonly Color Peligro = Color.FromArgb(211, 47, 47);
    public static readonly Color Gris = Color.FromArgb(84, 110, 122);

    public static readonly Font FuenteNormal = new("Segoe UI", 10F);
    public static readonly Font FuenteNegrita = new("Segoe UI Semibold", 10F);
    public static readonly Font FuenteTitulo = new("Segoe UI Semibold", 16F);

    // Aspecto base de todo formulario
    public static void Aplicar(Form form)
    {
        form.Font = FuenteNormal;
        form.BackColor = Fondo;
        form.ForeColor = Texto;
    }

    // Botón plano con color; verde azulado = acción principal, gris = cancelar, rojo = eliminar
    public static Button CrearBoton(string texto, Color color)
    {
        var boton = new Button
        {
            Text = texto,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = FuenteNegrita,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(110, 36),
            Padding = new Padding(10, 0, 10, 0),
            Margin = new Padding(6),
            Cursor = Cursors.Hand
        };
        boton.FlatAppearance.BorderSize = 0;
        boton.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(color, 0.1F);
        return boton;
    }

    // Franja de título en la parte superior
    public static Panel CrearEncabezado(string titulo, string subtitulo)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Primario,
            Padding = new Padding(16, 8, 16, 8)
        };
        var lblTitulo = new Label
        {
            Text = titulo,
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = FuenteTitulo,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var lblSubtitulo = new Label
        {
            Text = subtitulo,
            Dock = DockStyle.Bottom,
            Height = 20,
            ForeColor = Color.FromArgb(224, 242, 241),
            Font = FuenteNormal
        };
        panel.Controls.Add(lblTitulo);
        panel.Controls.Add(lblSubtitulo);
        return panel;
    }

    // Tabla de dos columnas: etiqueta a la izquierda y control a la derecha
    public static TableLayoutPanel CrearFormulario(params (string Etiqueta, Control Control)[] filas)
    {
        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = filas.Length,
            Padding = new Padding(20, 16, 20, 8),
            AutoScroll = true
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));

        for (int i = 0; i < filas.Length; i++)
        {
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var etiqueta = new Label
            {
                Text = filas[i].Etiqueta,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(3, 10, 3, 10),
                ForeColor = TextoSuave
            };

            Control control = filas[i].Control;
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(3, 6, 3, 6);

            tabla.Controls.Add(etiqueta, 0, i);
            tabla.Controls.Add(control, 1, i);
        }
        return tabla;
    }

    // Aspecto de las tablas de datos
    public static void EstilizarGrid(DataGridView g)
    {
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.MultiSelect = false;
        g.RowHeadersVisible = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.BackgroundColor = Superficie;
        g.BorderStyle = BorderStyle.None;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Borde;

        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 40;
        g.ColumnHeadersDefaultCellStyle.BackColor = PrimarioOscuro;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = PrimarioOscuro;
        g.ColumnHeadersDefaultCellStyle.Font = FuenteNegrita;

        g.DefaultCellStyle.Font = FuenteNormal;
        g.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 241);
        g.DefaultCellStyle.SelectionForeColor = Texto;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 250);
        g.RowTemplate.Height = 36;

        // Propiedad que mostró el profe: las columnas llenan todo el ancho
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }
}