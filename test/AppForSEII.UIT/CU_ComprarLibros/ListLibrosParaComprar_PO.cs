using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Threading;
using Xunit.Abstractions;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    // Esta clase simula a un usuario pulsando botones y escribiendo en la pantalla de "ListLibrosParaComprar"
    public class ListLibrosParaComprar_PO : PageObject
    {
        // Guardamos los "id" del HTML para saber dónde está cada caja, botón o tabla en la pantalla
        private By _inputGeneroBy = By.Id("inputGenero");
        private By _precioMaximoBy = By.Id("precioMaximo");
        private By _searchLibrosBy = By.Id("searchLibros");
        private By _tableOfLibrosBy = By.Id("TableOfLibros");
        private By _comprarLibrosButtonBy = By.Id("comprarLibrosButton");

        // Atajos para coger esos botones/cajas de la pantalla justo cuando los vamos a tocar
        private IWebElement _inputGenero() => _driver.FindElement(_inputGeneroBy);
        private IWebElement _precioMaximo() => _driver.FindElement(_precioMaximoBy);
        private IWebElement _searchLibrosButton() => _driver.FindElement(_searchLibrosBy);
        private IWebElement _comprarLibrosButton() => _driver.FindElement(_comprarLibrosButtonBy);

        // Esto solo sirve para conectar esta clase con el navegador de Selenium (no se toca)
        public ListLibrosParaComprar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Escribe los filtros y pulsa "Buscar". Si no quieres usar un filtro, pásale "" (vacío).
        public void FilterLibros(string genero, string precioMaximo)
        {
            // Espera a que aparezca la caja de género (señal de que la página ya cargó)
            WaitForBeingVisible(_inputGeneroBy);

            // Borra lo que hubiera escrito antes (IMPORTANTE si filtras 2 veces en el examen) y escribe el género
            _inputGenero().Clear();
            if (!string.IsNullOrEmpty(genero))
                // SendKeys escribe el texto en la caja como si lo teclearas tú (siempre añade al final, no borra)
                _inputGenero().SendKeys(genero);

            // Igual con el precio: borra lo anterior y escribe el nuevo precio
            _precioMaximo().Clear();
            if (!string.IsNullOrEmpty(precioMaximo))
                _precioMaximo().SendKeys(precioMaximo);

            // Pulsa el botón de buscar y espera 2 segundos a que la tabla se actualice
            _searchLibrosButton().Click();
            Thread.Sleep(2000);
        }

        // Recibe una lista de títulos (uno o varios) y los va añadiendo al carrito uno por uno
        public void SelectLibros(List<string> titulos)
        {
            foreach (var titulo in titulos) // Repite los 3 pasos siguientes para cada libro de la lista
            {
                // Monta el id del botón de ese libro concreto (ej: "libroToBuy_1984")
                By addButtonBy = By.Id($"libroToBuy_{titulo}");
                // Espera a que el botón aparezca y se pueda pulsar
                WaitForBeingClickable(addButtonBy);
                // Busca el botón en la pantalla y hace clic para añadirlo al carrito
                _driver.FindElement(addButtonBy).Click();
            }
        }

        // Quita un libro concreto del carrito lateral de la pantalla de listado
        public void RemoveLibroFromCart(string titulo)
        {
            // Localiza la fila (<li>) de ese libro en el carrito (ej: "LibroSelected_1984")
            By itemBy = By.Id($"LibroSelected_{titulo}");
            // Como el botón de borrar no tiene id propio, busca el <button> que está dentro de ese <li>
            By removeButtonBy = By.XPath($"//li[@id='LibroSelected_{titulo}']//button");

            // Espera a que el botón se pueda pulsar y hace clic para quitar el libro
            WaitForBeingClickable(removeButtonBy);
            _driver.FindElement(removeButtonBy).Click();

            // Prepara una espera de hasta 10 segundos (sigue en cuanto se cumpla, no espera fijo 10s)
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            // Espera hasta que el libro desaparezca de verdad del carrito (0 elementos encontrados con ese id)
            wait.Until(d => d.FindElements(itemBy).Count == 0);
        }

        // Pulsa "Continuar a Comprar" para pasar a la pantalla de rellenar datos (CreateCompra)
        public void ContinuarAComprar()
        {
            WaitForBeingClickable(_comprarLibrosButtonBy);
            _comprarLibrosButton().Click();
        }

        // Comprueba si la tabla de libros muestra exactamente las filas que le pasas en expectedLibros
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tableOfLibrosBy);
        }

        // Devuelve true si el botón "Continuar a Comprar" está desactivado (gris / no se puede pulsar)
        public bool CheckComprarButtonDisabled()
        {
            WaitForBeingVisible(_comprarLibrosButtonBy);
            return !_comprarLibrosButton().Enabled;
        }

        // Mira si el mensaje de error (ej: "No se encontraron libros") aparece escrito en la página
        public bool CheckMessageErrorNoLibros(string expectedError)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            try
            {
                return wait.Until(d => d.PageSource.Contains(expectedError));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }
    }
}