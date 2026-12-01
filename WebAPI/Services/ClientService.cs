using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Shared.DTOs;
using Shared.DTOs.Products;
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

        public async Task<List<ClientDto>> GetAllAsync()
        {
            return await _context.Clients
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
        }
        public async Task<ClientDto?> GetByIdAsync(int id)
        {
            return await _context.Clients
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
        }
        public async Task<ClientDto> CreateAsync(CreateClientDto dto)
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

            return new ClientDto
            {
                Id = client.Id,
                Lastname = client.Lastname,
                Firstname = client.Firstname,
                Surname = client.Surname,
                Email = client.Email,
                Phone = client.Phone
            };
        }
        public async Task<ClientDto?> UpdateAsync(int id, UpdateClientDto dto)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
                return null;

            client.Lastname = dto.Lastname;
            client.Firstname = dto.Firstname;
            client.Surname = dto.Surname;
            client.Email = dto.Email;
            client.Phone = dto.Phone;

            await _context.SaveChangesAsync();

            return new ClientDto
            {
                Id = client.Id,
                Lastname = client.Lastname,
                Firstname = client.Firstname,
                Surname = client.Surname,
                Email = client.Email,
                Phone = client.Phone
            };
        }
        public async Task<ClientDeleteResult> DeleteAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
                return ClientDeleteResult.NotFound;

            bool hasOrders = await _context.Orders
                .AnyAsync(o => o.Id_Clients == id);

            if (hasOrders)
                return ClientDeleteResult.HasOrders;

            _context.Clients.Remove(client);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is MySqlException mysqlException &&
                mysqlException.Number == 1451)
            {
                return ClientDeleteResult.HasOrders;
            }

            return ClientDeleteResult.Deleted;
        }
    }
}
