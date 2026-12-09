using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System.Collections.Generic;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CU_ResenarLibros
{
    // Page Object para interactuar con la vista de selección de libros (ListLibrosParaResenar.razor)
    public class ListLibrosParaResena_PO : PageObject
    {
        // Localizadores de los campos de filtro y de la tabla de libros disponibles
        private By _filtroTipoBy = By.Id("filtroTipo");
        private By _filtroGeneroBy = By.Id("filtroGenero");
        private By _tableOfLibrosBy = By.CssSelector("table");

        public ListLibrosParaResena_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Flujo Alternativo 0: rellena los filtros de tipo y género, pulsa Filtrar y espera a que recargue la tabla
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
            // Pausa para dar tiempo a que la API devuelva los libros filtrados
            System.Threading.Thread.Sleep(2000);
        }

        // Busca cada libro por su título en la primera columna de la tabla y pulsa su botón "Añadir"
        public void SelectLibros(List<string> titulos)
        {
            foreach (var titulo in titulos)
            {
                By addButtonBy = By.XPath($"//table//tr[td[1][normalize-space()='{titulo}']]//button[contains(text(),'Añadir')]");
                WaitForBeingClickable(addButtonBy);
                _driver.FindElement(addButtonBy).Click();
            }
        }

        // Quita un libro concreto del carrito lateral pulsando su botón "Quitar"
        public void RemoveLibroFromCart(string titulo)
        {
            By removeButtonBy = By.XPath($"//li[contains(., '{titulo}')]//button[contains(text(),'Quitar')]");
            WaitForBeingClickable(removeButtonBy);
            _driver.FindElement(removeButtonBy).Click();
        }

        // Pulsa "Hacer reseña" para avanzar a la vista de creación
        public void PressHacerResena()
        {
            By hacerResenaBy = By.XPath("//button[contains(text(),'Hacer reseña')]");
            WaitForBeingClickable(hacerResenaBy);
            _driver.FindElement(hacerResenaBy).Click();
        }

        // Comprueba que las filas de la tabla coincidan con los libros esperados usando el método de PageObject
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tableOfLibrosBy);
        }

        // Flujo Alternativo 1: verifica que el botón "Hacer reseña" no existe en el DOM cuando el carrito está vacío
        public bool CheckHacerResenaNotVisible()
        {
            return _driver.FindElements(By.XPath("//button[contains(text(),'Hacer reseña')]")).Count == 0;
        }
    }
}