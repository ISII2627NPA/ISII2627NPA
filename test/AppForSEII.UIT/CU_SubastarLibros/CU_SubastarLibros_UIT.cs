using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_Subastar
{
    public class UC_SubastarLibros_UIT : UC_UIT
    {
        private ListLibrosForSubasta_PO listLibros_PO;
        private CreateSubasta_PO createSubasta_PO;
        private DetailSubasta_PO detailSubasta_PO;

        // Datos reales de SeedData.cs
        private const int libroId1 = 1;
        private const string libroTitulo1 = "Dune";
        private const string libroAutor1 = "Frank Herbert";
        private const string libroEditorial1 = "Minotauro";
        private const string libroTipo1 = "Edición de bolsillo";

        private const int libroId2 = 2;
        private const string libroTitulo2 = "Los Pilares de la Tierra";
        private const string libroAutor2 = "Ken Follett";
        private const string libroEditorial2 = "Planeta";
        private const string libroTipo2 = "Edición en tapa dura";

        private const int libroId3 = 3;
        private const string libroTitulo3 = "1984";
        private const string libroAutor3 = "George Orwell";
        private const string libroEditorial3 = "Penguin";
        private const string libroTipo3 = "Edición de bolsillo";

        private const int libroId4 = 4;
        private const string libroTitulo4 = "El Hobbit";
        private const string libroAutor4 = "J.R.R. Tolkien";
        private const string libroEditorial4 = "Minotauro";
        private const string libroTipo4 = "Edición tapa blanda";

        public UC_SubastarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            listLibros_PO = new ListLibrosForSubasta_PO(_driver, _output);
            createSubasta_PO = new CreateSubasta_PO(_driver, _output);
            detailSubasta_PO = new DetailSubasta_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        private void InitialStepsForSubastarLibros()
        {
            Precondition_perform_login();
            System.Threading.Thread.Sleep(2000);

            var menuSubastarBy = By.Id("SubastarLibros");
            listLibros_PO.WaitForBeingClickable(menuSubastarBy);
            _driver.FindElement(menuSubastarBy).Click();

            System.Threading.Thread.Sleep(2000);
        }

        // ==========================================
        // PRUEBAS DE LA VISTA SELECT (ListLibrosForSubasta)
        // ==========================================

        // Flujo Alternativo 1: filtrar por título, por editorial y por ambos
        [Theory]
        [InlineData(libroTitulo1, libroAutor1, libroEditorial1, libroTipo1, "Dune", "")]
        [InlineData(libroTitulo2, libroAutor2, libroEditorial2, libroTipo2, "", "Planeta")]
        [InlineData(libroTitulo4, libroAutor4, libroEditorial4, libroTipo4, "El Hobbit", "Minotauro")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_5_6_7_FA1_FiltrarPorTituloYEditorial(
            string expectedTitulo, string expectedAutor, string expectedEditorial, string expectedTipo,
            string filtroTitulo, string filtroEditorial)
        {
            // Arrange
            InitialStepsForSubastarLibros();
            var expectedLibros = new List<string[]>
            {
                new string[] { expectedTitulo, expectedAutor, expectedEditorial, expectedTipo }
            };

            // Act
            listLibros_PO.FilterLibros(filtroTitulo, filtroEditorial);

            // Assert
            Assert.True(listLibros_PO.CheckListOfLibros(expectedLibros));
        }

        // Flujo Alternativo 0: no hay libros disponibles para subasta (stock = 0)
        [Fact(Skip = "Primero ejecutar el script dbo.Libros.Stock0.sql para poner el stock a 0")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_4_FA0_SinLibrosDisponibles()
        {
            // Arrange
            string expectedError = "No hay stock de libros o no coinciden con los filtros.";

            // Act
            InitialStepsForSubastarLibros();

            // Assert
            Assert.True(listLibros_PO.CheckMessageError(expectedError));
        }

        // Flujo Alternativo 4: intentar continuar a pujar sin libros seleccionados
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_12_FA4_ContinuarSinLibrosSeleccionados()
        {
            // Arrange
            InitialStepsForSubastarLibros();
            string expectedError = "Debes añadir al menos un libro a la lista de pujas.";

            // Act
            listLibros_PO.ContinuarAPujar();

            // Assert
            Assert.True(listLibros_PO.CheckErrorCarrito(expectedError));
            Assert.Contains("/subastas/listlibrosforsubasta", _driver.Url);
        }

        // Flujo Básico 3 y Flujo Alternativo 3: añadir libros y eliminar uno del carrito
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_11_FA3_ModificarListaDePujas()
        {
            // Arrange
            InitialStepsForSubastarLibros();

            // Act
            listLibros_PO.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            Assert.True(listLibros_PO.CheckLibroEnCarrito(libroTitulo1));
            Assert.True(listLibros_PO.CheckLibroEnCarrito(libroTitulo3));

            listLibros_PO.RemoveLibroFromCart(libroTitulo1);

            // Assert
            Assert.False(listLibros_PO.CheckLibroEnCarrito(libroTitulo1));
            Assert.True(listLibros_PO.CheckLibroEnCarrito(libroTitulo3));

            listLibros_PO.RemoveLibroFromCart(libroTitulo3);
            Assert.True(listLibros_PO.CheckCarritoVacio());
        }

        // ==========================================
        // PRUEBAS DE LAS VISTAS CREATE Y DETAIL
        // ==========================================

        // Flujo Básico completo (Pasos 1-7) probando los 3 métodos de pago
        [Theory]
        [InlineData("Visa", "1234567812345678")]
        [InlineData("PayPal", "600000000")]
        [InlineData("GooglePay", "peter@uclm.es")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_1_2_3_FB_SubastarLibros(string metodoPago, string datoPago)
        {
            // Arrange
            InitialStepsForSubastarLibros();

            string nombre = "Peter";
            string apellidos = "Jackson";
            string telefono = "666555444";
            string descripcion = "Puja inicial por este gran clásico de la literatura";
            double precioPuja = 25.00;
            string precioFormateado = $"{precioPuja:0.00} €";

            DateTime? fechaCaducidad = metodoPago == "Visa" ? new DateTime(2028, 12, 31) : null;

            var expectedSubastaItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroEditorial1, descripcion, precioFormateado }
            };

            // Act
            listLibros_PO.SelectLibros(new List<string> { libroTitulo1 });
            listLibros_PO.ContinuarAPujar();
            System.Threading.Thread.Sleep(1500);

            createSubasta_PO.FillInSubastaInfo(nombre, apellidos, telefono, metodoPago, datoPago, fechaCaducidad);
            createSubasta_PO.FillInLibroBid(libroId1, "25", descripcion);
            createSubasta_PO.PressConfirmarPujas();

            // Assert (Vista DetailSubasta)
            Assert.True(detailSubasta_PO.CheckSubastaDetail(
                nombre, apellidos, telefono, DateTime.Today, precioFormateado));
            Assert.True(detailSubasta_PO.CheckListOfLibrosSubastados(expectedSubastaItems));
        }

        // Flujo Alternativo 2: precio de puja incorrecto (<= 0 o > 1000)
        [Theory]
        [InlineData("0")]
        [InlineData("-10")]
        [InlineData("1500")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_8_9_10_FA2_PrecioPujaIncorrecto(string precioInvalido)
        {
            // Arrange
            InitialStepsForSubastarLibros();
            string expectedError = $"Error: El precio de la puja para '{libroTitulo1}' debe estar entre 0.01 € y 1000 €.";

            // Act
            listLibros_PO.SelectLibros(new List<string> { libroTitulo1 });
            listLibros_PO.ContinuarAPujar();
            System.Threading.Thread.Sleep(1500);

            createSubasta_PO.FillInSubastaInfo("Peter", "Jackson", "666555444", "PayPal", "600000000");
            createSubasta_PO.FillInLibroBid(libroId1, precioInvalido);
            createSubasta_PO.PressConfirmarPujas();

            // Assert
            Assert.True(createSubasta_PO.CheckMessageError(expectedError));
        }

        // Flujo Alternativo 5: campos obligatorios vacíos
        [Theory]
        [InlineData("", "Jackson", "666555444", "PayPal", "600000000", "The Nombre field is required.")]
        [InlineData("Peter", "", "666555444", "PayPal", "600000000", "The Apellidos field is required.")]
        [InlineData("Peter", "Jackson", "", "PayPal", "600000000", "The Telefono field is required.")]
        [InlineData("Peter", "Jackson", "666555444", "-- Selecciona un método de pago --", "", "Error: Debes seleccionar un método de pago válido (Visa, PayPal o GooglePay).")]
        [InlineData("Peter", "Jackson", "666555444", "Visa", "", "Error: Debes introducir el número de tarjeta para pagar con Visa.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_13_14_15_16_17_FA5_CamposObligatoriosVacios(
            string nombre, string apellidos, string telefono,
            string metodoPago, string datoPago, string expectedError)
        {
            // Arrange
            InitialStepsForSubastarLibros();

            // Act
            listLibros_PO.SelectLibros(new List<string> { libroTitulo1 });
            listLibros_PO.ContinuarAPujar();
            System.Threading.Thread.Sleep(1500);

            createSubasta_PO.FillInSubastaInfo(nombre, apellidos, telefono, metodoPago, datoPago);
            createSubasta_PO.FillInLibroBid(libroId1, "25");
            createSubasta_PO.PressConfirmarPujas();

            // Assert
            Assert.True(createSubasta_PO.CheckValidationError(expectedError));
        }

        // Flujo Alternativo 6: modificar los libros y conservar los datos introducidos antes de confirmar
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_18_FA6_ModificarDatosAntesDeConfirmar()
        {
            // Arrange
            InitialStepsForSubastarLibros();
            string nombre = "Peter";
            string apellidos = "Jackson";
            string telefono = "666555444";

            var expectedItemsDespues = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroEditorial1 }
            };

            // Act: seleccionamos 2 libros y rellenamos datos del cliente
            listLibros_PO.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            listLibros_PO.ContinuarAPujar();
            System.Threading.Thread.Sleep(1500);

            createSubasta_PO.FillInSubastaInfo(nombre, apellidos, telefono, "PayPal", "600000000");

            // Volvemos a la lista de libros, quitamos "1984" y volvemos a CreateSubasta
            createSubasta_PO.PressModifyLibros();
            listLibros_PO.RemoveLibroFromCart(libroTitulo3);
            listLibros_PO.ContinuarAPujar();
            System.Threading.Thread.Sleep(1500);

            // Assert: se conservan los datos del cliente y solo queda "Dune" en la tabla
            Assert.True(createSubasta_PO.CheckClientData(nombre, apellidos, telefono));
            Assert.True(createSubasta_PO.CheckListOfSubastaItems(expectedItemsDespues));
        }
    }
}