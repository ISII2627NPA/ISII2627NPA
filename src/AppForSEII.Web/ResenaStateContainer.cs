using AppForSEII.Web.API;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForSEII.Web
{
    public class ResenaStateContainer
    {
        public ResenaForCreateDTO Resena { get; private set; } = new ResenaForCreateDTO()
        {
            ResenaItems = new List<ResenaItemDTO>()
        };

        private readonly Dictionary<int, double> _calificacionesMedias = new();

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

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

        public double GetCalificacionMedia(int libroId)
        {
            return _calificacionesMedias.TryGetValue(libroId, out var media) ? media : 0;
        }

        public void RemoveResenaItem(ResenaItemDTO item)
        {
            Resena.ResenaItems.Remove(item);
            _calificacionesMedias.Remove(item.LibroId);
            NotifyStateChanged();
        }

        public void ClearResenaCart()
        {
            Resena.ResenaItems.Clear();
            _calificacionesMedias.Clear();
            NotifyStateChanged();
        }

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