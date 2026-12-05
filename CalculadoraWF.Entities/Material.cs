using System.Text.Json.Serialization;

namespace CalculadoraWF.Entities
{
    public class Material : InventoryItem
    {
        public string Category { get; private set; } = string.Empty;
        public string Brand { get; private set; } = string.Empty;
        public int Quantity { get; private set; }
        public int MinimumExistence { get; private set; }
        public int MaximumExistence { get; private set; }
        public string BarCode { get; private set; } = string.Empty;

        // Constructor para reconstruir un material ya guardado (base de datos o JSON de la API)
        [JsonConstructor]
        public Material(int id, string name, string description, string category, string brand,
                        int minimumExistence, int maximumExistence, string barCode, int quantity,
                        DateTime admissionDate)
            : base(id, name, description, admissionDate)
        {
            Category = category;
            Brand = brand;
            MinimumExistence = minimumExistence;
            MaximumExistence = maximumExistence;
            BarCode = barCode;
            Quantity = quantity;
        }

        // Constructor completo
        public Material(int id, string name, string description, string category, string brand,
                        int minimum, int maximum, string barCode, int quantity)
            : base(id, name, description)
        {
            Category = category;
            Brand = brand;
            MinimumExistence = minimum;
            MaximumExistence = maximum;
            BarCode = barCode;
            Quantity = quantity;
        }

        // Sobrecarga de constructor: sin cantidad (empieza en 0)
        public Material(int id, string name, string description, string category, string brand,
                        int minimum, int maximum, string barCode)
            : this(id, name, description, category, brand, minimum, maximum, barCode, 0)
        {
        }

        public void Update(string name, string description, string category, string brand,
                           int minimum, int maximum, string barCode)
        {
            Name = name;
            Description = description;
            Category = category;
            Brand = brand;
            MinimumExistence = minimum;
            MaximumExistence = maximum;
            BarCode = barCode;
        }

        // Sobrecarga: actualiza también la cantidad en existencia
        public void Update(string name, string description, string category, string brand,
                           int minimum, int maximum, string barCode, int quantity)
        {
            if (quantity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "La cantidad no puede ser negativa.");
            }

            Update(name, description, category, brand, minimum, maximum, barCode);
            Quantity = quantity;
        }

        // Sobrecarga de método: sumar 1 unidad o una cantidad dada
        public void AddStock() => AddStock(1);

        public void AddStock(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "La cantidad debe ser mayor que cero.");
            }

            Quantity += amount;
        }

        public override string GetSummary() => $"{Name} ({Brand}) – {Category}";

        public override bool NeedsRestock() => Quantity < MinimumExistence;
    }
}
