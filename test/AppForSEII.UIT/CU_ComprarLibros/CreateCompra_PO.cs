using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    public class CreateCompra_PO : PageObject
    {
        private By _nombreBy = By.Id("Nombre");
        private By _apellidosBy = By.Id("Apellidos");
        private By _direccionBy = By.Id("Direccion");
        private By _telefonoBy = By.Id("Telefono");
        private By _metodoPagoBy = By.Id("MetodoPago");
        private By _codigoDescuentoBy = By.Id("CodigoDescuento");

        private By _numeroTarjetaBy = By.Id("NumeroTarjeta");
        private By _fechaCaducidadBy = By.Id("FechaCaducidad");
        private By _emailGooglePayBy = By.Id("EmailGooglePay");
        private By _telefonoPayPalBy = By.Id("TelefonoPayPal");

        private By _submitBy = By.Id("Submit");
        private By _modifyLibrosBy = By.Id("ModifyLibros");
        private By _tableOfCompraItemsBy = By.Id("TableOfCompraItems");
        private By _totalPriceBy = By.Id("TotalPrice");

        public CreateCompra_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillInCompraInfo(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string metodoPago,
            string? codigoDescuento = null,
            string? numeroTarjeta = null,
            DateTime? fechaCaducidad = null,
            string? emailGooglePay = null,
            string? telefonoPayPal = null)
        {
            WaitForBeingVisible(_nombreBy);

            var nombreEl = _driver.FindElement(_nombreBy);
            nombreEl.Clear();
            nombreEl.SendKeys(nombre);

            var apellidosEl = _driver.FindElement(_apellidosBy);
            apellidosEl.Clear();
            apellidosEl.SendKeys(apellidos);

            var direccionEl = _driver.FindElement(_direccionBy);
            direccionEl.Clear();
            direccionEl.SendKeys(direccion);

            var telefonoEl = _driver.FindElement(_telefonoBy);
            telefonoEl.Clear();
            telefonoEl.SendKeys(telefono);

            var descuentoEl = _driver.FindElement(_codigoDescuentoBy);
            descuentoEl.Clear();
            if (!string.IsNullOrEmpty(codigoDescuento))
            {
                descuentoEl.SendKeys(codigoDescuento);
            }

            if (!string.IsNullOrEmpty(metodoPago))
            {
                var selectElement = new SelectElement(_driver.FindElement(_metodoPagoBy));
                selectElement.SelectByText(metodoPago);
            }

            if (metodoPago == "Visa")
            {
                WaitForBeingVisible(_numeroTarjetaBy);
                var tarjetaEl = _driver.FindElement(_numeroTarjetaBy);
                tarjetaEl.Clear();
                if (!string.IsNullOrEmpty(numeroTarjeta))
                    tarjetaEl.SendKeys(numeroTarjeta);

                if (fechaCaducidad.HasValue)
                    InputDateInDatePicker(_fechaCaducidadBy, fechaCaducidad.Value);
            }
            else if (metodoPago == "GooglePay")
            {
                WaitForBeingVisible(_emailGooglePayBy);
                var emailEl = _driver.FindElement(_emailGooglePayBy);
                emailEl.Clear();
                if (!string.IsNullOrEmpty(emailGooglePay))
                    emailEl.SendKeys(emailGooglePay);
            }
            else if (metodoPago == "PayPal")
            {
                WaitForBeingVisible(_telefonoPayPalBy);
                var telPayPalEl = _driver.FindElement(_telefonoPayPalBy);
                telPayPalEl.Clear();
                if (!string.IsNullOrEmpty(telefonoPayPal))
                    telPayPalEl.SendKeys(telefonoPayPal);
            }
        }

       public void SetCantidadLibro(string titulo, int cantidad)
        {
            By cantidadBy = By.XPath($"//table[@id='TableOfCompraItems']//tr[@id='LibroData_{titulo}']//input");
            WaitForBeingVisible(cantidadBy);
            var input = _driver.FindElement(cantidadBy);
            input.Clear();
            input.SendKeys(cantidad.ToString());
            input.SendKeys(Keys.Tab);
        }

        public void RemoveLibro(string titulo)
        {
            By rowBy = By.XPath($"//table[@id='TableOfCompraItems']//tr[@id='LibroData_{titulo}']");
            By removeBy = By.XPath($"//table[@id='TableOfCompraItems']//tr[@id='LibroData_{titulo}']//button");

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.Until(d =>
            {
                try
                {
                    var btn = d.FindElement(removeBy);
                    if (!btn.Displayed || !btn.Enabled) return false;
                    btn.Click();
                    return true;
                }
                catch (Exception ex) when (ex is NoSuchElementException || ex is StaleElementReferenceException)
                {
                    return false;
                }
            });

            wait.Until(d => d.FindElements(rowBy).Count == 0);
        }

        public void PressConfirmarCompra()
        {
            WaitForBeingClickable(_submitBy);
            _driver.FindElement(_submitBy).Click();
        }

        public void PressModifyLibros()
        {
            WaitForBeingClickable(_modifyLibrosBy);
            _driver.FindElement(_modifyLibrosBy).Click();
        }

        public bool CheckListOfCompraItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tableOfCompraItemsBy);
        }

        public bool CheckTotalPrice(string expectedPrice)
        {
            WaitForBeingVisible(_totalPriceBy);
            return _driver.FindElement(_totalPriceBy).Text.Contains(expectedPrice);
        }

        public bool CheckCustomerInfoPreserved(string nombre, string apellidos, string direccion, string telefono)
        {
            WaitForBeingVisible(_nombreBy);
            return _driver.FindElement(_nombreBy).GetAttribute("value") == nombre
                && _driver.FindElement(_apellidosBy).GetAttribute("value") == apellidos
                && _driver.FindElement(_direccionBy).GetAttribute("value") == direccion
                && _driver.FindElement(_telefonoBy).GetAttribute("value") == telefono;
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
    }
}