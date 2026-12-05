namespace CalculadoraWF.Entities
{
    /// <summary>
    /// Base abstracta para cualquier artículo del inventario.
    /// Solo puede instanciarse a través de una clase derivada.
    /// </summary>
    public abstract class InventoryItem
    {
        public int Id { get; set; }
        public string Name { get; protected set; } = string.Empty;
        public string Description { get; protected set; } = string.Empty;
        public DateTime AdmissionDate { get; }

        protected InventoryItem(int id, string name, string description)
            : this(id, name, description, DateTime.Now)
        {
        }

        // Sobrecarga: conserva la fecha de ingreso de un artículo ya guardado
        protected InventoryItem(int id, string name, string description, DateTime admissionDate)
        {
            Id = id;
            Name = name;
            Description = description;
            AdmissionDate = admissionDate;
        }

        /// <summary>Texto corto que identifica al artículo.</summary>
        public abstract string GetSummary();

        /// <summary>Indica si el artículo necesita reabastecerse.</summary>
        public abstract bool NeedsRestock();

        public override string ToString() => GetSummary();
    }
}
