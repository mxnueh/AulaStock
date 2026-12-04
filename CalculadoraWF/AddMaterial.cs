using CalculadoraWF.Controllers;
using CalculadoraWF.Models;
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
        public List<Material> CreatedMaterial { get; }
        private readonly Material? materialBeingEdited;

        public AddMaterial() : this(new List<Material>())
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var errors = MaterialController.Validate(
                nameBox.Text,
                descriptionBox.Text,
                categoryMaterial.SelectedItem?.ToString(),
                brandBox.SelectedItem?.ToString(),
                minimumExistence.SelectedItem?.ToString(),
                maximumExistence.SelectedItem?.ToString(),
                barcodeBox.Text,
                out var minimum,
                out var maximum);

            if (errors.Count > 0)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, errors),
                    "Revisar datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var name = nameBox.Text;
            var description = descriptionBox.Text;
            var barcode = barcodeBox.Text;
            var category = categoryMaterial.SelectedItem?.ToString() ?? string.Empty;
            var brand = brandBox.SelectedItem?.ToString() ?? string.Empty;

            if (materialBeingEdited is not null)
            {
                materialBeingEdited.Update(name, description, category, brand, minimum, maximum, barcode);
            }
            else
            {
                var nextId = CreatedMaterial.Count == 0 ? 1 : CreatedMaterial.Max(material => material.Id) + 1;
                CreatedMaterial.Add(new Material(nextId, name, description, category, brand,
                                                 minimum, maximum, barcode));
            }

            Close();
        }

        public AddMaterial(List<Material> materials, Material? materialToEdit = null)
        {
            CreatedMaterial = materials;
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
