using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    public class CUComprarLibros_UIT : UC_UIT
    {
        private const string libroTitulo1 = "1984";
        private const string libroGenero1 = "Drama";
        private const string libroEditorial1 = "Penguin";
        private const string libroPrecio1 = "15.50 €";

        private const string libroTitulo2 = "Dune";
        private const string libroGenero2 = "Ciencia Ficción";
        private const string libroEditorial2 = "Minotauro";
        private const string libroPrecio2 = "19.99 €";

        private ListLibrosParaComprar_PO listLibros;

        public CUComprarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listLibros = new ListLibrosParaComprar_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        private void InitialStepsForComprarLibros_UIT()
        {
            Precondition_perform_login();
            listLibros.WaitForBeingVisible(By.CssSelector("a[href='Account/Manage']"));
            listLibros.WaitForBeingClickable(By.Id("MenuComprar"));
            _driver.FindElement(By.Id("MenuComprar")).Click();
        }

        [Theory]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "Visa", "DESC10", "DESC10")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "PayPal", "", "Ninguno")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "GooglePay", "", "Ninguno")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_1_2_3_BasicFlow(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string metodoPago,
            string codigoDescuento,
            string expectedDescuento)
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);
            var detailCompra = new DetailCompra_PO(_driver, _output);
            var fechaCaducidad = new DateTime(2028, 12, 31);

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.ContinuarAComprar();

            createCompra.FillInCompraInfo(
                nombre, apellidos, direccion, telefono, metodoPago,
                codigoDescuento: codigoDescuento,
                numeroTarjeta: "1234567812345678",
                fechaCaducidad: fechaCaducidad,
                emailGooglePay: "peter@uclm.es",
                telefonoPayPal: "600000000");

            createCompra.SetCantidadLibro(libroTitulo1, 2);
            createCompra.PressConfirmarCompra();

            // Assert
            Assert.True(
                detailCompra.CheckCompraDetail(
                    nombre, apellidos, direccion, telefono, metodoPago,
                    expectedDescuento, DateTime.Today, 2, "31.00 €"),
                "Error: los datos del resumen de la compra no coinciden.");

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, "2", libroPrecio1 }
            };
            Assert.True(
                detailCompra.CheckListOfLibros(expectedLibros),
                "Error: los libros mostrados en el detalle no coinciden.");
        }

        [Fact(Skip = "Primero ejecuta dbo.Libros.Stock0.sql para poner el stock a 0 y luego restaura con dbo.Libros.Stock10.sql")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_4_AF0_LibrosNotAvailable()
        {
            // Arrange
            var expectedMessage = "No se encontraron libros disponibles.";

            // Act
            InitialStepsForComprarLibros_UIT();

            // Assert
            Assert.True(
                listLibros.CheckMessageErrorNoLibros(expectedMessage),
                "Error: no se mostró el aviso de que no hay libros disponibles.");
        }

        [Theory]
        [InlineData(libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1, "Drama", "")]
        [InlineData(libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1, "", "16")]
        [InlineData(libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2, "Ciencia Ficción", "25")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_5_6_7_AF1_FilteringByGenreAndPrice(
            string titulo,
            string genero,
            string editorial,
            string precio,
            string filterGenero,
            string filterPrecio)
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { titulo, genero, editorial, precio }
            };

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.FilterLibros(filterGenero, filterPrecio);

            // Assert
            Assert.True(listLibros.CheckListOfLibros(expectedLibros));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_8_AF2_ComprarButtonDisabledWhenCartIsEmpty()
        {
            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.RemoveLibroFromCart(libroTitulo1);

            // Assert
            Assert.True(
                listLibros.CheckComprarButtonDisabled(),
                "El botón Continuar a Comprar debería estar deshabilitado con el carrito vacío.");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_9_AF3_RemoveBookUpdatesTotalPrice()
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo2 });
            listLibros.ContinuarAComprar();
            createCompra.RemoveLibro(libroTitulo2);

            // Assert
            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1 }
            };
            Assert.True(createCompra.CheckListOfCompraItems(expectedItems));
            Assert.True(createCompra.CheckTotalPrice(libroPrecio1));
        }

        [Theory]
        [InlineData("", "Jackson", "Calle Mayor 12", "600111222", "Visa", "12345678", "peter@uclm.es", "600000000", 2, "The Nombre field is required.")]
        [InlineData("Peter", "", "Calle Mayor 12", "600111222", "Visa", "12345678", "peter@uclm.es", "600000000", 2, "The Apellidos field is required.")]
        [InlineData("Peter", "Jackson", "", "600111222", "Visa", "12345678", "peter@uclm.es", "600000000", 2, "The Direccion field is required.")]
        [InlineData("Peter", "Jackson", "Avenida España 5", "600111222", "Visa", "12345678", "peter@uclm.es", "600000000", 2, "Error! La dirección de envío debe contener la palabra Calle.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "", "Visa", "12345678", "peter@uclm.es", "600000000", 2, "The Telefono field is required.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "Visa", "12345678", "peter@uclm.es", "600000000", 1, "Error! La cantidad para el libro '1984' debe ser mayor que 1")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "Selecciona un método de pago", "", "", "", 2, "Debes seleccionar un método de pago.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "Visa", "", "", "", 2, "El número de tarjeta es obligatorio.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "GooglePay", "", "", "", 2, "El email es obligatorio.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "PayPal", "", "", "", 2, "El número de teléfono es obligatorio.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_10_19_AF4_TestingErrorsMandatoryData(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string metodoPago,
            string numeroTarjeta,
            string emailGooglePay,
            string telefonoPayPal,
            int cantidad,
            string expectedError)
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.ContinuarAComprar();

            createCompra.FillInCompraInfo(
                nombre, apellidos, direccion, telefono, metodoPago,
                numeroTarjeta: numeroTarjeta,
                fechaCaducidad: new DateTime(2028, 12, 31),
                emailGooglePay: emailGooglePay,
                telefonoPayPal: telefonoPayPal);

            createCompra.SetCantidadLibro(libroTitulo1, cantidad);
            createCompra.PressConfirmarCompra();

            // Assert
            Assert.True(
                createCompra.CheckValidationError(expectedError),
                $"Se esperaba el error: {expectedError}");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_20_AF5_ModifySelectedLibrosPreservesUserInfo()
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo2 });
            listLibros.ContinuarAComprar();

            createCompra.FillInCompraInfo("Peter", "Jackson", "Calle Mayor 12", "600111222", "PayPal", telefonoPayPal: "600000000");
            createCompra.PressModifyLibros();

            listLibros.RemoveLibroFromCart(libroTitulo2);
            listLibros.ContinuarAComprar();

            // Assert
            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1 }
            };
            Assert.True(createCompra.CheckListOfCompraItems(expectedItems));
            Assert.True(createCompra.CheckCustomerInfoPreserved("Peter", "Jackson", "Calle Mayor 12", "600111222"));
        }
    }
}