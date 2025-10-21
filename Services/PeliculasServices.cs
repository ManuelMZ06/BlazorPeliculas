using PeliculasBlazorApp.Models;

namespace PeliculasBlazorApp.Services
{
    public class PeliculasServices
    {
        private readonly List<Pelicula> _peliculas = new();

        // AGREGAR: Evento para notificar cambios a los componentes
        public event Action? OnCambio;

        public PeliculasServices()
        {
            _peliculas.AddRange(new[]
            {
                new Pelicula { Titulo = "Matrix", Genero = "Ciencia ficción", Anio = 1999, Calificacion = 9.0, EsFavorita = true },
                new Pelicula { Titulo = "Amélie", Genero = "Romance", Anio = 2001, Calificacion = 8.5 },
                new Pelicula { Titulo = "Whiplash", Genero = "Drama", Anio = 2014, Calificacion = 8.7 }
            });
        }

        public IReadOnlyList<Pelicula> ObtenerTodas() => _peliculas.AsReadOnly();

        public void Agregar(Pelicula pelicula)
        {
            if (pelicula is null) return;
            pelicula.Id = Guid.NewGuid();
            _peliculas.Add(pelicula);
            OnCambio?.Invoke(); // Notificar que se agregó una película
        }

        public void AlternarFavorita(Guid id)
        {
            var p = _peliculas.FirstOrDefault(x => x.Id == id);
            if (p != null) 
            {
                p.EsFavorita = !p.EsFavorita;
                OnCambio?.Invoke(); // Notificar que cambió el estado de favorita
            }
        }

        public (int total, int favoritas, double promedio) ObtenerEstadisticas()
        {
            int total = _peliculas.Count;
            int favoritas = _peliculas.Count(p => p.EsFavorita);
            double promedio = total == 0 ? 0 : Math.Round(_peliculas.Average(p => p.Calificacion), 2);
            return (total, favoritas, promedio);
        }

        public IEnumerable<Pelicula> Filtrar(string? genero, double? calificacionMinima, bool soloFavoritas)
        {
            IEnumerable<Pelicula> query = _peliculas;

            if (!string.IsNullOrWhiteSpace(genero))
            {
                var g = genero.Trim().ToLower();
                query = query.Where(p => p.Genero.ToLower().Contains(g));
            }

            if (calificacionMinima.HasValue)
            {
                query = query.Where(p => p.Calificacion >= calificacionMinima.Value);
            }

            if (soloFavoritas)
            {
                query = query.Where(p => p.EsFavorita);
            }

            return query.OrderByDescending(p => p.Calificacion).ThenBy(p => p.Titulo);
        }
    }
}
