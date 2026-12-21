using Domain.Enums;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients
{
    public class Delete : BaseEndpoint
    {
        public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
            app.MapDelete(Tag.ToLower() + "/{id}", HandleAsync).RequireRoles(UserRole.Admin);

        // Accounts and patients are never hard-deleted. Removing a patient suspends
        // the linked account and keeps the clinical record for history.
        public async Task<Results<Ok, ProblemHttpResult>> HandleAsync(
            [FromRoute] int id,
            IAccountService accountService,
            UserManager<Account> userManager
        )
        {
            var account = await userManager.FindByIdAsync(id.ToString());
            if (account is null)
                return Problems.NotFound();

            await accountService.SetStatusAsync(account, AccountStatus.Suspended);

            return TypedResults.Ok();
        }
    }
}
