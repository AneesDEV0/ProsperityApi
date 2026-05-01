using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace Domain
{
    

    public class TbUser : IdentityUser
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; }

        public ICollection<TbTransaction> Transactions { get; set; }
        public ICollection<TbGoal> Goals { get; set; }
        public ICollection<TbRefreshToken> RefreshTokens { get; set; }
        public TbUserProfile UserProfile { get; set; }
    }
}
