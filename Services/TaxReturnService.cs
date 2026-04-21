using Microsoft.EntityFrameworkCore;
using TaxCRM.Data;
using TaxCRM.Models;

namespace TaxCRM.Services
{
    public class TaxReturnService
    {
        private readonly TaxCRMDbContext _context;

        public TaxReturnService(TaxCRMDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaxReturn>> GetTaxReturnsAsync()
        {
            return await _context.TaxReturns
                .Include(tr => tr.Client)
                .Include(tr => tr.Documents)
                .OrderByDescending(tr => tr.TaxYear)
                .ToListAsync();
        }

        public async Task<List<TaxReturn>> GetTaxReturnsByClientIdAsync(int clientId)
        {
            return await _context.TaxReturns
                .Include(tr => tr.Documents)
                .Where(tr => tr.ClientId == clientId)
                .OrderByDescending(tr => tr.TaxYear)
                .ToListAsync();
        }

        public async Task<TaxReturn?> GetTaxReturnByIdAsync(int id)
        {
            return await _context.TaxReturns
                .Include(tr => tr.Client)
                .Include(tr => tr.Documents)
                .FirstOrDefaultAsync(tr => tr.Id == id);
        }

        public async Task<TaxReturn> CreateTaxReturnAsync(TaxReturn taxReturn)
        {
            taxReturn.CreatedAt = DateTime.UtcNow;
            _context.TaxReturns.Add(taxReturn);
            await _context.SaveChangesAsync();
            return taxReturn;
        }

        public async Task<TaxReturn?> UpdateTaxReturnAsync(TaxReturn taxReturn)
        {
            var existingTaxReturn = await _context.TaxReturns.FindAsync(taxReturn.Id);
            if (existingTaxReturn == null) return null;

            existingTaxReturn.TaxYear = taxReturn.TaxYear;
            existingTaxReturn.ReturnType = taxReturn.ReturnType;
            existingTaxReturn.Status = taxReturn.Status;
            existingTaxReturn.FiledDate = taxReturn.FiledDate;
            existingTaxReturn.ExpectedCompletionDate = taxReturn.ExpectedCompletionDate;
            existingTaxReturn.TotalIncome = taxReturn.TotalIncome;
            existingTaxReturn.TotalTax = taxReturn.TotalTax;
            existingTaxReturn.RefundAmount = taxReturn.RefundAmount;
            existingTaxReturn.AmountOwed = taxReturn.AmountOwed;
            existingTaxReturn.Notes = taxReturn.Notes;
            existingTaxReturn.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingTaxReturn;
        }

        public async Task<bool> DeleteTaxReturn(int id)
        {
            var taxReturn = await _context.TaxReturns.FindAsync(id);
            if (taxReturn == null) return false;

            _context.TaxReturns.Remove(taxReturn);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<TaxReturn>> GetTaxReturnsByStatusAsync(TaxReturnStatus status)
        {
            return await _context.TaxReturns
                .Include(tr => tr.Client)
                .Where(tr => tr.Status == status)
                .OrderBy(tr => tr.ExpectedCompletionDate)
                .ToListAsync();
        }

        public async Task<List<TaxReturn>> GetUpcomingDeadlinesAsync(int daysAhead = 30)
        {
            var cutoffDate = DateTime.Now.AddDays(daysAhead);
            return await _context.TaxReturns
                .Include(tr => tr.Client)
                .Where(tr => tr.Status != TaxReturnStatus.Completed &&
                           tr.Status != TaxReturnStatus.Filed &&
                           tr.ExpectedCompletionDate.HasValue &&
                           tr.ExpectedCompletionDate <= cutoffDate)
                .OrderBy(tr => tr.ExpectedCompletionDate)
                .ToListAsync();
        }
    }
}
