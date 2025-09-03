using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Gestor_tareas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class Tarea
        {
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public string Descripcion { get; set; }
            public DateTime Fecha { get; set; }
            public string Lugar { get; set; }
            public string Estado { get; set; }
        }
        List<Tarea> listaTareas = new List<Tarea>();
        private void ActualizarGrid()
        {
            dgvTareas.DataSource = null;
            dgvTareas.DataSource = listaTareas;
        }
        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Tarea nueva = new Tarea()
            {
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                Fecha = dtpFecha.Value,
                Lugar = txtLugar.Text,
                Estado = cmbEstado.SelectedItem.ToString()
            };

            listaTareas.Add(nueva);
            ActualizarGrid();
            MessageBox.Show("Tarea agregada correctamente.");
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.SelectedRows.Count > 0)
            {
                int index = dgvTareas.SelectedRows[0].Index;
                listaTareas[index].Codigo = txtCodigo.Text;
                listaTareas[index].Nombre = txtNombre.Text;
                listaTareas[index].Descripcion = txtDescripcion.Text;
                listaTareas[index].Fecha = dtpFecha.Value;
                listaTareas[index].Lugar = txtLugar.Text;
                listaTareas[index].Estado = cmbEstado.SelectedItem.ToString();

                ActualizarGrid();
                MessageBox.Show("Tarea editada correctamente.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.SelectedRows.Count > 0)
            {
                int index = dgvTareas.SelectedRows[0].Index;
                listaTareas.RemoveAt(index);
                ActualizarGrid();
                MessageBox.Show("Tarea eliminada correctamente.");
            }
        }

        private void dgvTareas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCodigo.Text = dgvTareas.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtNombre.Text = dgvTareas.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtDescripcion.Text = dgvTareas.Rows[e.RowIndex].Cells[2].Value.ToString();
                dtpFecha.Value = (DateTime)dgvTareas.Rows[e.RowIndex].Cells[3].Value;
                txtLugar.Text = dgvTareas.Rows[e.RowIndex].Cells[4].Value.ToString();
                cmbEstado.SelectedItem = dgvTareas.Rows[e.RowIndex].Cells[5].Value.ToString();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string codigo = txtBuscarCodigo.Text.Trim();
            var tarea = listaTareas.FirstOrDefault(t => t.Codigo == codigo);

            if (tarea != null)
            {
        
                txtNombre.Text = tarea.Nombre;
                txtDescripcion.Text = tarea.Descripcion;
                dtpFecha.Value = tarea.Fecha;
                txtLugar.Text = tarea.Lugar;
                cmbEstado.SelectedItem = tarea.Estado;

                // Mostrar tarea encontrada en el DataGridView
                dgvTareas2.DataSource = new List<Tarea> { tarea };
            }
            else
            {
                MessageBox.Show("Tarea no encontrada.");
                dgvTareas2.DataSource = null; // Limpia la tabla si no se encuentra nada
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string estadoSeleccionado = cmbBuscarEstado.SelectedItem?.ToString();

            var tareasFiltradas = listaTareas
                .Where(t => t.Estado.Equals(estadoSeleccionado, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Muestra en un DataGridView o ListBox
            dgvTareas2.DataSource = tareasFiltradas;
        }

        private void btnBuscarFechas_Click(object sender, EventArgs e)
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            var tareasFiltradas = listaTareas
                .Where(t => t.Fecha.Date >= desde && t.Fecha.Date <= hasta)
                .ToList();

            dgvTareas2.DataSource = tareasFiltradas;
        }
    }
}
