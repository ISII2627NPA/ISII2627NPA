// Espacios de nombres: clase base PageObject, Selenium WebDriver, tipos básicos (DateTime), colecciones y salida de pruebas xUnit
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_Subastar
{
    // Page Object que encapsula las comprobaciones de la vista de detalle de la subasta (DetailSubasta.razor)
    public class DetailSubasta_PO : PageObject
    {
        // Constructor que pasa el WebDriver y la salida de diagnóstico (ITestOutputHelper) a la clase base PageObject
        public DetailSubasta_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Verifica que los datos generales mostrados en el resumen de la subasta coincidan con los esperados
        public bool CheckSubastaDetail(
            string nombre,
            string apellidos,
            string telefono,
            DateTime fechaSubasta,
            string totalPrice)
        {
            // Espera a que aparezca el elemento FechaSubasta para asegurar que la vista ya ha cargado los datos de la API
            WaitForBeingVisible(By.Id("FechaSubasta"));

            // Comprueba secuencialmente cada campo del resumen; si alguno no coincide, result pasa a false
            bool result = true;
            // Verifica el nombre del cliente
            result = result && _driver.FindElement(By.Id("Nombre")).Text.Contains(nombre);
            // Verifica los apellidos del cliente
            result = result && _driver.FindElement(By.Id("Apellidos")).Text.Contains(apellidos);
            // Verifica el teléfono del cliente
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            // Verifica la fecha de la subasta formateada como día/mes/año (dd/MM/yyyy)
            result = result && _driver.FindElement(By.Id("FechaSubasta")).Text.Contains(fechaSubasta.ToString("dd/MM/yyyy"));
            // Verifica el precio total acumulado de la subasta
            result = result && _driver.FindElement(By.Id("TotalPrice")).Text.Contains(totalPrice);

            // Devuelve true solo si todos los campos del resumen coinciden
            return result;
        }

        // Comprueba que las filas de la tabla de libros subastados (#LibrosSubastados) coincidan con la lista esperada
        public bool CheckListOfLibrosSubastados(List<string[]> expectedSubastaItems)
        {
            return CheckBodyTable(expectedSubastaItems, By.Id("LibrosSubastados"));
        }
    }
}