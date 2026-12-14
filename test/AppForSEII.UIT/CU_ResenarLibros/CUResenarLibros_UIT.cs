using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ResenarLibros
{
    // Pruebas funcionales de interfaz (UIT) para el Caso de Uso 4 (Reseñar Libros).
    // Hereda de UC_UIT, que gestiona el ciclo de vida del navegador y el login.
    public class CUResenarLibros_UIT : UC_UIT
    {
        // Constantes con los datos reales de SeedData.cs para usarlas en filtros y aserciones
        private const int libroId1 = 1;
        private const string libroTitulo1 = "Dune";
        private const string libroAutor1 = "Frank Herbert";
        private const string libroEditorial1 = "Minotauro";
        private const string libroTipo1 = "Edición de bolsillo";
        private const string libroGenero1 = "Ciencia Ficción";

        private const string libroTitulo2 = "Los Pilares de la Tierra";
        private const string libroAutor2 = "Ken Follett";
        private const string libroTipo2 = "Edición en tapa dura";
        private const string libroGenero2 = "Novela Histórica";
        private const string libroEditorial2 = "Planeta";

        private const int libroId3 = 3;
        private const string libroTitulo3 = "1984";
        private const string libroAutor3 = "George Orwell";
        private const string libroEditorial3 = "Penguin";
        private const string libroTipo3 = "Edición de bolsillo";
        private const string libroGenero3 = "Drama";

        // Page Objects correspondientes a las tres vistas del caso de uso
        private ListLibrosParaResena_PO listLibros;
        private CreateResena_PO createResena;
        private DetailResena_PO detailResena;

        // Se ejecuta antes de cada test: abre la web e instancia los Page Objects
        public CUResenarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listLibros = new ListLibrosParaResena_PO(_driver, _output);
            createResena = new CreateResena_PO(_driver, _output);
            detailResena = new DetailResena_PO(_driver, _output);
        }

        // Precondición del UC4: inicio sesión con un cliente de prueba registrado
        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        // Pasos comunes a todos los tests: hacer login, esperar a que cargue la sesión y abrir la vista de reseñas
        private void InitialStepsForResenarLibros_UIT()
        {
            Precondition_perform_login();
            listLibros.WaitForBeingVisible(By.CssSelector("a[href='Account/Manage']"));
            listLibros.WaitForBeingClickable(By.Id("SelectLibrosResena"));
            _driver.FindElement(By.Id("SelectLibrosResena")).Click();
        }

        // Flujo Básico completo (UC4_1): selecciona un libro, rellena todos los datos y publica la reseña
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_1_BasicFlow()
        {
            // Arrange: preparo los datos válidos y la fila esperada en la tabla de detalle
            string nombre = "Peter";
            string apellidos = "Jackson";
            string direccion = "Calle Mayor 12, Albacete";
            string telefono = "600000000";
            string tituloResena = "Resena: Gran obra";
            int calificacion = 5;
            string descripcion = "Una obra maestra imprescindible de la ciencia ficción.";

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroEditorial1, libroTipo1, $"{calificacion} / 5", descripcion }
            };

            // Act: entro al flujo, elijo "Dune", completo el formulario y publico
            InitialStepsForResenarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.PressHacerResena();

            createResena.FillInResenaInfo(nombre, apellidos, direccion, telefono, tituloResena);
            createResena.FillInLibroResena(libroId1, calificacion, descripcion);
            createResena.PressPublicarResena();

            // Assert: compruebo tanto el resumen como la tabla de libros reseñados en DetailResena
            Assert.True(
                detailResena.CheckResenaDetail(tituloResena, nombre, apellidos, telefono, DateTime.Today),
                "Error: los datos del resumen de la reseña no coinciden.");
            Assert.True(
                detailResena.CheckListOfLibrosResenados(expectedLibros),
                "Error: los libros mostrados en el detalle de la reseña no coinciden.");
        }

        // Flujo Alternativo 0 (UC4_2, UC4_3 y UC4_4): filtrar por tipo, por género y por ambos a la vez
        [Theory]
        [InlineData(libroTitulo2, libroAutor2, libroTipo2, libroGenero2, libroEditorial2, libroTipo2, "")]
        [InlineData(libroTitulo3, libroAutor3, libroTipo3, libroGenero3, libroEditorial3, "", "Drama")]
        [InlineData(libroTitulo1, libroAutor1, libroTipo1, libroGenero1, libroEditorial1, "Edición de bolsillo", "Ciencia Ficción")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_2_3_4_AF0_FilteringByTipoAndGenero(
            string titulo,
            string autor,
            string tipo,
            string genero,
            string editorial,
            string filtroTipo,
            string filtroGenero)
        {
            // Arrange: defino la fila exacta que debe devolver la tabla tras aplicar el filtro
            var expectedLibros = new List<string[]>
            {
                new string[] { titulo, autor, tipo, genero, editorial }
            };

            // Act: accedo a la lista y filtro según el caso de InlineData
            InitialStepsForResenarLibros_UIT();
            listLibros.FilterLibros(filtroTipo, filtroGenero);

            // Assert: verifico que solo aparece el libro esperado
            Assert.True(listLibros.CheckListOfLibros(expectedLibros));
        }

        // Flujo Alternativo 1 (UC4_5): si el carrito queda vacío, el botón "Hacer reseña" no debe estar disponible
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_5_AF1_HacerResenaNotAvailableWhenCartEmpty()
        {
            // Act: añado un libro y lo vuelvo a quitar para dejar el carrito vacío
            InitialStepsForResenarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.RemoveLibroFromCart(libroTitulo1);

            // Assert: compruebo que el botón "Hacer reseña" desaparece de la vista
            Assert.True(
                listLibros.CheckHacerResenaNotVisible(),
                "El botón 'Hacer reseña' no debería estar disponible con el carrito vacío.");
        }

        // Flujo Alternativo 2 (UC4_6): eliminar un libro directamente desde la tabla de Crear Reseña
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_6_AF2_RemoveLibroFromResena()
        {
            // Arrange: tras quitar "1984", en la tabla solo debe quedar "Dune"
            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroTipo1, libroEditorial1 }
            };

            // Act: selecciono dos libros, paso a crear reseña y elimino "1984"
            InitialStepsForResenarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            listLibros.PressHacerResena();
            createResena.RemoveLibro(libroId3);

            // Assert: compruebo que únicamente sigue listado "Dune"
            Assert.True(createResena.CheckListOfResenaItems(expectedItems));
        }

        // Flujo Alternativo 3 (UC4_7 a UC4_11): valida que aparezca el error correspondiente al dejar vacío cada campo obligatorio
        [Theory]
        [InlineData("", "Jackson", "Calle Mayor 12, Albacete", "600000000", "Resena: Gran obra", "The Nombre field is required.")]
        [InlineData("Peter", "", "Calle Mayor 12, Albacete", "600000000", "Resena: Gran obra", "The Apellidos field is required.")]
        [InlineData("Peter", "Jackson", "", "600000000", "Resena: Gran obra", "The Direccion field is required.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12, Albacete", "", "Resena: Gran obra", "The Telefono field is required.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 12, Albacete", "600000000", "", "The Titulo field is required.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_7_8_9_10_11_AF3_TestingErrorsMandatoryData(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string tituloResena,
            string expectedError)
        {
            // Act: elijo un libro, relleno el formulario dejando un campo vacío e intento publicar
            InitialStepsForResenarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.PressHacerResena();

            createResena.FillInResenaInfo(nombre, apellidos, direccion, telefono, tituloResena);
            createResena.FillInLibroResena(libroId1, 4);
            createResena.PressPublicarResena();

            // Assert: verifico que se muestra el mensaje de validación esperado
            Assert.True(
                createResena.CheckValidationError(expectedError),
                $"Se esperaba el error: {expectedError}");
        }

        // Flujo Alternativo 4 (UC4_12): volver a modificar libros manteniendo los datos que ya había escrito en el formulario
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_12_AF4_ModifySelectedLibrosPreservesUserInfo()
        {
            // Arrange: datos del cliente que deben conservarse y libro que debe quedar tras modificar
            string nombre = "Peter";
            string apellidos = "Jackson";
            string direccion = "Calle Mayor 12, Albacete";
            string telefono = "600000000";
            string tituloResena = "Resena: Gran obra";

            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroTipo1, libroEditorial1 }
            };

            // Act: elijo dos libros, relleno el formulario, vuelvo atrás para quitar "1984" y regreso a Crear Reseña
            InitialStepsForResenarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            listLibros.PressHacerResena();

            createResena.FillInResenaInfo(nombre, apellidos, direccion, telefono, tituloResena);
            createResena.PressModifyLibros();

            listLibros.RemoveLibroFromCart(libroTitulo3);
            listLibros.PressHacerResena();

            // Assert: verifico que solo queda "Dune" y que ResenaState conservó todos los campos del formulario
            Assert.True(createResena.CheckListOfResenaItems(expectedItems));
            Assert.True(createResena.CheckResenaInfoPreserved(nombre, apellidos, direccion, telefono, tituloResena));
        }
    






        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_1_Examen()
        {
            string nombre = "Peter";
            string apellidos = "Jackson";
            string direccion = "Calle Mayor 12, Albacete";
            string telefono = "600000000";
            string tituloResena = "Resena: Gran obra";
            int calificacion = 5;
            string descripcion = "Una obra maestra imprescindible de la ciencia ficción.";


            var filtroTipo = new List<string[]>
            {
                new string[] { libroTitulo2, libroAutor2, libroTipo2, libroGenero2, libroEditorial2 }
            };
            var filtroGenero = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroTipo1, libroGenero1, libroEditorial1 }
            };
            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroTipo1, libroEditorial1 }
            };
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroEditorial1, libroTipo1, $"{calificacion} / 5", descripcion }
            };



            // 1) y 2)
            InitialStepsForResenarLibros_UIT();
            listLibros.FilterLibros(libroTipo2,"");
            Assert.True(listLibros.CheckListOfLibros(filtroTipo));
            listLibros.SelectLibros(new List<string>{libroTitulo2});

            // 3) y 4)
            listLibros.FilterLibros("",libroGenero1);
            Assert.True(listLibros.CheckListOfLibros(filtroGenero));
            listLibros.SelectLibros(new List<string>{libroTitulo1});

            // 5
            listLibros.RemoveLibroFromCart(libroTitulo2);
            listLibros.PressHacerResena();
            Assert.True(createResena.CheckListOfResenaItems(expectedItems));
            createResena.FillInResenaInfo(nombre, apellidos, direccion, telefono, tituloResena);
            createResena.FillInLibroResena(libroId1, calificacion, descripcion);
            createResena.PressPublicarResena();
            
          
            Assert.True(
                detailResena.CheckResenaDetail(tituloResena, nombre, apellidos, telefono, DateTime.Today),
                "Error: los datos del resumen de la reseña no coinciden.");
            Assert.True(
                detailResena.CheckListOfLibrosResenados(expectedLibros),
                "Error: los libros mostrados en el detalle de la reseña no coinciden.");
        }
    }
}
