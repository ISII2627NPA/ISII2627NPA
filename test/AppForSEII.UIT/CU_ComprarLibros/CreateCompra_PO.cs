using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    // Esta clase simula a un usuario rellenando el formulario y pulsando botones en la pantalla "CreateCompra"
    public class CreateCompra_PO : PageObject
    {
        // Guardamos los "id" del HTML de cada caja, desplegable, botón y tabla de esta pantalla
        private By _nombreBy = By.Id("Nombre");
        private By _apellidosBy = By.Id("Apellidos");
        private By _direccionBy = By.Id("Direccion");
        private By _telefonoBy = By.Id("Telefono");
        private By _metodoPagoBy = By.Id("MetodoPago");
        private By _codigoDescuentoBy = By.Id("CodigoDescuento");

        // Ids de las cajas extra que solo aparecen según el método de pago elegido
        private By _numeroTarjetaBy = By.Id("NumeroTarjeta");
        private By _fechaCaducidadBy = By.Id("FechaCaducidad");
        private By _emailGooglePayBy = By.Id("EmailGooglePay");
        private By _telefonoPayPalBy = By.Id("TelefonoPayPal");

        private By _submitBy = By.Id("Submit");
        private By _modifyLibrosBy = By.Id("ModifyLibros");
        private By _tableOfCompraItemsBy = By.Id("TableOfCompraItems");
        private By _totalPriceBy = By.Id("TotalPrice");

        // Conecta esta clase con el navegador de Selenium (no se toca)
        public CreateCompra_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Rellena el formulario de compra.
        // Los parámetros con "= null" son opcionales: en el test solo pasas los del método de pago que uses.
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
            // Espera a que aparezca la caja de Nombre (señal de que la página ya cargó)
            WaitForBeingVisible(_nombreBy);

            // En cada caja: borra lo que hubiera antes (Clear) y escribe el texto nuevo (SendKeys)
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

            // El código de descuento se borra siempre y solo se escribe si le hemos pasado alguno
            var descuentoEl = _driver.FindElement(_codigoDescuentoBy);
            descuentoEl.Clear();
            if (!string.IsNullOrEmpty(codigoDescuento))
            {
                descuentoEl.SendKeys(codigoDescuento);
            }

            // Selecciona la opción del desplegable de método de pago buscando por el texto visible ("Visa", "PayPal"...)
            if (!string.IsNullOrEmpty(metodoPago))
            {
                var selectElement = new SelectElement(_driver.FindElement(_metodoPagoBy));
                selectElement.SelectByText(metodoPago);
            }

            // Según el método elegido, espera a que aparezcan sus campos extra y los rellena
            if (metodoPago == "Visa")
            {
                // Espera a que aparezca la caja del número de tarjeta y la guarda en 'tarjetaEl'
                WaitForBeingVisible(_numeroTarjetaBy);
                var tarjetaEl = _driver.FindElement(_numeroTarjetaBy);
                // Borra lo que hubiera escrito antes
                tarjetaEl.Clear();
                // Si le hemos pasado un número de tarjeta (no viene vacío), lo escribe en la caja
                if (!string.IsNullOrEmpty(numeroTarjeta))
                    tarjetaEl.SendKeys(numeroTarjeta);

                // Si se ha pasado una fecha de caducidad (HasValue = no es null), la mete en el calendario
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

        // Cambia la cantidad de un libro concreto en la tabla de CreateCompra
        public void SetCantidadLibro(string titulo, int cantidad)
        {
            // Como la caja de cantidad no tiene id propio, la busca por ruta:
            // tabla 'TableOfCompraItems' -> fila 'LibroData_Titulo' -> la caja <input> que está dentro
            By cantidadBy = By.XPath($"//table[@id='TableOfCompraItems']//tr[@id='LibroData_{titulo}']//input");

            // Espera a que la caja se vea en pantalla y la guarda en 'input'
            WaitForBeingVisible(cantidadBy);
            var input = _driver.FindElement(cantidadBy);

            // Borra el número que hubiera antes (ej: el 1 por defecto)
            input.Clear();
            // Escribe el número nuevo (ToString() lo pasa a texto porque SendKeys solo escribe texto)
            input.SendKeys(cantidad.ToString());
            // Pulsa la tecla Tabulador para salir de la caja y que Blazor guarde el cambio y actualice el total
            input.SendKeys(Keys.Tab);
        }

        // Quita un libro directamente desde la tabla de CreateCompra (ej: "Dune")
        public void RemoveLibro(string titulo)
        {
            // Localiza la fila completa (<tr>) de ese libro y el botón (<button>) que hay dentro de ella
            By rowBy = By.XPath($"//table[@id='TableOfCompraItems']//tr[@id='LibroData_{titulo}']");
            By removeBy = By.XPath($"//table[@id='TableOfCompraItems']//tr[@id='LibroData_{titulo}']//button");

            // Prepara una espera de hasta 15s (sigue en cuanto funciona, no espera 15s fijos)
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            // Reintenta pulsar el botón hasta que lo consigue (devuelve true cuando logra hacer clic)
            wait.Until(d =>
            {
                try
                {
                    var btn = d.FindElement(removeBy);
                    // Si el botón aún no se ve o no se puede pulsar, devuelve false para reintentar
                    if (!btn.Displayed || !btn.Enabled) return false;
                    btn.Click();
                    return true; // Clic hecho, salimos del bucle
                }
                // Si todavía no había aparecido o Blazor redibujó la tabla justo en ese milisegundo,
                // no rompe el test: devuelve false y vuelve a intentarlo
                catch (Exception ex) when (ex is NoSuchElementException || ex is StaleElementReferenceException)
                {
                    return false;
                }
            });

            // Tras hacer clic, espera a que la fila del libro desaparezca del todo (0 elementos) antes de seguir
            wait.Until(d => d.FindElements(rowBy).Count == 0);
        }

        // Pulsa el botón "Confirmar Compra"
        public void PressConfirmarCompra()
        {
            WaitForBeingClickable(_submitBy);
            _driver.FindElement(_submitBy).Click();
        }

        // Pulsa el botón "Modificar libros" para volver a la pantalla de listado sin perder el carrito
        public void PressModifyLibros()
        {
            WaitForBeingClickable(_modifyLibrosBy);
            _driver.FindElement(_modifyLibrosBy).Click();
        }

        // Comprueba que las filas de la tabla de libros seleccionados coinciden con expectedItems
        public bool CheckListOfCompraItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tableOfCompraItemsBy);
        }

        // Comprueba que el texto del precio total contiene el precio esperado (ej: "15.50 €")
        public bool CheckTotalPrice(string expectedPrice)
        {
            WaitForBeingVisible(_totalPriceBy);
            return _driver.FindElement(_totalPriceBy).Text
                .Replace(",", ".")
                .Contains(expectedPrice.Replace(",", "."));
        }

        // Comprueba que las 4 cajas del cliente siguen teniendo sus datos (tras volver de "Modificar libros")
        // Usa GetAttribute("value") porque lo que está escrito dentro de un <input> se lee desde "value"
        public bool CheckCustomerInfoPreserved(string nombre, string apellidos, string direccion, string telefono)
        {
            WaitForBeingVisible(_nombreBy);
            return _driver.FindElement(_nombreBy).GetAttribute("value") == nombre
                && _driver.FindElement(_apellidosBy).GetAttribute("value") == apellidos
                && _driver.FindElement(_direccionBy).GetAttribute("value") == direccion
                && _driver.FindElement(_telefonoBy).GetAttribute("value") == telefono;
        }

        // Espera hasta 5 segundos a que el texto del error aparezca en la página; si no sale, devuelve false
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