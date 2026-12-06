using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_Subastar
{
    public class DetailSubasta_PO : PageObject
    {
        public DetailSubasta_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckSubastaDetail(
            string nombre,
            string apellidos,
            string telefono,
            DateTime fechaSubasta,
            string totalPrice)
        {
            WaitForBeingVisible(By.Id("TotalPrice"));

            bool result = true;
            result = result && _driver.FindElement(By.Id("Nombre")).Text.Contains(nombre);
            result = result && _driver.FindElement(By.Id("Apellidos")).Text.Contains(apellidos);
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("FechaSubasta")).Text.Contains(fechaSubasta.ToString("dd/MM/yyyy"));
            result = result && _driver.FindElement(By.Id("TotalPrice")).Text.Contains(totalPrice);

            return result;
        }

        public bool CheckListOfLibrosSubastados(List<string[]> expectedSubastaItems)
        {
            return CheckBodyTable(expectedSubastaItems, By.Id("LibrosSubastados"));
        }
    }
}