using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    // Clase con todos los tests automáticos de Comprar Libros.
    // Hereda de UC_UIT, que es la clase que abre y cierra Chrome automáticamente en cada test.
    public class CUComprarLibros_UIT : UC_UIT
    {
        // Constantes con los datos exactos de 2 libros de tu base de datos (SeedData).
        // Se guardan aquí arriba para no tener que escribir "1984" o "15.50 €" a mano 20 veces y equivocarnos.
        private const string libroTitulo1 = "1984";
        private const string libroGenero1 = "Drama";
        private const string libroEditorial1 = "Penguin";
        private const string libroPrecio1 = "15.50 €";

        private const string libroTitulo2 = "Dune";
        private const string libroGenero2 = "Ciencia Ficción";
        private const string libroEditorial2 = "Minotauro";
        private const string libroPrecio2 = "19.99 €";

        // Guardamos aquí el Page Object de la pantalla de listado porque TODOS los tests empiezan ahí.
        private ListLibrosParaComprar_PO listLibros;

        // Constructor: se ejecuta solo al empezar CADA test.
        // Abre la web principal y crea el objeto 'listLibros' conectado al navegador (_driver).
        public CUComprarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listLibros = new ListLibrosParaComprar_PO(_driver, _output);
        }

        // Hace login con un usuario de prueba (obligatorio porque tus páginas llevan [Authorize]).
        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        // Pasos iniciales que llaman TODOS los tests para llegar a la pantalla de Comprar Libros:
        private void InitialStepsForComprarLibros_UIT()
        {
            Precondition_perform_login();                                               // 1. Inicia sesión
            listLibros.WaitForBeingVisible(By.CssSelector("a[href='Account/Manage']")); // 2. Espera a que aparezca el perfil (señal de que el login terminó)
            listLibros.WaitForBeingClickable(By.Id("MenuComprar"));                     // 3. Espera a que se pueda pulsar "Comprar" en el menú
            _driver.FindElement(By.Id("MenuComprar")).Click();                          // 4. Hace clic en "Comprar"
        }

        // =========================================================================
        // FLUJO BÁSICO: Compra completa con Visa (+ descuento), PayPal y GooglePay.
        // Es [Theory] porque repite el MISMO test 3 veces (una por cada [InlineData]).
        // =========================================================================
        [Theory]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "Visa", "DESC10", "DESC10")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "PayPal", "", "Ninguno")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12", "600111222", "GooglePay", "", "Ninguno")]
        [Trait("LevelTesting", "Funcional Testing")] // Etiqueta obligatoria para clasificar el test (ponerla siempre)
        public void UC1_1_2_3_BasicFlow(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string metodoPago,
            string codigoDescuento,
            string expectedDescuento) // Cada parámetro recibe en orden los valores de cada fila [InlineData]
        {
            // Arrange (Preparar): creamos los Page Objects de las pantallas 2 y 3 (listLibros ya existe arriba)
            var createCompra = new CreateCompra_PO(_driver, _output);
            var detailCompra = new DetailCompra_PO(_driver, _output);
            var fechaCaducidad = new DateTime(2028, 12, 31); // Fecha futura válida para la tarjeta Visa

            // Act (Pasos que hace el usuario):
            InitialStepsForComprarLibros_UIT();                          // Entra a Comprar Libros
            listLibros.SelectLibros(new List<string> { libroTitulo1 });  // Mete "1984" al carrito (se pasa como lista porque admite 1 o varios)
            listLibros.ContinuarAComprar();                              // Pulsa "Continuar a Comprar" para ir a CreateCompra

            // Rellena el formulario completo: datos del cliente, método de pago y su campo extra.
            // Le pasamos los datos de los 3 métodos porque este test corre 3 veces; dentro del método solo rellena el que toque.
            createCompra.FillInCompraInfo(
                nombre, apellidos, direccion, telefono, metodoPago,
                codigoDescuento: codigoDescuento,
                numeroTarjeta: "1234567812345678",
                fechaCaducidad: fechaCaducidad,
                emailGooglePay: "peter@uclm.es",
                telefonoPayPal: "600000000");

            createCompra.SetCantidadLibro(libroTitulo1, 2); // Cambia la cantidad de "1984" a 2 (obligatorio > 1)
            createCompra.PressConfirmarCompra();            // Pulsa "Confirmar Compra" -> salta a DetailCompra

            // Assert (Comprobar resultados):
            // 1) Comprueba los 9 datos del resumen en DetailCompra (2 x 15.50 € = 31.00 €).
            // El texto del final es el mensaje que saldrá en pantalla si el test falla.
            Assert.True(
                detailCompra.CheckCompraDetail(
                    nombre, apellidos, direccion, telefono, metodoPago,
                    expectedDescuento, DateTime.Today, 2, "31.00 €"),
                "Error: los datos del resumen de la compra no coinciden.");

            // 2) Prepara la fila esperada de la tabla de DetailCompra (aquí lleva 5 columnas: incluye la cantidad "2")
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, "2", libroPrecio1 }
            };
            // Comprueba que la tabla de libros comprados coincide con 'expectedLibros'
            Assert.True(
                detailCompra.CheckListOfLibros(expectedLibros),
                "Error: los libros mostrados en el detalle no coinciden.");
        }

        // =========================================================================
        // AF0: No hay libros disponibles (stock = 0).
        // Es [Fact] porque solo se ejecuta 1 vez. Lleva 'Skip' para que Visual Studio lo salte
        // al ejecutar todos los tests (solo se quita el Skip si antes pones el stock a 0 en SQL).
        // =========================================================================
        [Fact
        //(Skip = "Primero ejecuta dbo.Libros.Stock0.sql para poner el stock a 0 y luego restaura con dbo.Libros.Stock10.sql")
        ]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_4_AF0_LibrosNotAvailable()
        {
            // Arrange: guardamos el texto exacto que debe aparecer en pantalla
            var expectedMessage = "No se encontraron libros disponibles.";

            // Act: entramos a Comprar Libros
            InitialStepsForComprarLibros_UIT();

            // Assert: comprobamos que ese aviso aparece escrito en la web
            Assert.True(
                listLibros.CheckMessageErrorNoLibros(expectedMessage),
                "Error: no se mostró el aviso de que no hay libros disponibles.");
        }

        // =========================================================================
        // AF1: Probar los filtros de la tabla (solo género, solo precio, o los dos a la vez).
        // Es [Theory] porque prueba 3 combinaciones distintas de filtro con el mismo código.
        // =========================================================================
        [Theory]
        [InlineData(libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1, "Drama", "")]             // Caso 1: solo género
        [InlineData(libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1, "", "16")]                // Caso 2: solo precio máximo
        [InlineData(libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2, "Ciencia Ficción", "25")] // Caso 3: género + precio
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_5_6_7_AF1_FilteringByGenreAndPrice(
            string titulo,
            string genero,
            string editorial,
            string precio,
            string filterGenero,
            string filterPrecio)
        {
            // Arrange: creamos la fila que esperamos ver en la tabla tras filtrar (en el listado son 4 columnas)
            var expectedLibros = new List<string[]>
            {
                new string[] { titulo, genero, editorial, precio }
            };

            // Act: entramos y aplicamos los filtros de esa fila [InlineData]
            InitialStepsForComprarLibros_UIT();
            listLibros.FilterLibros(filterGenero, filterPrecio);

            // Assert: comprobamos que la tabla muestra exactamente ese libro
            Assert.True(listLibros.CheckListOfLibros(expectedLibros));
        }

        // =========================================================================
        // AF2: Si vacías el carrito, el botón "Continuar a Comprar" debe quedar desactivado.
        // Es [Fact] porque solo hay 1 escenario.
        // No tiene '// Arrange' porque no hace falta crear ningún objeto ni variable antes de empezar.
        // =========================================================================
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_8_AF2_ComprarButtonDisabledWhenCartIsEmpty()
        {
            // Act: entramos, metemos "1984" al carrito y lo quitamos enseguida para dejarlo vacío
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.RemoveLibroFromCart(libroTitulo1);

            // Assert: comprobamos que el botón está deshabilitado (no se puede pulsar)
            Assert.True(
                listLibros.CheckComprarButtonDisabled(),
                "El botón Continuar a Comprar debería estar deshabilitado con el carrito vacío.");
        }

        // =========================================================================
        // AF3: Quitar un libro desde la tabla de CreateCompra actualiza la tabla y el precio total.
        // Es [Fact] porque solo se prueba 1 vez.
        // =========================================================================
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_9_AF3_RemoveBookUpdatesTotalPrice()
        {
            // Arrange: aquí sí hace falta crear createCompra porque vamos a entrar a la pantalla 2
            var createCompra = new CreateCompra_PO(_driver, _output);

            // Act: metemos los 2 libros, vamos a CreateCompra y borramos "Dune" desde la tabla
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo2 });
            listLibros.ContinuarAComprar();
            createCompra.RemoveLibro(libroTitulo2);

            // Assert: comprobamos que solo queda "1984" en la tabla (4 columnas) y que el total es "15.50 €"
            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1 }
            };
            Assert.True(createCompra.CheckListOfCompraItems(expectedItems));
            Assert.True(createCompra.CheckTotalPrice(libroPrecio1));
        }

        // =========================================================================
        // AF4: Probar todos los errores de validación del formulario (campos vacíos, dirección sin "Calle", cantidad <= 1...).
        // Es [Theory] con 10 [InlineData]: cada fila deja MAL un único campo y al final pone el error que debe salir.
        // =========================================================================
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

            // Act: metemos "1984" al carrito y vamos a CreateCompra
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.ContinuarAComprar();

            // Rellenamos el formulario con los datos de esa fila [InlineData] (que llevan 1 fallo a propósito).
            // Usamos 'nombreParametro:' para saltarnos codigoDescuento (que es opcional y aquí no lo queremos).
            createCompra.FillInCompraInfo(
                nombre, apellidos, direccion, telefono, metodoPago,
                numeroTarjeta: numeroTarjeta,
                fechaCaducidad: new DateTime(2028, 12, 31),
                emailGooglePay: emailGooglePay,
                telefonoPayPal: telefonoPayPal);

            // Ponemos la cantidad de esa fila e intentamos confirmar la compra
            createCompra.SetCantidadLibro(libroTitulo1, cantidad);
            createCompra.PressConfirmarCompra();

            // Assert: comprobamos que en la pantalla aparece el mensaje de error esperado
            Assert.True(
                createCompra.CheckValidationError(expectedError),
                $"Se esperaba el error: {expectedError}");
        }

        // =========================================================================
        // AF5: Si rellenas los datos, pulsas "Modificar libros", quitas uno y vuelves,
        // los datos del cliente NO se pierden.
        // Es [Fact] porque solo se prueba 1 vez.
        // =========================================================================
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_20_AF5_ModifySelectedLibrosPreservesUserInfo()
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            // Act: metemos los 2 libros y vamos a CreateCompra
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo2 });
            listLibros.ContinuarAComprar();

            // Rellenamos el formulario eligiendo PayPal (como solo usamos PayPal, solo pasamos telefonoPayPal con ':')
            createCompra.FillInCompraInfo("Peter", "Jackson", "Calle Mayor 12", "600111222", "PayPal", telefonoPayPal: "600000000");

            // Volvemos al listado con "Modificar libros", quitamos "Dune" y regresamos a CreateCompra
            createCompra.PressModifyLibros();
            listLibros.RemoveLibroFromCart(libroTitulo2);
            listLibros.ContinuarAComprar();

            // Assert: comprobamos que solo queda "1984" en la tabla y que los 4 campos del cliente siguen escritos
            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1 }
            };
            Assert.True(createCompra.CheckListOfCompraItems(expectedItems));
            Assert.True(createCompra.CheckCustomerInfoPreserved("Peter", "Jackson", "Calle Mayor 12", "600111222"));
        }
        [Theory]
        [InlineData(libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1,2,null,"31.00 €")]
        
        [InlineData( libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2,3,"DESC10","59.97 €")] 
         [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_ExamenSprint3(
          
            string titulo,
            string genero,
            string editorial,
            string precio,
            int cantidad,
            string codigoDescuento,
            string Preciototal
            

            
            )
           
        {
            var createCompra = new CreateCompra_PO(_driver, _output);
            var detailCompra = new DetailCompra_PO(_driver, _output);
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { titulo });
            listLibros.ContinuarAComprar();
            
            createCompra.FillInCompraInfo(
                "Peter", "Jackson", "Calle Mayor 12", "600111222", "Visa",
                codigoDescuento: codigoDescuento,
                numeroTarjeta: "1234567812345678",
                fechaCaducidad: new DateTime(2028, 12, 31),
                emailGooglePay: ""
            );
            createCompra.SetCantidadLibro(titulo, cantidad);
            createCompra.PressConfirmarCompra();
            var fechaCompra = DateTime.Today;

            var expectedLibros = new List<string[]>
            {
                new string[] { titulo,genero,editorial,cantidad.ToString(),precio }
            };
            // Comprueba que la tabla de libros comprados coincide con 'expectedLibros'
            Assert.True(
                detailCompra.CheckListOfLibros(expectedLibros),
                "Error: los libros mostrados en el detalle no coinciden.");

            Assert.True(detailCompra.CheckCompraDetail(
                    "Peter", "Jackson", "Calle Mayor 12", "600111222", "Visa",
                    codigoDescuento ?? "Ninguno", fechaCompra, cantidad, Preciototal),
                "Error: los datos del resumen de la compra no coinciden.");
        }

          
         

        }


    }
