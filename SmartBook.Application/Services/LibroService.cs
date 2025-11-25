using SmartBook.Domain.Dtos.Libros.Request;
using SmartBook.Domain.Dtos.Libros.Responses;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Enums;
using SmartBook.Domain.Interfaces.Libros;
using SmartBook.Application.Extensions;   

namespace SmartBook.Application.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _repo;

        
        public LibroService(ILibroRepository repo)
        {
            _repo = repo;
        }

        public LibroResponse CrearLibro(CrearLibroRequest req)
        {
           
            req.Nombre = req.Nombre?.Sanitize();
            req.Nivel = req.Nivel?.Sanitize();
            req.Tipo = req.Tipo?.Sanitize();
            req.Editorial = req.Editorial?.Sanitize();
            

            if (string.IsNullOrWhiteSpace(req.Nombre) ||
                string.IsNullOrWhiteSpace(req.Nivel) ||
                string.IsNullOrWhiteSpace(req.Tipo) ||
                string.IsNullOrWhiteSpace(req.Editorial))
                throw new BussinesRuleException("Todos los campos del libro son obligatorios.");

            bool existe = _repo.ExisteDuplicado(
                req.Nombre.Trim(),
                req.Nivel.Trim(),
                req.Tipo.Trim(),
                req.Edicion
            );

            if (existe)
                throw new BussinesRuleException("El libro ya existe.");

         
            var entidad = new Libro
            {
                Nombre = req.Nombre.Trim(),
                Nivel = req.Nivel.Trim(),
                Stock = 0,
                Tipo = Enum.Parse<TipoLibro>(req.Tipo),
                Editorial = req.Editorial.Trim(),
                Edicion = req.Edicion
            };

            if (!_repo.Insertar(entidad))
                throw new BussinesRuleException("No se pudo crear el libro.");

            return new LibroResponse(
                entidad.Id,
                entidad.Nombre,
                entidad.Nivel,
                entidad.Stock,
                entidad.Tipo.ToString(),
                entidad.Editorial,
                entidad.Edicion
            );
        }

        
        
        public LibroResponse ConsultarPorId(int id)
        {
            var libro = _repo.ConsultarPorId(id)
                ?? throw new BussinesRuleException("Libro no encontrado.");

            return new LibroResponse(
                libro.Id,
                libro.Nombre,
                libro.Nivel,
                libro.Stock,
                libro.Tipo.ToString(),
                libro.Editorial,
                libro.Edicion
            );
        }

        
        public IEnumerable<LibroResponse> Consultar(LibroFiltroRequest req)
        {
       
            req.Nombre = req.Nombre?.Sanitize();
            req.Nivel = req.Nivel?.Sanitize();
            req.Tipo = req.Tipo?.Sanitize();
            req.Editorial = req.Editorial?.Sanitize();

            var lista = _repo.Consultar(
                req.Nombre,
                req.Nivel,
                req.Tipo,
                req.Editorial,
                req.Edicion
            );

            return lista.Select(l => new LibroResponse(
                l.Id,
                l.Nombre,
                l.Nivel,
                l.Stock,
                l.Tipo.ToString(),
                l.Editorial,
                l.Edicion
            ));
        }

        
        public bool ActualizarLibro(ActualizarLibroRequest req)
        {
            
            req.Nombre = req.Nombre?.Sanitize();
            req.Nivel = req.Nivel?.Sanitize();
            req.Tipo = req.Tipo?.Sanitize();
            req.Editorial = req.Editorial?.Sanitize();

            var libro = _repo.ConsultarPorId(req.Id)
                ?? throw new BussinesRuleException("Libro no existe.");

            
            libro.Nombre = req.Nombre.Trim();
            libro.Nivel = req.Nivel.Trim();
            libro.Tipo = Enum.Parse<TipoLibro>(req.Tipo);
            libro.Editorial = req.Editorial.Trim();
            libro.Edicion = req.Edicion;

            return _repo.Actualizar(libro);
        }
    }
}