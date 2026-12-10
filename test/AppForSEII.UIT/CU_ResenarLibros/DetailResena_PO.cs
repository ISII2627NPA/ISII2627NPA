using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ResenarLibros
{
    // Page Object para comprobar los datos en la vista de detalle de la reseña (DetailResena.razor)
    public class DetailResena_PO : PageObject
    {
        public DetailResena_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Comprueba que todos los campos del resumen de la reseña coincidan con lo esperado
        public bool CheckResenaDetail(
            string tituloResena,
            string nombre,
            string apellidos,
            string telefono,
            DateTime fechaResena)
        {
            // Espero a que aparezca la fecha para asegurarme de que la API ya cargó la vista
            WaitForBeingVisible(By.Id("FechaResena"));

            bool result = true;
            result &= CheckField("TituloResena", tituloResena);
            result &= CheckField("Nombre", nombre);
            result &= CheckField("Apellidos", apellidos);
            result &= CheckField("Telefono", telefono);
            result &= CheckField("FechaResena", fechaResena.ToString("dd/MM/yyyy"));

            return result;
        }

        // Método auxiliar para comprobar el texto de un elemento por su Id y dejar constancia en la salida si falla
        private bool CheckField(string elementId, string expected)
        {
            var actual = _driver.FindElement(By.Id(elementId)).Text;
            if (!actual.Contains(expected))
            {
                _output.WriteLine($"Error en #{elementId}: esperado '{expected}', actual '{actual}'");
                return false;
            }
            return true;
        }

        // Comprueba que las filas de la tabla de libros reseñados coincidan con las esperadas
        public bool CheckListOfLibrosResenados(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, By.Id("LibrosResenados"));
        }
    }
}