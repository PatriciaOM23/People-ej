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

            await _context.people.AddAsync(person);
            result = await _context.SaveChangesAsync();
            StatusMessage = $"Se ha añadido {result} registro(s) (Nombre: {cleanName}).";
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            StatusMessage = $"Error al añadir '{name}': {ex.Message}";
        }
    }

    public async Task<List<Person>> GetAllPeopleAsync()
    {
        try
        {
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

            var person = await _context.people.FindAsync(id);
            if (person == null)
                throw new Exception($"No existe ninguna persona con el Id {id}.");

            if (await _context.people.AnyAsync(p => p.Name == cleanName && p.Id != id))
                throw new Exception($"El nombre '{cleanName}' ya existe.");

            person.Name = cleanName;
            person.Edad = edad;
            person.Nacimiento = nacimiento;
            person.Activo = activo;
            person.RecibirAvisos = recibirAvisos;
            person.Curso = curso?.Trim() ?? string.Empty;
            person.Nota = Math.Round(nota, 1);

            result = await _context.SaveChangesAsync();
            StatusMessage = $"Se ha actualizado {result} registro(s) (Nombre: {cleanName}).";
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            StatusMessage = $"Error al actualizar el Id {id}: {ex.Message}";
        }
    }

    public async Task DeletePersonAsync(int id)
    {
        int result = 0;
        try
        {
            var person = await _context.people.FindAsync(id);
            if (person == null)
                throw new Exception($"No existe ninguna persona con el Id {id}.");

            _context.people.Remove(person);
            result = await _context.SaveChangesAsync();
            StatusMessage = $"Se ha eliminado {result} registro(s) (Nombre: {person.Name}).";
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            StatusMessage = $"Error al eliminar el Id {id}: {ex.Message}";
        }
    }

    public async Task ClearPeopleAsync()
    {
        int result = 0;
        try
        {
            var allPeople = await _context.people.ToListAsync();
            if (allPeople.Count == 0)
            {
                StatusMessage = "La base de datos ya está vacía.";
                return;
            }

            _context.people.RemoveRange(allPeople);
            result = await _context.SaveChangesAsync();
            StatusMessage = $"Se han eliminado {result} registro(s). Base de datos limpiada.";
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            StatusMessage = $"Error al limpiar la base de datos: {ex.Message}";
        }
    }
}