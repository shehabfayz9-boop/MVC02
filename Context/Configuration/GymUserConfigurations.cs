using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC02.Entities;

namespace MVC02.Context.Configuration
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(x => x.phoneNumber)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.Property(x => x.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.ComplexProperty(x => x.Address);

            builder.HasIndex(x => x.Email)
                .IsUnique();

            builder.HasIndex(x => x.phoneNumber)
                .IsUnique();

            builder.ToTable(T =>
            { T.HasCheckConstraint("GymUser_EmailCheck" , "Email LIKE '%@%.com'");
                T.HasCheckConstraint("GymUser_PhoneNumberCheck", "LEN(phoneNumber) = 11 AND (phoneNumber LIKE '010%' OR phoneNumber LIKE '011%' OR phoneNumber LIKE '012%' OR phoneNumber LIKE '015%')");
            });


        }

       
    
    
    }
}
