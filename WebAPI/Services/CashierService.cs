using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Cashiers;
using WebAPI.Data;
using WebAPI.Entities;

namespace WebAPI.Services;

public class CashierService
{
    private readonly AppDbContext _context;
    private readonly PasswordHasherService _passwordHasherService;

    public CashierService(AppDbContext context, PasswordHasherService passwordHasherService)
    {
        _context = context;
        _passwordHasherService = passwordHasherService;
    }

    private static CashierDto ToDto(Cashier c, string roleName) => new()
    {
        Id = c.Id,
        Lastname = c.Lastname,
        Firstname = c.Firstname,
        Surname = c.Surname,
        Login = c.Login,
        IdRole = c.IdRole,
        RoleName = roleName
    };

    public async Task<List<CashierDto>> GetAllAsync() =>
        await _context.Cashiers
            .Select(c => new CashierDto
            {
                Id = c.Id,
                Lastname = c.Lastname,
                Firstname = c.Firstname,
                Surname = c.Surname,
                Login = c.Login,
                IdRole = c.IdRole,
                RoleName = c.Role.Name
            })
            .ToListAsync();

    public async Task<CashierDto?> GetByIdAsync(int id) =>
        await _context.Cashiers
            .Where(c => c.Id == id)
            .Select(c => new CashierDto
            {
                Id = c.Id,
                Lastname = c.Lastname,
                Firstname = c.Firstname,
                Surname = c.Surname,
                Login = c.Login,
                IdRole = c.IdRole,
                RoleName = c.Role.Name
            })
            .FirstOrDefaultAsync();

    public async Task<ServiceResult<CashierDto>> CreateAsync(CreateCashierDto dto)
    {
        if (await _context.Cashiers.AnyAsync(c => c.Login == dto.Login))
            return ServiceResult<CashierDto>.Fail(ServiceStatus.Conflict, "Логин уже существует");

        var role = await _context.Roles.FindAsync(dto.IdRole);
        if (role == null)
            return ServiceResult<CashierDto>.Fail(ServiceStatus.Invalid, "Роль не найдена");

        var cashier = new Cashier
        {
            Lastname = dto.Lastname,
            Firstname = dto.Firstname,
            Surname = dto.Surname,
            Login = dto.Login,
            IdRole = dto.IdRole,
            PasswordHash = _passwordHasherService.HashPassword(dto.Password)
        };

        _context.Cashiers.Add(cashier);
        await _context.SaveChangesAsync();

        return ServiceResult<CashierDto>.Ok(ToDto(cashier, role.Name));
    }

    public async Task<ServiceResult<CashierDto>> UpdateAsync(int id, UpdateCashierDto dto)
    {
        var cashier = await _context.Cashiers.FindAsync(id);
        if (cashier == null)
            return ServiceResult<CashierDto>.Fail(ServiceStatus.NotFound, "Кассир не найден");

        if (await _context.Cashiers.AnyAsync(c => c.Login == dto.Login && c.Id != id))
            return ServiceResult<CashierDto>.Fail(ServiceStatus.Conflict, "Логин уже существует");

        var role = await _context.Roles.FindAsync(dto.IdRole);
        if (role == null)
            return ServiceResult<CashierDto>.Fail(ServiceStatus.Invalid, "Роль не найдена");

        cashier.Lastname = dto.Lastname;
        cashier.Firstname = dto.Firstname;
        cashier.Surname = dto.Surname;
        cashier.Login = dto.Login;
        cashier.IdRole = dto.IdRole;

        if (!string.IsNullOrWhiteSpace(dto.Password))
            cashier.PasswordHash = _passwordHasherService.HashPassword(dto.Password);

        await _context.SaveChangesAsync();

        return ServiceResult<CashierDto>.Ok(ToDto(cashier, role.Name));
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var cashier = await _context.Cashiers.FindAsync(id);
        if (cashier == null)
            return ServiceResult.Fail(ServiceStatus.NotFound, "Кассир не найден");

        if (await _context.Orders.AnyAsync(o => o.Id_Cashier == id))
            return ServiceResult.Fail(ServiceStatus.Conflict, "У кассира есть заказы");

        _context.Cashiers.Remove(cashier);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is MySqlConnector.MySqlException { Number: 1451 })
        {
            return ServiceResult.Fail(ServiceStatus.Conflict, "У кассира есть заказы");
        }

        return ServiceResult.Ok();
    }
}