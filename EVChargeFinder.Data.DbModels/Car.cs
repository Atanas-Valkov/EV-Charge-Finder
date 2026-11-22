using EVChargeFinder.GCommon;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EVChargeFinder.Data.DbModels
{
    using Microsoft.AspNetCore.Identity;
    using System.ComponentModel.DataAnnotations;
    using static EntityValidation.Car;

    [PrimaryKey(nameof(Id))]
    public class Car
    {
        [Key]
        public int Id { get; set; }

        public int Year { get; set; }

        [MaxLength(NicknameMaxLength)]
        public string? Nickname { get; set; } 

        public bool IsArchived { get; set; }

        [ForeignKey(nameof(CarSpecification))]
        public int CarSpecificationId { get; set; }

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual CarSpecifications CarSpecification { get; set; } = null!;

        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = null!;

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual IdentityUser User { get; set; } = null!;
    }
}