// Espacios de nombres: clase base UC_UIT, Selenium WebDriver, tipos básicos, colecciones genéricas, framework xUnit y salida de pruebas
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_Subastar
{
    // Clase de pruebas funcionales de interfaz (UIT) para el Caso de Uso 3 (Subastar Libros).
    // Hereda de UC_UIT, que gestiona la creación del navegador WebDriver, el login y el cierre automático (IDisposable).
    public class UC_SubastarLibros_UIT : UC_UIT
    {
        // Instancias de los tres Page Objects correspondientes a las vistas del flujo (Select, Create y Detail)
        private ListLibrosForSubasta_PO listLibros_PO;
        private CreateSubasta_PO createSubasta_PO;
        private DetailSubasta_PO detailSubasta_PO;

        // Datos reales de SeedData.cs (constantes usadas para evitar valores mágicos repetidos en las aserciones)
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

        // Constructor: se ejecuta antes de cada test individual; inicializa el navegador en la clase base y crea los Page Objects
        public UC_SubastarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            listLibros_PO = new ListLibrosForSubasta_PO(_driver, _output);
            createSubasta_PO = new CreateSubasta_PO(_driver, _output);
            detailSubasta_PO = new DetailSubasta_PO(_driver, _output);
        }

        // Precondición del CU3: inicia sesión en la aplicación con un usuario cliente de prueba
        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        // Pasos iniciales comunes a todas las pruebas: hacer login y navegar desde el menú lateral a "Subastar Libros"
        private void InitialStepsForSubastarLibros()
        {
            Precondition_perform_login();
            // Pausa para asegurar que Blazor completa la redirección y actualiza el menú tras el login
            System.Threading.Thread.Sleep(2000);

            // Localiza el enlace del menú por su id="SubastarLibros", espera a que sea clicable y entra en la vista
            var menuSubastarBy = By.Id("SubastarLibros");
            listLibros_PO.WaitForBeingClickable(menuSubastarBy);
            _driver.FindElement(menuSubastarBy).Click();

            // Pausa para dar tiempo a que la vista cargue los libros desde la API
            System.Threading.Thread.Sleep(2000);
        }

        // ==========================================
        // PRUEBAS DE LA VISTA SELECT (ListLibrosForSubasta)
        // ==========================================

        // Flujo Alternativo 1: filtrar por título, por editorial y por ambos
        // [Theory] ejecuta este mismo método una vez por cada fila [InlineData] (casos de prueba 5, 6 y 7)
        [Theory]
        [InlineData(libroTitulo1, libroAutor1, libroEditorial1, libroTipo1, "Dune", "")]
        [InlineData(libroTitulo2, libroAutor2, libroEditorial2, libroTipo2, "", "Planeta")]
        [InlineData(libroTitulo4, libroAutor4, libroEditorial4, libroTipo4, "El Hobbit", "Minotauro")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_5_6_7_FA1_FiltrarPorTituloYEditorial(
            string expectedTitulo, string expectedAutor, string expectedEditorial, string expectedTipo,
            string filtroTitulo, string filtroEditorial)
        {
            // Arrange: entra en la vista y define la fila exacta que se espera ver en la tabla tras filtrar
            InitialStepsForSubastarLibros();
            var expectedLibros = new List<string[]>
            {
                new string[] { expectedTitulo, expectedAutor, expectedEditorial, expectedTipo }
            };

            // Act: rellena los filtros y pulsa el botón Buscar
            listLibros_PO.FilterLibros(filtroTitulo, filtroEditorial);

            // Assert: comprueba que la tabla muestre únicamente el libro esperado
            Assert.True(listLibros_PO.CheckListOfLibros(expectedLibros));
        }

        // Flujo Alternativo 0: no hay libros disponibles para subasta (stock = 0)
        // Marcado con Skip porque requiere ejecutar previamente el script SQL que pone el stock de todos los libros a 0 (caso 4)
        [Fact(Skip = "Primero ejecutar el script dbo.Libros.Stock0.sql para poner el stock a 0")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_4_FA0_SinLibrosDisponibles()
        {
            // Arrange: define el mensaje de aviso esperado al no haber stock disponible
            string expectedError = "No hay stock de libros o no coinciden con los filtros.";

            // Act: inicia sesión y entra en la lista de libros para subasta
            InitialStepsForSubastarLibros();

            // Assert: verifica que aparece el aviso en #ErrorsShown
            Assert.True(listLibros_PO.CheckMessageError(expectedError));
        }

        // Flujo Alternativo 4: intentar continuar a pujar sin libros seleccionados (caso 12)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_12_FA4_ContinuarSinLibrosSeleccionados()
        {
            // Arrange: entra en la vista con el carrito vacío y prepara el mensaje de error esperado
            InitialStepsForSubastarLibros();
            string expectedError = "Debes añadir al menos un libro a la lista de pujas.";

            // Act: pulsa directamente "Continuar a Pujar" sin añadir ningún libro
            listLibros_PO.ContinuarAPujar();

            // Assert: comprueba que aparece el error en el carrito y que el navegador permanece en la misma URL
            Assert.True(listLibros_PO.CheckErrorCarrito(expectedError));
            Assert.Contains("/subastas/listlibrosforsubasta", _driver.Url);
        }

        // Flujo Básico 3 y Flujo Alternativo 3: añadir libros y eliminar uno del carrito (caso 11)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_11_FA3_ModificarListaDePujas()
        {
            // Arrange: entra en la vista de selección de libros
            InitialStepsForSubastarLibros();

            // Act: añade dos libros ("Dune" y "1984") y comprueba que ambos aparecen en el carrito
            listLibros_PO.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            Assert.True(listLibros_PO.CheckLibroEnCarrito(libroTitulo1));
            Assert.True(listLibros_PO.CheckLibroEnCarrito(libroTitulo3));

            // Quita el primer libro ("Dune") del carrito
            listLibros_PO.RemoveLibroFromCart(libroTitulo1);

            // Assert: verifica que "Dune" ya no está y que "1984" sigue en el carrito
            Assert.False(listLibros_PO.CheckLibroEnCarrito(libroTitulo1));
            Assert.True(listLibros_PO.CheckLibroEnCarrito(libroTitulo3));

            // Quita también el segundo libro y verifica que se muestra el mensaje de carrito vacío
            listLibros_PO.RemoveLibroFromCart(libroTitulo3);
            Assert.True(listLibros_PO.CheckCarritoVacio());
        }

        // ==========================================
        // PRUEBAS DE LAS VISTAS CREATE Y DETAIL
        // ==========================================

        // Flujo Básico completo (Pasos 1-7) probando los 3 métodos de pago: Visa, PayPal y GooglePay (casos 1, 2 y 3)
        [Theory]
        [InlineData("Visa", "1234567812345678")]
        [InlineData("PayPal", "600000000")]
        [InlineData("GooglePay", "peter@uclm.es")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_1_2_3_FB_SubastarLibros(string metodoPago, string datoPago)
        {
            // Arrange: prepara los datos del cliente, de la puja y la estructura esperada en la vista de detalle
            InitialStepsForSubastarLibros();

            string nombre = "Peter";
            string apellidos = "Jackson";
            string telefono = "666555444";
            string descripcion = "Puja inicial por este gran clásico de la literatura";
            double precioPuja = 25.00;
            string precioFormateado = $"{precioPuja:0.00} €";

            // Solo proporciona fecha de caducidad futura cuando el método de pago es Visa
            DateTime? fechaCaducidad = metodoPago == "Visa" ? new DateTime(2028, 12, 31) : null;

            var expectedSubastaItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroEditorial1, descripcion, precioFormateado }
            };

            // Act: selecciona "Dune", avanza a CreateSubasta, rellena todos los datos y confirma las pujas
            listLibros_PO.SelectLibros(new List<string> { libroTitulo1 });
            listLibros_PO.ContinuarAPujar();
            System.Threading.Thread.Sleep(1500);

            createSubasta_PO.FillInSubastaInfo(nombre, apellidos, telefono, metodoPago, datoPago, fechaCaducidad);
            createSubasta_PO.FillInLibroBid(libroId1, "25", descripcion);
            createSubasta_PO.PressConfirmarPujas();

            // Assert (Vista DetailSubasta): verifica el resumen del cliente/fecha/precio total y la tabla de libros subastados
            Assert.True(detailSubasta_PO.CheckSubastaDetail(
                nombre, apellidos, telefono, DateTime.Today, precioFormateado));
            Assert.True(detailSubasta_PO.CheckListOfLibrosSubastados(expectedSubastaItems));
        }

        // Flujo Alternativo 2: precio de puja incorrecto (<= 0 o > 1000) (casos 8, 9 y 10)
        [Theory]
        [InlineData("0")]
        [InlineData("-10")]
        [InlineData("1500")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_8_9_10_FA2_PrecioPujaIncorrecto(string precioInvalido)
        {
            // Arrange: entra en la vista y define el mensaje de error de rango permitido para "Dune"
            InitialStepsForSubastarLibros();
            string expectedError = $"Error: El precio de la puja para '{libroTitulo1}' debe estar entre 0.01 € y 1000 €.";

            // Act: añade "Dune", va a CreateSubasta, rellena datos válidos de cliente pero introduce un precio fuera de rango
            listLibros_PO.SelectLibros(new List<string> { libroTitulo1 });
            listLibros_PO.ContinuarAPujar();
            System.Threading.Thread.Sleep(1500);

            createSubasta_PO.FillInSubastaInfo("Peter", "Jackson", "666555444", "PayPal", "600000000");
            createSubasta_PO.FillInLibroBid(libroId1, precioInvalido);
            createSubasta_PO.PressConfirmarPujas();

            // Assert: verifica que la vista bloquea la creación y muestra el mensaje de error en #ErrorsShown
            Assert.True(createSubasta_PO.CheckMessageError(expectedError));
        }

        // Flujo Alternativo 5: campos obligatorios vacíos (casos 13, 14, 15, 16 y 17)
        // Prueba dejar vacío cada campo obligatorio por separado: Nombre, Apellidos, Teléfono, Método de Pago y Tarjeta Visa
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
            // Arrange: accede al inicio del flujo
            InitialStepsForSubastarLibros();

            // Act: añade un libro, pasa a CreateSubasta, introduce los datos con un campo obligatorio vacío e intenta confirmar
            listLibros_PO.SelectLibros(new List<string> { libroTitulo1 });
            listLibros_PO.ContinuarAPujar();
            System.Threading.Thread.Sleep(1500);

            createSubasta_PO.FillInSubastaInfo(nombre, apellidos, telefono, metodoPago, datoPago);
            createSubasta_PO.FillInLibroBid(libroId1, "25");
            createSubasta_PO.PressConfirmarPujas();

            // Assert: comprueba que la página muestra el mensaje de validación correspondiente
            Assert.True(createSubasta_PO.CheckValidationError(expectedError));
        }

        // Flujo Alternativo 6: modificar los libros y conservar los datos introducidos antes de confirmar (caso 18)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_18_FA6_ModificarDatosAntesDeConfirmar()
        {
            // Arrange: entra en la vista y define los datos del cliente y el único libro que deberá quedar tras modificar
            InitialStepsForSubastarLibros();
            string nombre = "Peter";
            string apellidos = "Jackson";
            string telefono = "666555444";

            var expectedItemsDespues = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroEditorial1 }
            };

            // Act: seleccionamos 2 libros ("Dune" y "1984") y rellenamos datos del cliente en CreateSubasta
            listLibros_PO.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            listLibros_PO.ContinuarAPujar();
            System.Threading.Thread.Sleep(1500);

            createSubasta_PO.FillInSubastaInfo(nombre, apellidos, telefono, "PayPal", "600000000");

            // Volvemos a la lista de libros pulsando "Modificar libros", quitamos "1984" y volvemos a CreateSubasta
            createSubasta_PO.PressModifyLibros();
            listLibros_PO.RemoveLibroFromCart(libroTitulo3);
            listLibros_PO.ContinuarAPujar();
            System.Threading.Thread.Sleep(1500);

            // Assert: se conservan los datos del cliente (gracias a SubastaStateContainer) y solo queda "Dune" en la tabla
            Assert.True(createSubasta_PO.CheckClientData(nombre, apellidos, telefono));
            Assert.True(createSubasta_PO.CheckListOfSubastaItems(expectedItemsDespues));
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]

        public void ejercicioSprint3()
        {
            string nombre="Pablo";
            string apellidos="Caballero";
            string telefono="999888777";
            string metodoPago="PayPal";
            string datoPago="999888777";
            double precio=25.00;
            string descripcion="Este libro esta en muy buen estado";
            string precioFormateado = $"{precio:0.00} €";

            var expectedItemsCreate=new List<string[]>
            {
                new string[]{libroTitulo3, libroAutor3, libroEditorial3}
            };

            var expectedItemsDetail=new List<string[]>
            {
                new string[]{libroTitulo3, libroAutor3, libroEditorial3, descripcion, precioFormateado}
            };

            InitialStepsForSubastarLibros();
            Thread.Sleep(1000);

            listLibros_PO.FilterLibros(libroTitulo1,"");
            listLibros_PO.SelectLibros(new List<string>{libroTitulo1});

            listLibros_PO.FilterLibros("", "Penguin");
            listLibros_PO.SelectLibros(new List<string>{libroTitulo3});
            listLibros_PO.ContinuarAPujar();
            Thread.Sleep(1000);

            createSubasta_PO.PressModifyLibros();
            listLibros_PO.RemoveLibroFromCart(libroTitulo1);
            listLibros_PO.ContinuarAPujar();
            Thread.Sleep(1000);

            Assert.True(createSubasta_PO.CheckListOfSubastaItems(expectedItemsCreate));
            createSubasta_PO.FillInSubastaInfo(nombre, apellidos, telefono, metodoPago, datoPago);
            createSubasta_PO.FillInLibroBid(libroId3,precio.ToString(), descripcion);
            createSubasta_PO.PressConfirmarPujas();
            Thread.Sleep(1000);

            Assert.True(detailSubasta_PO.CheckListOfLibrosSubastados(expectedItemsDetail));
            Assert.True(detailSubasta_PO.CheckSubastaDetail(nombre, apellidos, telefono, DateTime.Today, precioFormateado));

        }

    }
}