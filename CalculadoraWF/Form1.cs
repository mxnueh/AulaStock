using CalculadoraWF.Entities;
using CalculadoraWF.Services;

namespace CalculadoraWF
{
    public partial class Form1 : Form
    {
        private const string EditColumnName = "editLink";
        private const string DeleteColumnName = "deleteLink";
        private const string CategoryPrompt = "Categoría";
        private const string BrandPrompt = "Marca";
        private readonly MaterialApiClient apiClient = new();
        private List<Material> materials = new();
        private readonly Label emptyStateLabel = new()
        {
            AutoSize = false,
            BackColor = Color.White,
            ForeColor = SystemColors.GrayText,
            TextAlign = ContentAlignment.MiddleCenter
        };
        private bool updatingFilters;

        public Form1()
        {
            InitializeComponent();
            dataTable.CellContentClick += dataTable_CellContentClick;
            categoryFilter.SelectedIndexChanged += FilterSelectionChanged;
            brandFilter.SelectedIndexChanged += FilterSelectionChanged;
            button2.Click += ClearFilters_Click;
            categoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            brandFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            dataTable.Controls.Add(emptyStateLabel);
            dataTable.Resize += (_, _) => PositionEmptyStateLabel();
            dataTable.ColumnHeadersHeightChanged += (_, _) => PositionEmptyStateLabel();
            dataTable.ReadOnly = true;
            dataTable.AutoGenerateColumns = false;
            dataTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataTable.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataTable.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataTable.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataTable.ScrollBars = ScrollBars.Vertical;

            AddMaterialColumn(nameof(Material.Id), "Id", 4);
            AddMaterialColumn(nameof(Material.Name), "Nombre", 9);
            AddMaterialColumn(nameof(Material.Description), "Descripción", 13);
            AddMaterialColumn(nameof(Material.Category), "Categoría", 13);
            AddMaterialColumn(nameof(Material.Brand), "Marca", 9);
            AddMaterialColumn(nameof(Material.Quantity), "Cantidad", 7);
            AddMaterialColumn(nameof(Material.MinimumExistence), "Existencia mínima", 9);
            AddMaterialColumn(nameof(Material.MaximumExistence), "Existencia máxima", 9);
            AddMaterialColumn(nameof(Material.BarCode), "Código de barra", 9);
            AddMaterialColumn(nameof(Material.AdmissionDate), "Fecha de ingreso", 11);

            dataTable.Columns.Add(new DataGridViewLinkColumn
            {
                Name = EditColumnName,
                HeaderText = "Editar",
                Text = "Editar",
                UseColumnTextForLinkValue = true,
                FillWeight = 5,
                MinimumWidth = 65
            });
            dataTable.Columns.Add(new DataGridViewLinkColumn
            {
                Name = DeleteColumnName,
                HeaderText = "Eliminar",
                Text = "Eliminar",
                UseColumnTextForLinkValue = true,
                FillWeight = 6,
                MinimumWidth = 70
            });

            RefreshFilterOptions();
            RefreshMaterials();
            Load += async (_, _) => await ReloadMaterialsAsync();
        }

        // Pide los materiales a la API y vuelve a pintar la tabla.
        private async Task ReloadMaterialsAsync()
        {
            try
            {
                materials = await apiClient.GetAllAsync();
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }

            RefreshMaterials();
        }

        private void ShowConnectionError() =>
            MessageBox.Show(
                $"No se pudo conectar con la API en {MaterialApiClient.BaseAddress}.{Environment.NewLine}" +
                "Verifique que el proyecto CalculadoraWF.Api esté en ejecución.",
                "Error de conexión",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

        private void AddMaterialColumn(string propertyName, string headerText, float fillWeight)
        {
            dataTable.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = propertyName,
                DataPropertyName = propertyName,
                HeaderText = headerText,
                FillWeight = fillWeight,
                MinimumWidth = 45
            });
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private async void button1_Click(object sender, EventArgs e) // Boton agregar
        {
            using AddMaterial popup = new AddMaterial(apiClient);
            if (popup.ShowDialog(this) == DialogResult.OK)
            {
                // Los catálogos de filtros son estáticos: se cargan una sola vez en el constructor.
                await ReloadMaterialsAsync();
            }
        }

        private void RefreshFilterOptions()
        {
            var selectedCategory = categoryFilter.SelectedItem?.ToString();
            var selectedBrand = brandFilter.SelectedItem?.ToString();

            updatingFilters = true;
            categoryFilter.Items.Clear();
            categoryFilter.Items.Add(CategoryPrompt);
            categoryFilter.Items.AddRange(MaterialOptions.Categories.Cast<object>().ToArray());

            brandFilter.Items.Clear();
            brandFilter.Items.Add(BrandPrompt);
            brandFilter.Items.AddRange(MaterialOptions.Brands.Cast<object>().ToArray());

            categoryFilter.SelectedItem = selectedCategory is not null && categoryFilter.Items.Contains(selectedCategory)
                ? selectedCategory
                : CategoryPrompt;
            brandFilter.SelectedItem = selectedBrand is not null && brandFilter.Items.Contains(selectedBrand)
                ? selectedBrand
                : BrandPrompt;
            updatingFilters = false;
        }

        private void RefreshMaterials() =>
            RefreshMaterials(categoryFilter.SelectedItem?.ToString(), brandFilter.SelectedItem?.ToString());

        // Sobrecarga: refresca la tabla con un filtro explícito
        private void RefreshMaterials(string? selectedCategory, string? selectedBrand)
        {
            var filteredMaterials = materials.Where(material =>
                (selectedCategory == CategoryPrompt || material.Category == selectedCategory) &&
                (selectedBrand == BrandPrompt || material.Brand == selectedBrand))
                .ToList();

            // Se construyen todas las filas primero y se agregan en un solo AddRange,
            // así la tabla se redibuja una sola vez en lugar de una vez por fila.
            var rows = new DataGridViewRow[filteredMaterials.Count];
            for (var index = 0; index < filteredMaterials.Count; index++)
            {
                var material = filteredMaterials[index];
                var row = new DataGridViewRow();
                row.CreateCells(
                    dataTable,
                    material.Id,
                    material.Name,
                    material.Description,
                    material.Category,
                    material.Brand,
                    material.Quantity,
                    material.MinimumExistence,
                    material.MaximumExistence,
                    material.BarCode,
                    material.AdmissionDate,
                    "Editar",
                    "Eliminar");
                row.Tag = material;
                rows[index] = row;
            }

            dataTable.SuspendLayout();
            dataTable.Rows.Clear();
            dataTable.Rows.AddRange(rows);
            dataTable.ResumeLayout();

            UpdateEmptyState(filteredMaterials.Count, selectedCategory, selectedBrand);
        }

        private void UpdateEmptyState(int visibleMaterialCount, string? selectedCategory, string? selectedBrand)
        {
            if (visibleMaterialCount > 0)
            {
                emptyStateLabel.Visible = false;
                return;
            }

            if (materials.Count == 0)
            {
                emptyStateLabel.Text = "No hay materiales agregados";
            }
            else if (selectedCategory != CategoryPrompt && selectedBrand != BrandPrompt)
            {
                emptyStateLabel.Text = $"No hay materiales para la categoría '{selectedCategory}' y la marca '{selectedBrand}'";
            }
            else if (selectedCategory != CategoryPrompt)
            {
                emptyStateLabel.Text = $"No hay materiales para la categoría '{selectedCategory}'";
            }
            else if (selectedBrand != BrandPrompt)
            {
                emptyStateLabel.Text = $"No hay materiales para la marca '{selectedBrand}'";
            }
            else
            {
                emptyStateLabel.Text = "No hay materiales agregados";
            }

            PositionEmptyStateLabel();
            emptyStateLabel.Visible = true;
            emptyStateLabel.BringToFront();
        }

        private void PositionEmptyStateLabel()
        {
            emptyStateLabel.Location = new Point(0, dataTable.ColumnHeadersHeight);
            emptyStateLabel.Size = new Size(dataTable.ClientSize.Width, 32);
        }

        private void FilterSelectionChanged(object? sender, EventArgs e)
        {
            if (!updatingFilters)
            {
                RefreshMaterials();
            }
        }

        private void ClearFilters_Click(object? sender, EventArgs e)
        {
            updatingFilters = true;
            categoryFilter.SelectedItem = CategoryPrompt;
            brandFilter.SelectedItem = BrandPrompt;
            updatingFilters = false;
            RefreshMaterials();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void dataTable_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                dataTable.Rows[e.RowIndex].Tag is not Material material)
            {
                return;
            }

            var columnName = dataTable.Columns[e.ColumnIndex].Name;
            if (columnName == EditColumnName)
            {
                using AddMaterial popup = new AddMaterial(apiClient, material);
                if (popup.ShowDialog(this) == DialogResult.OK)
                {
                    await ReloadMaterialsAsync();
                }
            }
            else if (columnName == DeleteColumnName &&
                     MessageBox.Show(
                         $"¿Deseas eliminar el material '{material.Name}'?",
                         "Confirmar eliminación",
                         MessageBoxButtons.YesNo,
                         MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await apiClient.DeleteAsync(material.Id);
                }
                catch (HttpRequestException)
                {
                    ShowConnectionError();
                    return;
                }

                await ReloadMaterialsAsync();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

