using System.Buffers.Text;
using System.Text;
using AppCore.Interfaces;
using Domain.Enums;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace PublicApi.Endpoints.Addons;

public static class InvitationExtensions
{
    private const string Purpose = "Invitation";

    public static async Task<MightFail<string>> GenerateInvitationTokenAsync(
        this UserManager<Account> um,
        Account account
    )
    {
        if (account.Status is not (AccountStatus.Pending or AccountStatus.Invited))
            return new(error: "Only pending or invited accounts can be invited.");

        if (account.Status == AccountStatus.Pending)
        {
            account.Status = AccountStatus.Invited;
            await um.UpdateAsync(account);
            await um.UpdateSecurityStampAsync(account);
        }

        var token = await um.GenerateUserTokenAsync(account, TokenOptions.DefaultProvider, Purpose);
        return new(data: token);
    }

    public static Task<bool> VerifyInvitationTokenAsync(
        this UserManager<Account> um,
        Account account,
        string token
    ) => um.VerifyUserTokenAsync(account, TokenOptions.DefaultProvider, Purpose, token);

    public static void Activate(this Account account)
    {
        account.EmailConfirmed = true;
        account.Status = AccountStatus.Active;
    }

    public static Uri GetAcceptanceLink(string baseUrl, int userId, string token)
    {
        var baseUri = new Uri(baseUrl.TrimEnd('/') + "/");
        var page = new Uri(baseUri, "accept-invite");
        return new Uri($"{page}?userId={userId}&token={token}");
    }

    public static bool TryDecodeToken(string encoded, out string token)
    {
        const int MaxTokenLength = 2048;
        token = "";

        if (string.IsNullOrEmpty(encoded) || encoded.Length > MaxTokenLength)
            return false;

        var buffer = new byte[Base64Url.GetMaxDecodedLength(encoded.Length)];
        if (!Base64Url.TryDecodeFromChars(encoded, buffer, out var written))
            return false;

        token = Encoding.UTF8.GetString(buffer, 0, written);
        return true;
    }
}
