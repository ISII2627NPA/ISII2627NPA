using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_Subastar
{
    public class CreateSubasta_PO : PageObject
    {
        private By _inputNombreBy = By.Id("Nombre");
        private By _inputApellidosBy = By.Id("Apellidos");
        private By _inputTelefonoBy = By.Id("Telefono");
        private By _selectMetodoPagoBy = By.Id("MetodoPago");

        // Campos dinámicos según el método de pago
        private By _inputNumeroTarjetaBy = By.Id("NumeroTarjeta");
        private By _inputFechaCaducidadBy = By.Id("FechaCaducidad");
        private By _inputTelefonoPayPalBy = By.Id("NumeroTelefonoPayPal");
        private By _inputEmailGooglePayBy = By.Id("EmailGooglePay");

        private By _buttonModifyLibrosBy = By.Id("ModifyLibros");
        private By _buttonSubmitBy = By.Id("Submit");
        private By _tableOfSubastaItemsBy = By.Id("TableOfSubastaItems");
        private By _errorsShownBy = By.Id("ErrorsShown");

        public CreateSubasta_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillInSubastaInfo(
            string nombre,
            string apellidos,
            string telefono,
            string metodoPago,
            string datoPago = "",
            DateTime? fechaCaducidad = null)
        {
            WaitForBeingVisible(_inputNombreBy);

            var inputNombre = _driver.FindElement(_inputNombreBy);
            inputNombre.Clear();
            if (!string.IsNullOrEmpty(nombre))
                inputNombre.SendKeys(nombre);

            var inputApellidos = _driver.FindElement(_inputApellidosBy);
            inputApellidos.Clear();
            if (!string.IsNullOrEmpty(apellidos))
                inputApellidos.SendKeys(apellidos);

            var inputTelefono = _driver.FindElement(_inputTelefonoBy);
            inputTelefono.Clear();
            if (!string.IsNullOrEmpty(telefono))
                inputTelefono.SendKeys(telefono);

            SelectElement selectElement = new SelectElement(_driver.FindElement(_selectMetodoPagoBy));
            selectElement.SelectByText(metodoPago);

            // Esperamos a que Blazor muestre los campos del método de pago elegido
            System.Threading.Thread.Sleep(500);

            if (metodoPago == "Visa")
            {
                WaitForBeingVisible(_inputNumeroTarjetaBy);
                var inputTarjeta = _driver.FindElement(_inputNumeroTarjetaBy);
                inputTarjeta.Clear();
                if (!string.IsNullOrEmpty(datoPago))
                    inputTarjeta.SendKeys(datoPago);

                if (fechaCaducidad.HasValue)
                {
                    WaitForBeingVisible(_inputFechaCaducidadBy);
                    var inputFecha = _driver.FindElement(_inputFechaCaducidadBy);
                    inputFecha.SendKeys(fechaCaducidad.Value.ToString("dd/MM/yyyy"));
                    inputFecha.SendKeys(Keys.Tab);
                }
            }
            else if (metodoPago == "PayPal")
            {
                WaitForBeingVisible(_inputTelefonoPayPalBy);
                var inputTelPayPal = _driver.FindElement(_inputTelefonoPayPalBy);
                inputTelPayPal.Clear();
                if (!string.IsNullOrEmpty(datoPago))
                    inputTelPayPal.SendKeys(datoPago);
            }
            else if (metodoPago == "GooglePay")
            {
                WaitForBeingVisible(_inputEmailGooglePayBy);
                var inputEmail = _driver.FindElement(_inputEmailGooglePayBy);
                inputEmail.Clear();
                if (!string.IsNullOrEmpty(datoPago))
                    inputEmail.SendKeys(datoPago);
            }
        }

        public void FillInLibroBid(int libroId, string precioPuja, string descripcion = "")
        {
            var precioBy = By.Id($"precioPuja_{libroId}");
            WaitForBeingVisible(precioBy);
            var inputPrecio = _driver.FindElement(precioBy);
            inputPrecio.SendKeys(Keys.Control + "a");
            inputPrecio.SendKeys(precioPuja);
            inputPrecio.SendKeys(Keys.Tab);

            var descBy = By.Id($"descripcion_{libroId}");
            WaitForBeingVisible(descBy);
            var inputDesc = _driver.FindElement(descBy);
            inputDesc.Clear();
            if (!string.IsNullOrEmpty(descripcion))
            {
                inputDesc.SendKeys(descripcion);
                inputDesc.SendKeys(Keys.Tab);
            }
        }

        public void PressConfirmarPujas()
        {
            WaitForBeingClickable(_buttonSubmitBy);
            _driver.FindElement(_buttonSubmitBy).Click();
            System.Threading.Thread.Sleep(2000);
        }

        public void PressModifyLibros()
        {
            WaitForBeingClickable(_buttonModifyLibrosBy);
            _driver.FindElement(_buttonModifyLibrosBy).Click();
            System.Threading.Thread.Sleep(1500);
        }

        public bool CheckListOfSubastaItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tableOfSubastaItemsBy);
        }

        public bool CheckValidationError(string expectedError)
        {
            return _driver.PageSource.Contains(expectedError);
        }

        public bool CheckMessageError(string expectedError)
        {
            WaitForBeingVisible(_errorsShownBy);
            return _driver.FindElement(_errorsShownBy).Text.Contains(expectedError);
        }

        public bool CheckClientData(string expectedNombre, string expectedApellidos, string expectedTelefono)
        {
            WaitForBeingVisible(_inputNombreBy);
            bool result = true;
            result = result && _driver.FindElement(_inputNombreBy).GetAttribute("value") == expectedNombre;
            result = result && _driver.FindElement(_inputApellidosBy).GetAttribute("value") == expectedApellidos;
            result = result && _driver.FindElement(_inputTelefonoBy).GetAttribute("value") == expectedTelefono;
            return result;
        }
    }
}