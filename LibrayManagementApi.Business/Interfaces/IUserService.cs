using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Business.Interfaces
{
    /// <summary>
    /// Panel kullanıcılarının (Yönetici ve Kütüphaneci) yönetimi.
    /// Kütüphane üyeleri (Member) hocanın UserController API'si üzerinden yönetilir.
    /// </summary>
    public interface IUserService
    {
        /// <summary>Yönetici ve kütüphaneci hesapları, kullanıcı adına göre sıralı.</summary>
        Task<List<USERS>> GetPanelUsersAsync();

        Task<OperationResult> CreateAsync(string username, string email, string password, UserRole role, string actor);

        Task<OperationResult> ChangeRoleAsync(int userId, UserRole role, int actorId, string actor);

        Task<OperationResult> SetDisabledAsync(int userId, bool disabled, int actorId, string actor);

        Task<OperationResult> ResetPasswordAsync(int userId, string newPassword, string actor);

        Task<OperationResult> DeleteAsync(int userId, int actorId, string actor);

        /// <summary>Kullanıcının kendi şifresini değiştirmesi; mevcut şifre doğru olmalı.</summary>
        Task<OperationResult> ChangeOwnPasswordAsync(int userId, string currentPassword, string newPassword);
    }
}
