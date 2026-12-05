using CalculadoraWF.DataAccess;
using CalculadoraWF.Entities;

namespace CalculadoraWF.Business
{
    /// <summary>
    /// Capa de negocio: aplica las reglas (validación) antes de llegar a la capa de datos.
    /// </summary>
    public class MaterialService
    {
        private readonly MaterialRepository repository;

        public MaterialService(MaterialRepository repository)
        {
            this.repository = repository;
        }

        public List<Material> GetAll() => repository.GetAll();

        public Material? GetById(int id) => repository.GetById(id);

        /// <summary>Valida y guarda un material nuevo. Devuelve los errores (vacío si se guardó).</summary>
        public List<string> Create(Material material, out Material? created)
        {
            created = null;
            var errors = MaterialValidator.Validate(material);
            if (errors.Count > 0)
            {
                return errors;
            }

            var newMaterial = new Material(0, material.Name, material.Description, material.Category,
                                           material.Brand, material.MinimumExistence,
                                           material.MaximumExistence, material.BarCode, material.Quantity);
            newMaterial.Id = repository.Insert(newMaterial);
            created = newMaterial;
            return errors;
        }

        /// <summary>Valida y actualiza un material. Devuelve los errores (vacío si se guardó).</summary>
        public List<string> Update(int id, Material material, out bool found)
        {
            found = false;
            var errors = MaterialValidator.Validate(material);
            if (errors.Count > 0)
            {
                return errors;
            }

            var existing = repository.GetById(id);
            if (existing is null)
            {
                return errors;
            }

            found = true;
            existing.Update(material.Name, material.Description, material.Category, material.Brand,
                            material.MinimumExistence, material.MaximumExistence, material.BarCode,
                            material.Quantity);
            repository.Update(existing);
            return errors;
        }

        public bool Delete(int id) => repository.Delete(id);
    }
}
