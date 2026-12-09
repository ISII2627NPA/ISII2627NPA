using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ResenarLibros
{
    public class CreateResena_PO : PageObject
    {
        private By _nombreBy = By.Id("Nombre");
        private By _apellidosBy = By.Id("Apellidos");
        private By _direccionBy = By.Id("Direccion");
        private By _telefonoBy = By.Id("Telefono");
        private By _tituloResenaBy = By.Id("TituloResena");
        private By _submitBy = By.Id("Submit");
        private By _modifyLibrosBy = By.Id("ModifyLibros");
        private By _tableOfResenaItemsBy = By.Id("TableOfResenaItems");

        public CreateResena_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillInResenaInfo(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string tituloResena)
        {
            WaitForBeingVisible(_nombreBy);

            var nombreEl = _driver.FindElement(_nombreBy);
            nombreEl.Clear();
            if (!string.IsNullOrEmpty(nombre))
                nombreEl.SendKeys(nombre);

            var apellidosEl = _driver.FindElement(_apellidosBy);
            apellidosEl.Clear();
            if (!string.IsNullOrEmpty(apellidos))
                apellidosEl.SendKeys(apellidos);

            var direccionEl = _driver.FindElement(_direccionBy);
            direccionEl.Clear();
            if (!string.IsNullOrEmpty(direccion))
                direccionEl.SendKeys(direccion);

            var telefonoEl = _driver.FindElement(_telefonoBy);
            telefonoEl.Clear();
            if (!string.IsNullOrEmpty(telefono))
                telefonoEl.SendKeys(telefono);

            var tituloEl = _driver.FindElement(_tituloResenaBy);
            tituloEl.Clear();
            if (!string.IsNullOrEmpty(tituloResena))
                tituloEl.SendKeys(tituloResena);
        }

        public void FillInLibroResena(int libroId, int calificacion, string descripcion = "")
        {
            By califBy = By.Id($"calificacion_{libroId}");
            WaitForBeingVisible(califBy);
            var califEl = _driver.FindElement(califBy);
            califEl.SendKeys(Keys.Control + "a");
            califEl.SendKeys(calificacion.ToString());
            califEl.SendKeys(Keys.Tab);

            By descBy = By.Id($"descripcion_{libroId}");
            WaitForBeingVisible(descBy);
            var descEl = _driver.FindElement(descBy);
            descEl.Clear();
            if (!string.IsNullOrEmpty(descripcion))
            {
                descEl.SendKeys(descripcion);
                descEl.SendKeys(Keys.Tab);
                System.Threading.Thread.Sleep(500);
            }
        }

        public void RemoveLibro(int libroId)
        {
            By removeBy = By.Id($"removeLibro_{libroId}");
            WaitForBeingClickable(removeBy);
            _driver.FindElement(removeBy).Click();
        }

        public void PressPublicarResena()
        {
            WaitForBeingClickable(_submitBy);
            _driver.FindElement(_submitBy).Click();
            System.Threading.Thread.Sleep(2000);
        }

        public void PressModifyLibros()
        {
            WaitForBeingClickable(_modifyLibrosBy);
            _driver.FindElement(_modifyLibrosBy).Click();
            System.Threading.Thread.Sleep(1500);
        }

        public bool CheckListOfResenaItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tableOfResenaItemsBy);
        }

        public bool CheckValidationError(string expectedError)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            try
            {
                return wait.Until(d => d.PageSource.Contains(expectedError));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool CheckResenaInfoPreserved(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string tituloResena)
        {
            WaitForBeingVisible(_nombreBy);
            return _driver.FindElement(_nombreBy).GetAttribute("value") == nombre
                && _driver.FindElement(_apellidosBy).GetAttribute("value") == apellidos
                && _driver.FindElement(_direccionBy).GetAttribute("value") == direccion
                && _driver.FindElement(_telefonoBy).GetAttribute("value") == telefono
                && _driver.FindElement(_tituloResenaBy).GetAttribute("value") == tituloResena;
        }
    }
}