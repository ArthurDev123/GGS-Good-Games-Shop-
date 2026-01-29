using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Repositories;
using NHibernate;
using System.Linq.Expressions;

namespace Infrastructure.Repositories;

public class VideojuegoRepository : IVideojuegoRepository
{
    private readonly ISession _session;

    public VideojuegoRepository(ISession session)
    {
     _session = session;
    }

    public Videojuego? GetById(long id)
    {
        try
        {
            var query = _session.CreateQuery("FROM Videojuego v LEFT JOIN FETCH v.Categoria WHERE v.Id = :id");
            query.SetParameter("id", id);
            return query.UniqueResult<Videojuego>();
        }
        catch (Exception)
        {
            // Fallback to simple Get if query fails
            return _session.Get<Videojuego>(id);
        }
    }

    public IEnumerable<Videojuego> GetAll()
    {
        try
        {
            var query = _session.CreateQuery("FROM Videojuego v LEFT JOIN FETCH v.Categoria");
            return query.List<Videojuego>();
        }
        catch (Exception ex)
        {
            // Log the exception if needed
            throw new Exception($"Error al obtener todos los videojuegos: {ex.Message}", ex);
        }
    }

    public void Add(Videojuego entity)
    {
        _session.Save(entity);
    }

    public void Update(Videojuego entity)
    {
        _session.Update(entity);
    }

public void Delete(Videojuego entity)
    {
        _session.Delete(entity);
 }
    
    public IEnumerable<Videojuego> ReadFilterByCategoria(string categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria))
            return Enumerable.Empty<Videojuego>();

        var query = _session.CreateQuery("FROM Videojuego v WHERE v.Categoria.Nombre = :categoriaNombre");
        query.SetParameter("categoriaNombre", categoria);
        return query.List<Videojuego>();
    }
}
