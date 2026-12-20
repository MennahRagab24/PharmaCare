using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using PharmaCare.Data;

namespace PharmaCare.Services;

public class AccessChecker
{
    private readonly AppDbContext _context;

    public AccessChecker(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Guid>> GetPharmacyIdsAsync(Guid ownerUserId)
    {
        return _context.Pharmacies
            .AsNoTracking()
            .Where(p => p.OwnerUserId == ownerUserId)
            .Select(p => p.Id)
            .ToListAsync();
    }

    public Task<bool> OwnsPharmacyAsync(Guid ownerUserId, Guid pharmacyId)
    {
        return _context.Pharmacies
            .AsNoTracking()
            .AnyAsync(p => p.Id == pharmacyId && p.OwnerUserId == ownerUserId);
    }

    public Task<bool> IsActiveCaregiverAsync(Guid caregiverUserId, Guid patientId)
    {
        return _context.CaregiverLinks
            .AsNoTracking()
            .AnyAsync(l => l.PatientId == patientId
                           && l.CaregiverUserId == caregiverUserId
                           && l.Status == "active");
    }

    public async Task<bool> CanViewRequestAsync(ClaimsPrincipal user, Guid requestId)
    {
        if (user.IsInRole("admin"))
            return true;

        var userId = user.GetUserId();

        if (user.IsInRole("patient"))
            return await _context.MedicineRequests
                .AsNoTracking()
                .AnyAsync(r => r.Id == requestId && r.PatientId == userId);

        if (user.IsInRole("pharmacist"))
            return await _context.RequestBroadcasts
                .AsNoTracking()
                .AnyAsync(b => b.RequestId == requestId && b.Pharmacy.OwnerUserId == userId);

        return false;
    }
}
