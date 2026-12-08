// Espacios de nombres: clase base PageObject, Selenium WebDriver, SelectElement para desplegables, tipos básicos, colecciones y salida de xUnit
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_Subastar
{
    // Page Object que encapsula los elementos e interacciones de la vista de creación de subasta (CreateSubasta.razor)
    public class CreateSubasta_PO : PageObject
    {
        // Localizadores (By.Id) de los campos fijos del formulario de datos del cliente y selector de método de pago
        private By _inputNombreBy = By.Id("Nombre");
        private By _inputApellidosBy = By.Id("Apellidos");
        private By _inputTelefonoBy = By.Id("Telefono");
        private By _selectMetodoPagoBy = By.Id("MetodoPago");

        // Campos dinámicos según el método de pago seleccionado (Visa, PayPal o GooglePay)
        private By _inputNumeroTarjetaBy = By.Id("NumeroTarjeta");
        private By _inputFechaCaducidadBy = By.Id("FechaCaducidad");
        private By _inputTelefonoPayPalBy = By.Id("NumeroTelefonoPayPal");
        private By _inputEmailGooglePayBy = By.Id("EmailGooglePay");

        // Localizadores de los botones de acción, la tabla de libros seleccionados y el contenedor de errores de la API/lógica
        private By _buttonModifyLibrosBy = By.Id("ModifyLibros");
        private By _buttonSubmitBy = By.Id("Submit");
        private By _tableOfSubastaItemsBy = By.Id("TableOfSubastaItems");
        private By _errorsShownBy = By.Id("ErrorsShown");

        // Constructor que pasa el WebDriver y la salida de diagnóstico (ITestOutputHelper) a la clase base PageObject
        public CreateSubasta_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Rellena los datos personales del cliente, selecciona el método de pago y completa sus campos específicos
        public void FillInSubastaInfo(
            string nombre,
            string apellidos,
            string telefono,
            string metodoPago,
            string datoPago = "",
            DateTime? fechaCaducidad = null)
        {
            // Espera a que el formulario haya cargado comprobando que el campo Nombre sea visible
            WaitForBeingVisible(_inputNombreBy);

            // Limpia e introduce el nombre del cliente (solo escribe si no es nulo o vacío)
            var inputNombre = _driver.FindElement(_inputNombreBy);
            inputNombre.Clear();
            if (!string.IsNullOrEmpty(nombre))
                inputNombre.SendKeys(nombre);

            // Limpia e introduce los apellidos del cliente
            var inputApellidos = _driver.FindElement(_inputApellidosBy);
            inputApellidos.Clear();
            if (!string.IsNullOrEmpty(apellidos))
                inputApellidos.SendKeys(apellidos);

            // Limpia e introduce el teléfono del cliente
            var inputTelefono = _driver.FindElement(_inputTelefonoBy);
            inputTelefono.Clear();
            if (!string.IsNullOrEmpty(telefono))
                inputTelefono.SendKeys(telefono);

            // Envuelve el <select> en SelectElement para elegir la opción por su texto visible ("Visa", "PayPal", "GooglePay", etc.)
            SelectElement selectElement = new SelectElement(_driver.FindElement(_selectMetodoPagoBy));
            selectElement.SelectByText(metodoPago);

            // Esperamos a que Blazor muestre los campos del método de pago elegido
            System.Threading.Thread.Sleep(500);

            // Rellena los campos condicionales correspondientes al método de pago seleccionado
            if (metodoPago == "Visa")
            {
                // Espera al campo de número de tarjeta, lo limpia y escribe el número si se proporcionó
                WaitForBeingVisible(_inputNumeroTarjetaBy);
                var inputTarjeta = _driver.FindElement(_inputNumeroTarjetaBy);
                inputTarjeta.Clear();
                if (!string.IsNullOrEmpty(datoPago))
                    inputTarjeta.SendKeys(datoPago);

                // Si se pasa fecha de caducidad, usa el helper InputDateInDatePicker (heredado de PageObject) para rellenar el <input type="date">
                if (fechaCaducidad.HasValue)
                {
                    WaitForBeingVisible(_inputFechaCaducidadBy);
                    InputDateInDatePicker(_inputFechaCaducidadBy, fechaCaducidad.Value);
                }
            }
            else if (metodoPago == "PayPal")
            {
                // Espera al campo de teléfono de PayPal, lo limpia y escribe el dato si no está vacío
                WaitForBeingVisible(_inputTelefonoPayPalBy);
                var inputTelPayPal = _driver.FindElement(_inputTelefonoPayPalBy);
                inputTelPayPal.Clear();
                if (!string.IsNullOrEmpty(datoPago))
                    inputTelPayPal.SendKeys(datoPago);
            }
            else if (metodoPago == "GooglePay")
            {
                // Espera al campo de email de GooglePay, lo limpia y escribe el correo si no está vacío
                WaitForBeingVisible(_inputEmailGooglePayBy);
                var inputEmail = _driver.FindElement(_inputEmailGooglePayBy);
                inputEmail.Clear();
                if (!string.IsNullOrEmpty(datoPago))
                    inputEmail.SendKeys(datoPago);
            }
        }

        // Rellena el precio de puja y la descripción opcional para un libro concreto de la tabla usando su LibroId
        public void FillInLibroBid(int libroId, string precioPuja, string descripcion = "")
        {
            // Localiza el input numérico de precio; usa Ctrl+A para sobrescribir el valor por defecto ("0") y Tab para disparar el evento onchange de Blazor
            var precioBy = By.Id($"precioPuja_{libroId}");
            WaitForBeingVisible(precioBy);
            var inputPrecio = _driver.FindElement(precioBy);
            inputPrecio.SendKeys(Keys.Control + "a");
            inputPrecio.SendKeys(precioPuja);
            inputPrecio.SendKeys(Keys.Tab);

            // Localiza el input de descripción opcional, lo limpia y si hay texto lo escribe seguido de Tab para sincronizar con Blazor
            var descBy = By.Id($"descripcion_{libroId}");
            WaitForBeingVisible(descBy);
            var inputDesc = _driver.FindElement(descBy);
            inputDesc.Clear();
            if (!string.IsNullOrEmpty(descripcion))
            {
                inputDesc.SendKeys(descripcion);
                inputDesc.SendKeys(Keys.Tab);
                System.Threading.Thread.Sleep(500);
            }
        }

        // Pulsa el botón "Confirmar Pujas" (#Submit) y espera 2 segundos a que se procese la petición y/o redirija a DetailSubasta
        public void PressConfirmarPujas()
        {
            WaitForBeingClickable(_buttonSubmitBy);
            _driver.FindElement(_buttonSubmitBy).Click();
            System.Threading.Thread.Sleep(2000);
        }

        // Flujo Alternativo 6: pulsa "Modificar libros" (#ModifyLibros) para volver al listado y espera a la navegación
        public void PressModifyLibros()
        {
            WaitForBeingClickable(_buttonModifyLibrosBy);
            _driver.FindElement(_buttonModifyLibrosBy).Click();
            System.Threading.Thread.Sleep(1500);
        }

        // Comprueba que las filas mostradas en la tabla de libros a pujar (#TableOfSubastaItems) coincidan con las esperadas
        public bool CheckListOfSubastaItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tableOfSubastaItemsBy);
        }

        // Flujo Alternativo 5: comprueba si en el código fuente de la página aparece el mensaje de validación esperado (DataAnnotations o alerta)
        public bool CheckValidationError(string expectedError)
        {
            return _driver.PageSource.Contains(expectedError);
        }

        // Flujo Alternativo 2: espera a que sea visible la alerta de error (#ErrorsShown) y verifica que contiene el texto esperado
        public bool CheckMessageError(string expectedError)
        {
            WaitForBeingVisible(_errorsShownBy);
            return _driver.FindElement(_errorsShownBy).Text.Contains(expectedError);
        }

        // Flujo Alternativo 6: verifica que los campos Nombre, Apellidos y Teléfono conserven los valores introducidos tras volver de modificar libros
        public bool CheckClientData(string expectedNombre, string expectedApellidos, string expectedTelefono)
        {
            WaitForBeingVisible(_inputNombreBy);
            bool result = true;
            // Comprueba el atributo HTML "value" de cada input frente al valor esperado
            result = result && _driver.FindElement(_inputNombreBy).GetAttribute("value") == expectedNombre;
            result = result && _driver.FindElement(_inputApellidosBy).GetAttribute("value") == expectedApellidos;
            result = result && _driver.FindElement(_inputTelefonoBy).GetAttribute("value") == expectedTelefono;
            return result;
        }
    }
}