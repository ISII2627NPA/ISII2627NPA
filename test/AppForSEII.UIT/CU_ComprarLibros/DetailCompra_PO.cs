using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    // Esta clase sirve para comprobar que los datos de la pantalla final "DetailCompra" son correctos
    public class DetailCompra_PO : PageObject
    {
        // Conecta esta clase con el navegador de Selenium (no se toca)
        public DetailCompra_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Comprueba los 9 datos del resumen de la compra (cliente, pago, fecha, unidades y precio total).
        // Devuelve true solo si coinciden TODOS.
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
            // Espera a que aparezcan la fecha y el total (señal de que DetailCompra ya terminó de cargar)
            WaitForBeingVisible(By.Id("FechaCompra"));
            WaitForBeingVisible(By.Id("TotalPrice"));

            // Empieza en true y va comprobando cada campo.
            // Usa '&=' para revisar TODOS aunque falle uno al principio (así ves todos los fallos en consola)
            bool result = true;
            result &= CheckField("Nombre", nombre);
            result &= CheckField("Apellidos", apellidos);
            result &= CheckField("Direccion", direccion);
            result &= CheckField("Telefono", telefono);
            result &= CheckField("MetodoPago", metodoPago);
            result &= CheckField("CodigoDescuento", codigoDescuento);
            // Pasa la fecha a texto "dd/MM/yyyy" (ej: "07/12/2026") para compararla con la pantalla
            result &= CheckField("FechaCompra", fechaCompra.ToString("dd/MM/yyyy"));
            // Pasa la cantidad total de libros a texto (ej: 2 -> "2")
            result &= CheckField("ItemsCount", itemsCount.ToString());
            result &= CheckField("TotalPrice", precioTotal);

            // Si algún campo falló, result valdrá false y el Assert del test saltará
            return result;
        }

        // Método auxiliar privado: busca un elemento por su id y comprueba si su texto contiene lo esperado
        private bool CheckField(string elementId, string expected)
        {
            // Lee el texto visible en pantalla de ese id
            var actual = _driver.FindElement(By.Id(elementId)).Text;
            // Si el texto de la pantalla NO contiene lo que esperábamos, imprime el fallo en consola y devuelve false
           if (!actual.Replace(",", ".").Contains(expected.Replace(",", ".")))
            {
                _output.WriteLine($"Error en #{elementId}: esperado '{expected}', actual '{actual}'");
                return false;
            }
            return true;
        }

        // Comprueba que la tabla de libros comprados (#LibrosComprados) coincide con la lista expectedLibros
        // OJO: cada fila lleva 5 datos -> { titulo, genero, editorial, cantidad, precio }
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, By.Id("LibrosComprados"));
        }
    }
}