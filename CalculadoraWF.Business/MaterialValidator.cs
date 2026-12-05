using System.Text.RegularExpressions;
using CalculadoraWF.Entities;

namespace CalculadoraWF.Business
{
    public static partial class MaterialValidator
    {
        // El generador de .NET crea el código del Regex al compilar (sin costo al ejecutar).
        [GeneratedRegex("^[A-Za-z0-9]{12}$")]
        private static partial Regex BarCodePattern();

        // Sobrecarga: valida un Material ya construido
        public static List<string> Validate(Material material)
        {
            var errors = Validate(
                material.Name,
                material.Description,
                material.Category,
                material.Brand,
                material.MinimumExistence.ToString(),
                material.MaximumExistence.ToString(),
                material.BarCode,
                out _,
                out _);

            if (material.Quantity < 0)
            {
                errors.Add("La cantidad no puede ser negativa.");
            }
            else if (material.Quantity > material.MaximumExistence)
            {
                errors.Add("La cantidad no puede superar la existencia máxima.");
            }

            return errors;
        }

        public static List<string> Validate(
            string? name,
            string? description,
            string? category,
            string? brand,
            string? minimumExistence,
            string? maximumExistence,
            string? barCode,
            out int minimum,
            out int maximum)
        {
            var errors = new List<string>();
            minimum = 0;
            maximum = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add("El nombre es obligatorio.");
            }
            else if (name.Length > 50)
            {
                errors.Add("El nombre no puede superar los 50 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                errors.Add("La descripción es obligatoria.");
            }
            else if (description.Length > 100)
            {
                errors.Add("La descripción no puede superar los 100 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(category))
            {
                errors.Add("Seleccione una categoría.");
            }

            if (string.IsNullOrWhiteSpace(brand))
            {
                errors.Add("Seleccione una marca.");
            }

            var minimumIsValid = int.TryParse(minimumExistence, out minimum);
            var maximumIsValid = int.TryParse(maximumExistence, out maximum);

            if (string.IsNullOrWhiteSpace(minimumExistence))
            {
                errors.Add("La existencia mínima es obligatoria.");
            }
            else if (!minimumIsValid)
            {
                errors.Add("Seleccione una existencia mínima válida.");
            }

            if (string.IsNullOrWhiteSpace(maximumExistence))
            {
                errors.Add("La existencia máxima es obligatoria.");
            }
            else if (!maximumIsValid)
            {
                errors.Add("Seleccione una existencia máxima válida.");
            }

            if (minimumIsValid && maximumIsValid && minimum > maximum)
            {
                errors.Add("La existencia mínima no puede ser mayor que la existencia máxima.");
            }

            if (string.IsNullOrWhiteSpace(barCode))
            {
                errors.Add("El código de barras es obligatorio.");
            }
            else if (!BarCodePattern().IsMatch(barCode))
            {
                errors.Add("El código de barras debe tener exactamente 12 caracteres alfanuméricos.");
            }

            return errors;
        }
    }
}
