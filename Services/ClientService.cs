using Microsoft.EntityFrameworkCore;
using TaxCRM.Data;
using TaxCRM.Models;

namespace TaxCRM.Services
{
    public class ClientService
    {
        private readonly TaxCRMDbContext _context;

        public ClientService(TaxCRMDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetClientsAsync()
        {
            return await _context.Clients
                .Include(c => c.TaxReturns)
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToListAsync();
        }

        public async Task<Client?> GetClientByIdAsync(int id)
        {
            return await _context.Clients
                .Include(c => c.TaxReturns)
                    .ThenInclude(tr => tr.Documents)
                .Include(c => c.Notes)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Client> CreateClientAsync(Client client)
        {
            client.CreatedAt = DateTime.UtcNow;
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return client;
        }

        public async Task<Client?> UpdateClientAsync(Client client)
        {
            var existingClient = await _context.Clients.FindAsync(client.Id);
            if (existingClient == null) return null;

            existingClient.FirstName = client.FirstName;
            existingClient.LastName = client.LastName;
            existingClient.Email = client.Email;
            existingClient.Phone = client.Phone;
            existingClient.Address = client.Address;
            existingClient.City = client.City;
            existingClient.State = client.State;
            existingClient.ZipCode = client.ZipCode;
            existingClient.SSN = client.SSN;
            existingClient.EIN = client.EIN;
            existingClient.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingClient;
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return false;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Client>> SearchClientsAsync(string searchTerm)
        {
            return await _context.Clients
                .Where(c => c.FirstName.Contains(searchTerm) ||
                           c.LastName.Contains(searchTerm) ||
                           c.Email.Contains(searchTerm))
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToListAsync();
        }
    }
}
