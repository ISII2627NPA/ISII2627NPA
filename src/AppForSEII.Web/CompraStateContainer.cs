using AppForSEII.Web.API;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForSEII.Web
{
    // Contenedor de estado (State Container) que mantiene los datos de la compra entre distintas páginas Blazor
    public class CompraStateContainer
    {
        // Propiedad principal que guarda el estado actual de la compra (datos del cliente + lista de libros).
        // 'private set' impide que otras clases reemplacen el objeto entero, pero sí les permite leerlo y modificar sus propiedades.
        // Se inicializa con CompraItems vacío (nunca null) para evitar NullReferenceException al añadir o recorrer libros.
        public CompraForCreateDTO Compra { get; private set; } = new CompraForCreateDTO()
        {
            CompraItems = new List<CompraItemDTO>()
        };

        // Evento del patrón Observador al que se pueden suscribir las páginas Razor para enterarse de cuándo cambia el estado.
        // El '?' indica que puede ser null si ningún componente está suscrito todavía.
        public event Action? OnChange;

        // Método auxiliar que dispara el evento OnChange.
        // El operador '?.' (null-conditional) ejecuta Invoke() solo si hay al menos un suscriptor, evitando errores si es null.
        private void NotifyStateChanged() => OnChange?.Invoke();

        // Añade un libro del catálogo (LibroParaComprarDTO) al carrito (CompraItemDTO) con la cantidad indicada
        public void AddLibroToCompra(LibroParaComprarDTO libro, int cantidadSolicitada)
        {
            // Comprueba con LINQ que no exista ya ningún ítem en el carrito con el mismo LibroId (evita duplicados)
            if (!Compra.CompraItems.Any(ri => ri.LibroId == libro.Id))
                // Mapea los datos del libro seleccionado a un nuevo CompraItemDTO y lo añade a la lista del carrito
                Compra.CompraItems.Add(new CompraItemDTO()
                {
                    LibroId = libro.Id,
                    Titulo = libro.Titulo,
                    Genero = libro.Genero,
                    Editorial = libro.Editorial,
                    Cantidad = cantidadSolicitada,
                    PrecioCompra = libro.PrecioCompra,
                }
            );


            // Recalcula el precio total del carrito tras añadir el nuevo libro
            ComputeTotalPrice();
            // Avisa a los componentes suscritos de que el carrito ha cambiado para que refresquen la interfaz
            NotifyStateChanged();
        }

        // Método privado que recalcula el importe total de la compra
        private void ComputeTotalPrice()
        {
            // Recorre todos los ítems con LINQ Sum() multiplicando el precio unitario por la cantidad de cada libro
            Compra.PrecioTotal = Compra.CompraItems.Sum(ci => ci.PrecioCompra * ci.Cantidad);
        }

        // Elimina un libro concreto del carrito de la compra (usado en ListLibrosParaComprar y CreateCompra)
        public void RemoveCompraItemToCompra(CompraItemDTO item)
        {
            // Quita el elemento indicado de la lista CompraItems
            Compra.CompraItems.Remove(item);

            // Actualiza el precio total tras eliminar el libro (Flujo Alternativo 3)
            ComputeTotalPrice();

            // Notifica el cambio a la interfaz para que desaparezca de la vista y se actualice el total
            NotifyStateChanged();
        }

        // Vacía únicamente los libros del carrito, pero MANTIENE intactos los datos del cliente (Nombre, Dirección, etc.)
        public void ClearCompraCart()
        {
            // Borra todos los elementos de la lista de libros seleccionados
            Compra.CompraItems.Clear();

            // Resetea el precio total a 0 directamente (sin necesidad de llamar a Sum)
            Compra.PrecioTotal = 0;
            // Notifica a la UI para reflejar el carrito vacío
            NotifyStateChanged();
        }

        // Se llama justo después de que el POST de la compra se haya completado con éxito
        public void CompraProcessed()
        {
            // Crea un objeto CompraForCreateDTO completamente nuevo, limpiando TANTO los libros COMO los datos del cliente
            Compra = new CompraForCreateDTO()
            {
                CompraItems = new List<CompraItemDTO>()
            };

            // Notifica el reseteo completo del estado a cualquier componente suscrito
            NotifyStateChanged();
        }
    }
}