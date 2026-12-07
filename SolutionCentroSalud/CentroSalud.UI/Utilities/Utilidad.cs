namespace CentroSalud.UI.Utilities;

public class Utilidad
{
    private readonly DataGridView _dataGridView;

    public Utilidad(DataGridView dataGridView)
    {
        _dataGridView = dataGridView;
    }

    // Agrega una columna de imagen (para los iconos de editar y eliminar)
    public void AgregarColumnaImagenDinamica(string nombreColumna)
    {
        var columna = new DataGridViewImageColumn
        {
            Name = nombreColumna,
            HeaderText = "",
            ImageLayout = DataGridViewImageCellLayout.Zoom,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            Width = 45,
            Resizable = DataGridViewTriState.False
        };
        columna.DefaultCellStyle.NullValue = null;
        _dataGridView.Columns.Add(columna);
    }

    // Pone una imagen (ruta relativa a la carpeta del programa) en una celda
    public void AgregarImagenDesdeArchivo(string rutaImagen, int indiceFila, string nombreColumna)
    {
        string rutaCompleta = Path.Combine(Application.StartupPath, rutaImagen);

        if (File.Exists(rutaCompleta))
        {
            using (Image original = Image.FromFile(rutaCompleta))
            {
                _dataGridView.Rows[indiceFila].Cells[nombreColumna].Value = new Bitmap(original);
            }
        }
        else
        {
            _dataGridView.Rows[indiceFila].Cells[nombreColumna].Value = null;
        }
    }
}