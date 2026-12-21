using AppCore.Interfaces;
using AppCore.Interfaces.Repository;
using AppCore.Interfaces.Services;
using Domain.Entities.Users;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories.Users
{
    public class PatientRepository(PostgresDbContext context, IInsuranceProvider provider)
        : BaseRepository<Patient>(context),
            IPatientRepository
    {
        public new async Task<MightFail<bool>> AddAsync(Patient entity)
        {
            var exists = _context.Patients.Any(e => e.Idnp == entity.Idnp);
            if (exists)
                return new(error: "Patient with this IDNP already exists");

            // var isInsured = await provider.GetInsuranceStatusAsync(entity.InsurancePolicy);
            // entity.IsInsured = isInsured;

            await base.AddAsync(entity);
            return new(data: true);
        }

        public new async Task<MightFail<bool>> UpdateAsync(Patient entity)
        {
            var exists = _context.Patients.Any(e => e.Idnp == entity.Idnp && e.AccountId != entity.AccountId);
            if (exists)
                return new(error: "Patient with this IDNP already exists");

            // TODO: short-circuit this maybe
            var isInsured = await provider.GetInsuranceStatusAsync(entity.InsurancePolicy);
            entity.IsInsured = isInsured;

            await base.UpdateAsync(entity);
            return new(data: true);
        }
    }
}
