using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Shared.DTOs.Clients;
using WebAPI.Data;
using WebAPI.Entities;

namespace WebAPI.Services
{
    public class ClientService
    {
        private readonly AppDbContext _context;

        public ClientService(AppDbContext context)
        {
            _context = context;
        }

        private static ClientDto ToDto(Client c) => new()
        {
            Id = c.Id,
            Lastname = c.Lastname,
            Firstname = c.Firstname,
            Surname = c.Surname,
            Email = c.Email,
            Phone = c.Phone
        };

        public async Task<List<ClientDto>> GetAllAsync() =>
            await _context.Clients
                .Select(c => new ClientDto
                {
                    Id = c.Id,
                    Lastname = c.Lastname,
                    Firstname = c.Firstname,
                    Surname = c.Surname,
                    Email = c.Email,
                    Phone = c.Phone
                })
                .ToListAsync();

        public async Task<ClientDto?> GetByIdAsync(int id) =>
            await _context.Clients
                .Where(c => c.Id == id)
                .Select(c => new ClientDto
                {
                    Id = c.Id,
                    Lastname = c.Lastname,
                    Firstname = c.Firstname,
                    Surname = c.Surname,
                    Email = c.Email,
                    Phone = c.Phone
                })
                .FirstOrDefaultAsync();

        public async Task<ServiceResult<ClientDto>> CreateAsync(CreateClientDto dto)
        {
            var client = new Client
            {
                Lastname = dto.Lastname,
                Firstname = dto.Firstname,
                Surname = dto.Surname,
                Email = dto.Email,
                Phone = dto.Phone
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return ServiceResult<ClientDto>.Ok(ToDto(client));
        }

        public async Task<ServiceResult<ClientDto>> UpdateAsync(int id, UpdateClientDto dto)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return ServiceResult<ClientDto>.Fail(ServiceStatus.NotFound, "Клиент не найден");

            client.Lastname = dto.Lastname;
            client.Firstname = dto.Firstname;
            client.Surname = dto.Surname;
            client.Email = dto.Email;
            client.Phone = dto.Phone;

            await _context.SaveChangesAsync();

            return ServiceResult<ClientDto>.Ok(ToDto(client));
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return ServiceResult.Fail(ServiceStatus.NotFound, "Клиент не найден");

            if (await _context.Orders.AnyAsync(o => o.Id_Clients == id))
                return ServiceResult.Fail(ServiceStatus.Conflict, "У клиента есть заказы");

            _context.Clients.Remove(client);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is MySqlException { Number: 1451 })
            {
                return ServiceResult.Fail(ServiceStatus.Conflict, "У клиента есть заказы");
            }

            return ServiceResult.Ok();
        }
    }
}