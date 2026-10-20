using Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data.Configurations
{
    public static class ConfigureBaseUserExtensions
    {
        // recap: we use static to call a method without object instantion. We need this to use it as extension method.
        public static void ConfigureBaseUser<T> (this EntityTypeBuilder<T> builder) where T: BaseUserEntity
        {
            // Note: You see the above Where T? It means that this extension method can only be used for classes
            // that inherit from BaseUserEntity. So only employee, Student or guardian can use this extension method. 
            // For example our Section Entity cannot use this extension method because it does not inherit from BaseUserEntity.

            builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.CurrentAddress).HasMaxLength(600).IsRequired();
            builder.Property(x => x.PermanentAddress).HasMaxLength(600).
                HasDefaultValue(builder.Property(x => x.CurrentAddress)); // if our user does not provide permanent address, then it will be set to current address by default.
            builder.Property(x => x.Nationality).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Gender).IsRequired();
            builder.Property(x => x.DateOfBirth).IsRequired(false);
            builder.Property(x => x.BloodGroup).IsRequired(false);
            builder.Property(x => x.Religion).HasMaxLength(100).IsRequired(false);
            builder.Property(x => x.MaritalStatus).IsRequired(false);
            builder.Property(x => x.FatherName).HasMaxLength(200).IsRequired(false);
            builder.Property(x => x.MotherName).HasMaxLength(200).IsRequired(false);
            builder.Property(x => x.Email).HasMaxLength(200).IsRequired(false);
            builder.Property(x => x.PhoneNumber).HasMaxLength(30).IsRequired();
            builder.Property(x => x.EmergencyContactName).HasMaxLength(200).IsRequired(false);
            builder.Property(x => x.EmergencyContactPhoneNumber).HasMaxLength(30).IsRequired(false);
            builder.Property(x => x.CardId).HasMaxLength(100).IsRequired(false);
            builder.Property(x => x.BiometricId).HasMaxLength(100).IsRequired(false);
            builder.Property(x => x.ProfilePictureUrl).HasMaxLength(500).IsRequired(false);
            builder.Property(x => x.NID).HasMaxLength(100).IsRequired(false);
            builder.Property(x => x.PassportNumber).HasMaxLength(100).IsRequired(false);

            // Here we are converting enum values from int to string in the database. This is useful for readability.
            builder.Property(x => x.Gender).HasConversion<string>().HasMaxLength(20);
            builder.Property(x => x.BloodGroup).HasConversion<string>().HasMaxLength(20);
            builder.Property(x => x.MaritalStatus).HasConversion<string>().HasMaxLength(20);

            // these indexes are made unique because we don't want to have duplicate users in the same institute.
            // For example, we don't want to have two users with the same NID in the same institute.
            // But we can have two users with the same NID in different institutes. So we are making the combination of InstituteId and NID unique.
            // This is also true for UserId, CardId and BiometricId. We don't want to have two users with the same UserId, CardId or BiometricId in the same institute.
            // this is called a composite unique index. It is a combination of two or more columns that must be unique together.
            
            builder.HasIndex(x => new { x.InstituteId, x.UserId }).IsUnique();
            builder.HasIndex(x => new { x.InstituteId, x.NID }).IsUnique();
            builder.HasIndex(x => new { x.InstituteId, x.CardId }).IsUnique();
            builder.HasIndex(x => new { x.InstituteId, x.BiometricId }).IsUnique();

        }
    }
}
