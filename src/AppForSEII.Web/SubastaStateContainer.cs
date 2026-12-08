// Importa los DTOs generados a partir de la API (SubastaForCreateDTO, SubastaItemDTO, LibroParaSubastarDTO)
using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    // Contenedor de estado en memoria (inyectado como servicio) que mantiene los datos de la subasta
    // y los libros seleccionados al navegar entre vistas (por ejemplo, entre ListLibrosForSubasta y CreateSubasta)
    public class SubastaStateContainer
    {
        // Almacena el DTO principal de la subasta en curso (solo esta clase puede reemplazar la instancia gracias a 'private set')
        // Se inicializa con la lista de ítems vacía para evitar errores de referencia nula (NullReferenceException)
        public SubastaForCreateDTO Subasta { get; private set; } = new SubastaForCreateDTO()
        {
            SubastaItems = new List<SubastaItemDTO>()
        };

        // Evento al que pueden suscribirse los componentes Blazor para enterarse de cuándo cambia el estado y volver a renderizarse
        public event Action? OnChange;

        // Dispara el evento OnChange solo si hay algún componente suscrito (operador condicional nulo '?')
        private void NotifyStateChanged() => OnChange?.Invoke();

        // Flujo Básico 3: Añadir libro a la lista
        public void AddLibroToSubasta(LibroParaSubastarDTO libro)
        {
            // Comprueba que el libro no esté ya en el carrito usando su Id para evitar duplicados
            if (!Subasta.SubastaItems.Any(item => item.LibroId == libro.Id))
            {
                // Mapea los datos básicos del libro seleccionado a un SubastaItemDTO y lo añade a la lista
                Subasta.SubastaItems.Add(new SubastaItemDTO()
                {
                    LibroId = libro.Id,
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                    Editorial = libro.Editorial
                });
                // Notifica a las vistas suscritas que el carrito se ha actualizado
                NotifyStateChanged();
            }
        }

        // Flujo Alternativo 3: Eliminar libros que ya no le interesen
        public void RemoveLibroFromSubasta(SubastaItemDTO item)
        {
            // Quita el libro indicado de la lista de ítems de la subasta
            Subasta.SubastaItems.Remove(item);
            // Notifica el cambio para que la interfaz actualice el carrito o la tabla
            NotifyStateChanged();
        }

        // Reinicia completamente el estado de la subasta (se llama tras confirmar y crear la subasta con éxito)
        public void ClearSubasta()
        {
            // Crea una nueva instancia vacía de SubastaForCreateDTO con su lista de ítems inicializada
            Subasta = new SubastaForCreateDTO()
            {
                SubastaItems = new List<SubastaItemDTO>()
            };
            // Notifica a los componentes que el estado se ha limpiado
            NotifyStateChanged();
        }
    }
}