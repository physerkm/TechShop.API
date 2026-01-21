namespace TechShop.API.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;

        // Şifreyi asla düz metin (plain text) olarak saklamayız!
        // Hashlenmiş halini saklayacağız.
        public string PasswordHash { get; set; } = string.Empty;

        // Kullanıcının rolü (Admin, Customer vb. ) ileride buraya eklenebilir.
        public string Role { get; set; } = "Customer";
    }
}
