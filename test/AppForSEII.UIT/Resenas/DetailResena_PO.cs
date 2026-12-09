using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ResenarLibros
{
    public class DetailResena_PO : PageObject
    {
        public DetailResena_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckResenaDetail(
            string tituloResena,
            string nombre,
            string apellidos,
            string telefono,
            DateTime fechaResena)
        {
            WaitForBeingVisible(By.Id("FechaResena"));

            bool result = true;
            result &= CheckField("TituloResena", tituloResena);
            result &= CheckField("Nombre", nombre);
            result &= CheckField("Apellidos", apellidos);
            result &= CheckField("Telefono", telefono);
            result &= CheckField("FechaResena", fechaResena.ToString("dd/MM/yyyy"));

            return result;
        }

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

        public bool CheckListOfLibrosResenados(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, By.Id("LibrosResenados"));
        }
    }
}