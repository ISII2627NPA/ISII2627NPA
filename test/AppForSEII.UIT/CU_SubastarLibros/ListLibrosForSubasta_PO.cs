using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_Subastar
{
    public class ListLibrosForSubasta_PO : PageObject
    {
        private By _inputTituloBy = By.Id("inputTitulo");
        private By _inputEditorialBy = By.Id("inputEditorial");
        private By _buttonBuscarBy = By.Id("buttonBuscar");
        private By _buttonPujarBy = By.Id("buttonPujar");

        private By _tableOfLibrosBy = By.Id("TableOfLibros");
        private By _listSeleccionadosBy = By.Id("ListLibrosSeleccionados");
        private By _errorsShownBy = By.Id("ErrorsShown");
        private By _errorCarritoBy = By.Id("ErrorCarrito");

        private IWebElement _inputTitulo() => _driver.FindElement(_inputTituloBy);
        private IWebElement _inputEditorial() => _driver.FindElement(_inputEditorialBy);
        private IWebElement _buttonBuscar() => _driver.FindElement(_buttonBuscarBy);
        private IWebElement _buttonPujar() => _driver.FindElement(_buttonPujarBy);

        public ListLibrosForSubasta_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FilterLibros(string tituloFilter, string editorialFilter)
        {
            WaitForBeingVisible(_inputTituloBy);

            _inputTitulo().Clear();
            _inputTitulo().SendKeys(tituloFilter);

            _inputEditorial().Clear();
            _inputEditorial().SendKeys(editorialFilter);

            WaitForBeingClickable(_buttonBuscarBy);
            _buttonBuscar().Click();

            // Esperamos 2 segundos a que se recargue la tabla desde la API (igual que en el ejemplo)
            System.Threading.Thread.Sleep(2000);
        }

        public void SelectLibros(List<string> titulosLibros)
        {
            foreach (var titulo in titulosLibros)
            {
                WaitForBeingClickable(By.Id($"libroToSubasta_{titulo}"));
                _driver.FindElement(By.Id($"libroToSubasta_{titulo}")).Click();
            }
        }

        public void RemoveLibroFromCart(string tituloLibro)
        {
            WaitForBeingClickable(By.Id($"removeLibro_{tituloLibro}"));
            _driver.FindElement(By.Id($"removeLibro_{tituloLibro}")).Click();
        }

        public void ContinuarAPujar()
        {
            WaitForBeingClickable(_buttonPujarBy);
            _buttonPujar().Click();
        }

        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tableOfLibrosBy);
        }

        public bool CheckLibroEnCarrito(string tituloLibro)
        {
            WaitForBeingVisible(_listSeleccionadosBy);
            return _driver.FindElement(_listSeleccionadosBy).Text.Contains(tituloLibro);
        }

        public bool CheckCarritoVacio()
        {
            WaitForBeingVisible(_listSeleccionadosBy);
            return _driver.FindElement(_listSeleccionadosBy).Text.Contains("Aún no has añadido ningún libro.");
        }

        public bool CheckMessageError(string expectedError)
        {
            WaitForBeingVisible(_errorsShownBy);
            return _driver.FindElement(_errorsShownBy).Text.Contains(expectedError);
        }

        public bool CheckErrorCarrito(string expectedError)
        {
            WaitForBeingVisible(_errorCarritoBy);
            return _driver.FindElement(_errorCarritoBy).Text.Contains(expectedError);
        }
    }
}