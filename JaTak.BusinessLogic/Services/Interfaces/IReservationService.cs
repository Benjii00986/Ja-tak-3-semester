using JaTak.DataAccess.Models;

namespace JaTak.BusinessLogic.Services.Interfaces
{
    public interface IReservationService
    {
        Task<Reservation> CreateReservationAsync(
            string keycloakId,
            int offerId,
            int quantity);

        Task<List<ReservationOverview>> GetReservationsByUserAsync(
            string keycloakId);

        Task<ReservationDetails> GetReservationDetailsAsync(
            string keycloakId,
            int reservationId);
    }
}