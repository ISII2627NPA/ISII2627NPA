using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Threading;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    public class ListLibrosParaComprar_PO : PageObject
    {
        private By _inputGeneroBy = By.Id("inputGenero");
        private By _precioMaximoBy = By.Id("precioMaximo");
        private By _searchLibrosBy = By.Id("searchLibros");
        private By _tableOfLibrosBy = By.Id("TableOfLibros");
        private By _comprarLibrosButtonBy = By.Id("comprarLibrosButton");

        private IWebElement _inputGenero() => _driver.FindElement(_inputGeneroBy);
        private IWebElement _precioMaximo() => _driver.FindElement(_precioMaximoBy);
        private IWebElement _searchLibrosButton() => _driver.FindElement(_searchLibrosBy);
        private IWebElement _comprarLibrosButton() => _driver.FindElement(_comprarLibrosButtonBy);

        public ListLibrosParaComprar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FilterLibros(string genero, string precioMaximo)
        {
            WaitForBeingVisible(_inputGeneroBy);

            _inputGenero().Clear();
            if (!string.IsNullOrEmpty(genero))
                _inputGenero().SendKeys(genero);

            _precioMaximo().Clear();
            if (!string.IsNullOrEmpty(precioMaximo))
                _precioMaximo().SendKeys(precioMaximo);

            _searchLibrosButton().Click();
            Thread.Sleep(2000);
        }

        public void SelectLibros(List<string> titulos)
        {
            foreach (var titulo in titulos)
            {
                By addButtonBy = By.Id($"libroToBuy_{titulo}");
                WaitForBeingClickable(addButtonBy);
                _driver.FindElement(addButtonBy).Click();
            }
        }

        public void RemoveLibroFromCart(string titulo)
        {
            By itemBy = By.Id($"LibroSelected_{titulo}");
            By removeButtonBy = By.XPath($"//li[@id='LibroSelected_{titulo}']//button");
            WaitForBeingClickable(removeButtonBy);
            _driver.FindElement(removeButtonBy).Click();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElements(itemBy).Count == 0);
        }

        public void ContinuarAComprar()
        {
            WaitForBeingClickable(_comprarLibrosButtonBy);
            _comprarLibrosButton().Click();
        }

        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tableOfLibrosBy);
        }

        public bool CheckComprarButtonDisabled()
        {
            WaitForBeingVisible(_comprarLibrosButtonBy);
            return !_comprarLibrosButton().Enabled;
        }

        public bool CheckMessageErrorNoLibros(string expectedMessage)
        {
            WaitForBeingVisible(_tableOfLibrosBy);
            return _driver.PageSource.Contains(expectedMessage);
        }
    }
}