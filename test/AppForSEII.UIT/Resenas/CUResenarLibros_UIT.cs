using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ResenarLibros
{
    public class CUResenarLibros_UIT : UC_UIT
    {
        // Datos reales de SeedData.cs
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

        private ListLibrosParaResena_PO listLibros;
        private CreateResena_PO createResena;
        private DetailResena_PO detailResena;

        public CUResenarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listLibros = new ListLibrosParaResena_PO(_driver, _output);
            createResena = new CreateResena_PO(_driver, _output);
            detailResena = new DetailResena_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        private void InitialStepsForResenarLibros_UIT()
        {
            Precondition_perform_login();
            listLibros.WaitForBeingVisible(By.CssSelector("a[href='Account/Manage']"));
            listLibros.WaitForBeingClickable(By.Id("SelectLibrosResena"));
            _driver.FindElement(By.Id("SelectLibrosResena")).Click();
        }

        // Flujo Básico completo (Pasos 1-8)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_1_BasicFlow()
        {
            // Arrange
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

            // Act
            InitialStepsForResenarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.PressHacerResena();

            createResena.FillInResenaInfo(nombre, apellidos, direccion, telefono, tituloResena);
            createResena.FillInLibroResena(libroId1, calificacion, descripcion);
            createResena.PressPublicarResena();

            // Assert
            Assert.True(
                detailResena.CheckResenaDetail(tituloResena, nombre, apellidos, telefono, DateTime.Today),
                "Error: los datos del resumen de la reseña no coinciden.");
            Assert.True(
                detailResena.CheckListOfLibrosResenados(expectedLibros),
                "Error: los libros mostrados en el detalle de la reseña no coinciden.");
        }

        // Flujo Alternativo 0: filtrar por tipo de libro, por género y por ambos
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
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { titulo, autor, tipo, genero, editorial }
            };

            // Act
            InitialStepsForResenarLibros_UIT();
            listLibros.FilterLibros(filtroTipo, filtroGenero);

            // Assert
            Assert.True(listLibros.CheckListOfLibros(expectedLibros));
        }

        // Flujo Alternativo 1: si no hay libros seleccionados, no está activa la opción de continuar
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_5_AF1_HacerResenaNotAvailableWhenCartEmpty()
        {
            // Act
            InitialStepsForResenarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.RemoveLibroFromCart(libroTitulo1);

            // Assert
            Assert.True(
                listLibros.CheckHacerResenaNotVisible(),
                "El botón 'Hacer reseña' no debería estar disponible con el carrito vacío.");
        }

        // Flujo Alternativo 2: eliminar un libro de la lista de libros a reseñar
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_6_AF2_RemoveLibroFromResena()
        {
            // Arrange
            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroTipo1, libroEditorial1 }
            };

            // Act
            InitialStepsForResenarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            listLibros.PressHacerResena();
            createResena.RemoveLibro(libroId3);

            // Assert
            Assert.True(createResena.CheckListOfResenaItems(expectedItems));
        }

        // Flujo Alternativo 3: errores por datos obligatorios vacíos o formato incorrecto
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
            // Act
            InitialStepsForResenarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.PressHacerResena();

            createResena.FillInResenaInfo(nombre, apellidos, direccion, telefono, tituloResena);
            createResena.FillInLibroResena(libroId1, 4);
            createResena.PressPublicarResena();

            // Assert
            Assert.True(
                createResena.CheckValidationError(expectedError),
                $"Se esperaba el error: {expectedError}");
        }

        // Flujo Alternativo 4: modificar libros seleccionados sin perder los datos introducidos
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_12_AF4_ModifySelectedLibrosPreservesUserInfo()
        {
            // Arrange
            string nombre = "Peter";
            string apellidos = "Jackson";
            string direccion = "Calle Mayor 12, Albacete";
            string telefono = "600000000";
            string tituloResena = "Resena: Gran obra";

            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroTipo1, libroEditorial1 }
            };

            // Act
            InitialStepsForResenarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            listLibros.PressHacerResena();

            createResena.FillInResenaInfo(nombre, apellidos, direccion, telefono, tituloResena);
            createResena.PressModifyLibros();

            listLibros.RemoveLibroFromCart(libroTitulo3);
            listLibros.PressHacerResena();

            // Assert
            Assert.True(createResena.CheckListOfResenaItems(expectedItems));
            Assert.True(createResena.CheckResenaInfoPreserved(nombre, apellidos, direccion, telefono, tituloResena));
        }
    }
}