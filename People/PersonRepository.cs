using Microsoft.EntityFrameworkCore;
using People.Data;
using People.Models;

namespace People;

public class PersonRepository
{
    private readonly PeopleDbContext _context;
    public string StatusMessage { get; set; } = string.Empty;

    public PersonRepository(PeopleDbContext context)
    {
        _context = context;
        // [BD] Comprueba si existe la BD; si no existe, la crea junto con la tabla 'people'
        _context.Database.EnsureCreated();
    }

    public async Task AddNewPersonAsync(
        string name,
        int edad,
        DateOnly nacimiento,
        bool activo,
        bool recibirAvisos,
        string curso,
        double nota)
    {
        int result = 0;
        try
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Debes introducir un nombre válido.");

            string cleanName = name.Trim();

            // [BD] Consulta SELECT EXISTS en 'people' para comprobar si ya hay alguien con ese nombre
            if (await _context.people.AnyAsync(p => p.Name == cleanName))
                throw new Exception($"El nombre '{cleanName}' ya existe.");

            var person = new Person
            {
                Name = cleanName,
                Edad = edad,
                Nacimiento = nacimiento,
                Activo = activo,
                RecibirAvisos = recibirAvisos,
                Curso = curso?.Trim() ?? string.Empty,
                Nota = Math.Round(nota, 1)
            };

            // [BD - Memoria/Tracker] Añade la entidad al contexto en estado Added (aún no ejecuta INSERT)
            await _context.people.AddAsync(person);
            // [BD - Escritura] Ejecuta el INSERT real en SQLite y guarda los cambios
            result = await _context.SaveChangesAsync();
            StatusMessage = $"Se ha añadido {result} registro(s) (Nombre: {cleanName}).";
        }
        catch (Exception ex)
        {
            // [BD - Memoria/Tracker] Limpia entidades rastreadas tras un fallo para no dejar cambios pendientes
            _context.ChangeTracker.Clear();
            StatusMessage = $"Error al añadir '{name}': {ex.Message}";
        }
    }

    public async Task<List<Person>> GetAllPeopleAsync()
    {
        try
        {
            // [BD - Lectura] Ejecuta SELECT * FROM people y devuelve la lista de registros
            return await _context.people.ToListAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al obtener los datos: {ex.Message}";
        }

        return new List<Person>();
    }

    public async Task UpdatePersonAsync(
        int id,
        string newName,
        int edad,
        DateOnly nacimiento,
        bool activo,
        bool recibirAvisos,
        string curso,
        double nota)
    {
        int result = 0;
        try
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new Exception("Debes introducir un nombre válido.");

            string cleanName = newName.Trim();

            // [BD - Lectura] Busca el registro por clave primaria (Id) en la tabla 'people'
            var person = await _context.people.FindAsync(id);
            if (person == null)
                throw new Exception($"No existe ninguna persona con el Id {id}.");

            // [BD - Lectura] Comprueba en la BD si otro registro distinto (Id != id) ya usa ese nombre
            if (await _context.people.AnyAsync(p => p.Name == cleanName && p.Id != id))
                throw new Exception($"El nombre '{cleanName}' ya existe.");

            person.Name = cleanName;
            person.Edad = edad;
            person.Nacimiento = nacimiento;
            person.Activo = activo;
            person.RecibirAvisos = recibirAvisos;
            person.Curso = curso?.Trim() ?? string.Empty;
            person.Nota = Math.Round(nota, 1);

            // [BD - Escritura] Detecta propiedades modificadas y ejecuta el UPDATE en SQLite
            result = await _context.SaveChangesAsync();
            StatusMessage = $"Se ha actualizado {result} registro(s) (Nombre: {cleanName}).";
        }
        catch (Exception ex)
        {
            // [BD - Memoria/Tracker] Descarta cambios no guardados en el contexto si ocurre un error
            _context.ChangeTracker.Clear();
            StatusMessage = $"Error al actualizar el Id {id}: {ex.Message}";
        }
    }

    public async Task DeletePersonAsync(int id)
    {
        int result = 0;
        try
        {
            // [BD - Lectura] Recupera de la BD la persona con ese Id para poder borrarla
            var person = await _context.people.FindAsync(id);
            if (person == null)
                throw new Exception($"No existe ninguna persona con el Id {id}.");

            // [BD - Memoria/Tracker] Marca la entidad en estado Deleted (aún no ejecuta DELETE)
            _context.people.Remove(person);
            // [BD - Escritura] Ejecuta el DELETE en SQLite y confirma el borrado
            result = await _context.SaveChangesAsync();
            StatusMessage = $"Se ha eliminado {result} registro(s) (Nombre: {person.Name}).";
        }
        catch (Exception ex)
        {
            // [BD - Memoria/Tracker] Limpia el estado del ChangeTracker si falla el borrado
            _context.ChangeTracker.Clear();
            StatusMessage = $"Error al eliminar el Id {id}: {ex.Message}";
        }
    }

    public async Task ClearPeopleAsync()
    {
        int result = 0;
        try
        {
            // [BD - Lectura] Carga todos los registros actuales de 'people'
            var allPeople = await _context.people.ToListAsync();
            if (allPeople.Count == 0)
            {
                StatusMessage = "La base de datos ya está vacía.";
                return;
            }

            // [BD - Memoria/Tracker] Marca todas las entidades recuperadas para eliminación
            _context.people.RemoveRange(allPeople);
            // [BD - Escritura] Ejecuta los DELETE en SQLite y devuelve el total de filas borradas
            result = await _context.SaveChangesAsync();
            StatusMessage = $"Se han eliminado {result} registro(s). Base de datos limpiada.";
        }
        catch (Exception ex)
        {
            // [BD - Memoria/Tracker] Limpia el ChangeTracker ante cualquier excepción
            _context.ChangeTracker.Clear();
            StatusMessage = $"Error al limpiar la base de datos: {ex.Message}";
        }
    }
}

/*
 * EXPLICACIÓN DE CÓMO INTERACTÚA EL REPOSITORIO CON LA BASE DE DATOS (EF CORE + SQLITE):
 *
 * 1. _context.Database.EnsureCreated():
 *    Crea el archivo/esquema de la base de datos y las tablas si aún no existen. No altera
 *    tablas ya creadas si cambias propiedades del modelo Person.
 *
 * 2. Consultas de lectura / comprobación (ToListAsync, FindAsync, AnyAsync):
 *    Van directamente contra la base de datos SQLite. FindAsync busca por clave primaria (Id),
 *    ToListAsync trae todas las filas y AnyAsync comprueba si cumple una condición.
 *
 * 3. ChangeTracker (AddAsync, modificar propiedades, Remove, RemoveRange):
 *    Trabajan sobre el contexto en memoria: registran qué entidades son nuevas (Added),
 *    modificadas (Modified) o borradas (Deleted), pero NO escriben en el archivo .db3 todavía.
 *
 * 4. SaveChangesAsync():
 *    Es el punto donde EF Core traduce los cambios acumulados a sentencias SQL (INSERT, UPDATE,
 *    DELETE) y las envía a SQLite. Devuelve el número de filas afectadas en la base de datos.
 *
 * 5. _context.ChangeTracker.Clear():
 *    Si salta una excepción, limpia el seguimiento de cambios del contexto para evitar que
 *    objetos inválidos o a medias queden pendientes en la siguiente operación.
 */