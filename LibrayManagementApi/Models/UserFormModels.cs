using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using System.ComponentModel.DataAnnotations;

namespace LibrayManagementApi.Models
{
    public class CreateUserViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı gerekli.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3–50 karakter olmalı.")]
        [Display(Name = "Kullanıcı adı")]
        public string Username { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        [Display(Name = "E-posta")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Şifre gerekli.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Rol")]
        public UserRole Role { get; set; } = UserRole.Librarian;
    }

    public class UsersPageViewModel
    {
        public List<USERS> Users { get; set; } = new();
        public int CurrentUserId { get; set; }
        public CreateUserViewModel NewUser { get; set; } = new();
    }

    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Mevcut şifre gerekli.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mevcut şifre")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifre gerekli.")]
        [DataType(DataType.Password)]
        [Display(Name = "Yeni şifre")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifreyi tekrar girin.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Şifreler aynı değil.")]
        [Display(Name = "Yeni şifre (tekrar)")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
