namespace CalculadoraWF.Entities
{
    public static class MaterialOptions
    {
        public static IReadOnlyList<string> Categories { get; } = new[]
        {
            "Papeleria y escritura",
            "Utiles de dibujo y arte",
            "Instrumentos de geometria",
            "Mochilas y accesorios",
            "Adhesivos y manualidades",
            "Material didactico",
            "Tecnologia escolar",
            "Uniformes y vestimenta",
            "Organizacion y archivo",
            "Higiene y cuidado",
            "Material para el aula (docentes)"
        };

        public static IReadOnlyList<string> Brands { get; } = new[]
        {
            "Faber-Castell",
            "Bic",
            "Staedtler",
            "Pelikan",
            "Crayola",
            "Maped",
            "Stabilo",
            "Pilot",
            "Artesco",
            "Norma"
        };
    }
}
