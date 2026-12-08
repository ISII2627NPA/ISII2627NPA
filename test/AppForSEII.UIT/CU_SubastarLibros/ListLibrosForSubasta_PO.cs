// Espacios de nombres: clase base PageObject, Selenium WebDriver, colecciones genéricas y salida de pruebas xUnit
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_Subastar
{
    // Page Object que encapsula los elementos e interacciones de la vista de selección de libros (ListLibrosForSubasta.razor)
    public class ListLibrosForSubasta_PO : PageObject
    {
        // Localizadores (By.Id) de los controles interactivos: campos de filtro y botones de búsqueda y avance
        private By _inputTituloBy = By.Id("inputTitulo");
        private By _inputEditorialBy = By.Id("inputEditorial");
        private By _buttonBuscarBy = By.Id("buttonBuscar");
        private By _buttonPujarBy = By.Id("buttonPujar");

        // Localizadores de los contenedores de salida: tabla de catálogo, carrito de seleccionados y alertas de error
        private By _tableOfLibrosBy = By.Id("TableOfLibros");
        private By _listSeleccionadosBy = By.Id("ListLibrosSeleccionados");
        private By _errorsShownBy = By.Id("ErrorsShown");
        private By _errorCarritoBy = By.Id("ErrorCarrito");

        // Métodos auxiliares que buscan y devuelven el IWebElement en tiempo de ejecución para evitar referencias obsoletas (stale)
        private IWebElement _inputTitulo() => _driver.FindElement(_inputTituloBy);
        private IWebElement _inputEditorial() => _driver.FindElement(_inputEditorialBy);
        private IWebElement _buttonBuscar() => _driver.FindElement(_buttonBuscarBy);
        private IWebElement _buttonPujar() => _driver.FindElement(_buttonPujarBy);

        // Constructor que pasa el WebDriver y la salida de diagnóstico (ITestOutputHelper) a la clase base PageObject
        public ListLibrosForSubasta_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Flujo Alternativo 1: rellena los filtros de título y editorial y pulsa el botón Buscar
        public void FilterLibros(string tituloFilter, string editorialFilter)
        {
            // Espera a que el campo de filtro de título esté visible en la vista antes de interactuar
            WaitForBeingVisible(_inputTituloBy);

            // Limpia cualquier texto previo e introduce el filtro por título
            _inputTitulo().Clear();
            _inputTitulo().SendKeys(tituloFilter);

            // Limpia cualquier texto previo e introduce el filtro por editorial
            _inputEditorial().Clear();
            _inputEditorial().SendKeys(editorialFilter);

            // Espera a que el botón Buscar sea clicable y lanza la búsqueda
            WaitForBeingClickable(_buttonBuscarBy);
            _buttonBuscar().Click();

            // Esperamos 2 segundos a que se recargue la tabla desde la API (igual que en el ejemplo)
            System.Threading.Thread.Sleep(2000);
        }

        // Flujo Básico 3: recorre una lista de títulos y pulsa el botón "Añadir" de cada libro en la tabla
        public void SelectLibros(List<string> titulosLibros)
        {
            foreach (var titulo in titulosLibros)
            {
                // Localiza dinámicamente el botón correspondiente al título del libro y hace clic en él
                WaitForBeingClickable(By.Id($"libroToSubasta_{titulo}"));
                _driver.FindElement(By.Id($"libroToSubasta_{titulo}")).Click();
            }
        }

        // Flujo Alternativo 3: pulsa el botón "X" del carrito para quitar el libro indicado
        public void RemoveLibroFromCart(string tituloLibro)
        {
            WaitForBeingClickable(By.Id($"removeLibro_{tituloLibro}"));
            _driver.FindElement(By.Id($"removeLibro_{tituloLibro}")).Click();
        }

        // Pulsa el botón "Continuar a Pujar" para intentar avanzar hacia la vista CreateSubasta
        public void ContinuarAPujar()
        {
            WaitForBeingClickable(_buttonPujarBy);
            _buttonPujar().Click();
        }

        // Comprueba que las filas visibles en el cuerpo de la tabla de libros coincidan con las esperadas (método heredado de PageObject)
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tableOfLibrosBy);
        }

        // Verifica si el título de un libro concreto aparece dentro de la lista del carrito de seleccionados
        public bool CheckLibroEnCarrito(string tituloLibro)
        {
            WaitForBeingVisible(_listSeleccionadosBy);
            return _driver.FindElement(_listSeleccionadosBy).Text.Contains(tituloLibro);
        }

        // Verifica que el carrito muestra el texto por defecto indicando que no hay libros añadidos
        public bool CheckCarritoVacio()
        {
            WaitForBeingVisible(_listSeleccionadosBy);
            return _driver.FindElement(_listSeleccionadosBy).Text.Contains("Aún no has añadido ningún libro.");
        }

        // Flujo Alternativo 0: comprueba si la alerta general (#ErrorsShown) contiene el mensaje de aviso esperado
        public bool CheckMessageError(string expectedError)
        {
            WaitForBeingVisible(_errorsShownBy);
            return _driver.FindElement(_errorsShownBy).Text.Contains(expectedError);
        }

        // Flujo Alternativo 4: comprueba si la alerta del carrito (#ErrorCarrito) muestra el error al continuar sin libros
        public bool CheckErrorCarrito(string expectedError)
        {
            WaitForBeingVisible(_errorCarritoBy);
            return _driver.FindElement(_errorCarritoBy).Text.Contains(expectedError);
        }
    }
}