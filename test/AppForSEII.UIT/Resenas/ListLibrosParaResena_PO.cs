using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ResenarLibros
{
    public class ListLibrosParaResena_PO : PageObject
    {
        private By _filtroTipoBy = By.Id("filtroTipo");
        private By _filtroGeneroBy = By.Id("filtroGenero");
        private By _tableOfLibrosBy = By.CssSelector("table");

        public ListLibrosParaResena_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FilterLibros(string tipoLibro, string genero)
        {
            WaitForBeingVisible(_filtroTipoBy);

            var tipoEl = _driver.FindElement(_filtroTipoBy);
            tipoEl.Clear();
            if (!string.IsNullOrEmpty(tipoLibro))
                tipoEl.SendKeys(tipoLibro);

            var generoEl = _driver.FindElement(_filtroGeneroBy);
            generoEl.Clear();
            if (!string.IsNullOrEmpty(genero))
                generoEl.SendKeys(genero);

            _driver.FindElement(By.CssSelector("button.btn-primary")).Click();
            System.Threading.Thread.Sleep(2000);
        }

        public void SelectLibros(List<string> titulos)
        {
            foreach (var titulo in titulos)
            {
                By addButtonBy = By.XPath($"//table//tr[td[1][normalize-space()='{titulo}']]//button[contains(text(),'Añadir')]");
                WaitForBeingClickable(addButtonBy);
                _driver.FindElement(addButtonBy).Click();
            }
        }

        public void RemoveLibroFromCart(string titulo)
        {
            By removeButtonBy = By.XPath($"//li[contains(., '{titulo}')]//button[contains(text(),'Quitar')]");
            WaitForBeingClickable(removeButtonBy);
            _driver.FindElement(removeButtonBy).Click();
        }

        public void PressHacerResena()
        {
            By hacerResenaBy = By.XPath("//button[contains(text(),'Hacer reseña')]");
            WaitForBeingClickable(hacerResenaBy);
            _driver.FindElement(hacerResenaBy).Click();
        }

        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tableOfLibrosBy);
        }

        public bool CheckLibroEnCarrito(string titulo)
        {
            return _driver.PageSource.Contains(titulo);
        }

        public bool CheckHacerResenaNotVisible()
        {
            return _driver.FindElements(By.XPath("//button[contains(text(),'Hacer reseña')]")).Count == 0;
        }

        public bool CheckMessageErrorNoLibros(string expectedMessage)
        {
            return _driver.PageSource.Contains(expectedMessage);
        }
    }
}