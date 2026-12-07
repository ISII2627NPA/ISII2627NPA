using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    public class DetailCompra_PO : PageObject
    {
        public DetailCompra_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckCompraDetail(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string metodoPago,
            string codigoDescuento,
            DateTime fechaCompra,
            int itemsCount,
            string precioTotal)
        {
            // FechaCompra solo existe en DetailCompra.razor cuando la compra ya ha cargado
            WaitForBeingVisible(By.Id("FechaCompra"));
            WaitForBeingVisible(By.Id("TotalPrice"));

            bool result = true;
            result &= CheckField("Nombre", nombre);
            result &= CheckField("Apellidos", apellidos);
            result &= CheckField("Direccion", direccion);
            result &= CheckField("Telefono", telefono);
            result &= CheckField("MetodoPago", metodoPago);
            result &= CheckField("CodigoDescuento", codigoDescuento);
            result &= CheckField("FechaCompra", fechaCompra.ToString("dd/MM/yyyy"));
            result &= CheckField("ItemsCount", itemsCount.ToString());
            result &= CheckField("TotalPrice", precioTotal);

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

        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, By.Id("LibrosComprados"));
        }
    }
}