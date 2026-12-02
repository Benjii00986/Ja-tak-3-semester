using JaTak.DataAccess.Models;

namespace JaTak.BusinessLogic.Services.Interfaces
{
    public interface IJaTakUserService
    {
        Task<JaTakUser> GetOrCreateUserAsync(
            string keycloakId,
            string email,
            string? phoneNumber);
    }
}