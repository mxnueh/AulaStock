using CalculadoraWF.Entities;
using CalculadoraWF.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CalculadoraWF
{
    public partial class AddMaterial : Form
    {
        private readonly MaterialApiClient apiClient;
        private readonly Material? materialBeingEdited;

        public AddMaterial() : this(new MaterialApiClient())
        {
        }

        // La validación se hace en la capa de negocio (servidor); aquí solo se envían los datos.
        private async void button1_Click(object sender, EventArgs e)
        {
            int.TryParse(minimumExistence.SelectedItem?.ToString(), out var minimum);
            int.TryParse(maximumExistence.SelectedItem?.ToString(), out var maximum);

            var material = new Material(
                materialBeingEdited?.Id ?? 0,
                nameBox.Text,
                descriptionBox.Text,
                categoryMaterial.SelectedItem?.ToString() ?? string.Empty,
                brandBox.SelectedItem?.ToString() ?? string.Empty,
                minimum,
                maximum,
                barcodeBox.Text);

            List<string> errors;
            button1.Enabled = false;
            try
            {
                errors = materialBeingEdited is not null
                    ? await apiClient.UpdateAsync(material)
                    : await apiClient.CreateAsync(material);
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    $"No se pudo conectar con la API en {MaterialApiClient.BaseAddress}.",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            finally
            {
                button1.Enabled = true;
            }

            if (errors.Count > 0)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, errors),
                    "Revisar datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        public AddMaterial(MaterialApiClient apiClient, Material? materialToEdit = null)
        {
            this.apiClient = apiClient;
            materialBeingEdited = materialToEdit;
            InitializeComponent();
            categoryMaterial.Items.Clear();
            categoryMaterial.Items.AddRange(MaterialOptions.Categories.Cast<object>().ToArray());
            brandBox.Items.Clear();
            brandBox.Items.AddRange(MaterialOptions.Brands.Cast<object>().ToArray());
            categoryMaterial.SelectedIndex = 0;
            minimumExistence.SelectedIndex = 0;
            maximumExistence.SelectedIndex = 0;
            brandBox.SelectedIndex = 0;

            if (materialBeingEdited is not null)
            {
                label1.Text = "EDITAR MATERIAL";
                button1.Text = "Guardar cambios";
                nameBox.Text = materialBeingEdited.Name;
                descriptionBox.Text = materialBeingEdited.Description;
                barcodeBox.Text = materialBeingEdited.BarCode;
                categoryMaterial.SelectedItem = materialBeingEdited.Category;
                brandBox.SelectedItem = materialBeingEdited.Brand;
                minimumExistence.SelectedItem = materialBeingEdited.MinimumExistence.ToString();
                maximumExistence.SelectedItem = materialBeingEdited.MaximumExistence.ToString();
            }
        }

        private void AddMaterial_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void AddMaterial_Load_1(object sender, EventArgs e)
        {

        }

        

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
