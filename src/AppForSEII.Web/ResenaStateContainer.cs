using AppForSEII.Web.API;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForSEII.Web
{
    // Servicio en memoria para mantener los datos de la reseña y los libros elegidos al cambiar de vista
    public class ResenaStateContainer
    {
        // DTO con la reseña en curso; inicializo la lista de ítems vacía para evitar nulos
        public ResenaForCreateDTO Resena { get; private set; } = new ResenaForCreateDTO()
        {
            ResenaItems = new List<ResenaItemDTO>()
        };

        // Guardo aquí la calificación media de cada libro por su Id para mostrarla en la vista de creación
        private readonly Dictionary<int, double> _calificacionesMedias = new();

        // Evento para avisar a los componentes Blazor cuando cambia el estado y que se actualicen
        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        // Añade un libro al carrito de reseña si no estaba ya seleccionado
        public void AddLibroToResena(LibroParaReseñarDTO libro)
        {
            if (!Resena.ResenaItems.Any(ri => ri.LibroId == libro.Id))
            {
                Resena.ResenaItems.Add(new ResenaItemDTO()
                {
                    LibroId = libro.Id,
                    Titulo = libro.Titulo,
                    Editorial = libro.Editorial,
                    TipoLibro = libro.TipoLibro,
                    Calificacion = 1,
                    Descripcion = ""
                });

                _calificacionesMedias[libro.Id] = libro.CalificacionMedia;
                NotifyStateChanged();
            }
        }

        // Devuelve la calificación media guardada de un libro (o 0 si no está en el diccionario)
        public double GetCalificacionMedia(int libroId)
        {
            return _calificacionesMedias.TryGetValue(libroId, out var media) ? media : 0;
        }

        // Quita un libro concreto de la lista de reseña y borra su calificación media asociada
        public void RemoveResenaItem(ResenaItemDTO item)
        {
            Resena.ResenaItems.Remove(item);
            _calificacionesMedias.Remove(item.LibroId);
            NotifyStateChanged();
        }

        // Vacía solo los libros seleccionados sin borrar los datos del formulario
        public void ClearResenaCart()
        {
            Resena.ResenaItems.Clear();
            _calificacionesMedias.Clear();
            NotifyStateChanged();
        }

        // Reinicia toda la reseña desde cero una vez publicada correctamente
        public void ResenaProcessed()
        {
            Resena = new ResenaForCreateDTO()
            {
                ResenaItems = new List<ResenaItemDTO>()
            };
            _calificacionesMedias.Clear();
            NotifyStateChanged();
        }
    }
}