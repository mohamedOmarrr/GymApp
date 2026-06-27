using Gym_DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym_DAL.seed;

public class SeedData
{
     public static void Seed(ModelBuilder modelBuilder)
        {
            // ---- Plans ------------------------------------------------
            modelBuilder.Entity<MembershipPlan>().HasData(
                new MembershipPlan
                {
                    PlanId         = 1,
                    Name           = "Basic Plan",
                    Price          = 300,
                    DurationInDays = 30,
                    IsActive       = true
                },
                new MembershipPlan
                {
                    PlanId         = 2,
                    Name           = "Standard Plan",
                    Price          = 500,
                    DurationInDays = 60,
                    IsActive       = true
                },
                new MembershipPlan
                {
                    PlanId         = 3,
                    Name           = "Premium Plan",
                    Price          = 900,
                    DurationInDays = 90,
                    IsActive       = true
                }
            );
            
            modelBuilder.Entity<PlanFeature>().HasData(
                // Basic Plan
                new PlanFeature { PlanFeatureId = 1, PlanId = 1, Feature = "Access to gym equipment" },
                new PlanFeature { PlanFeatureId = 2, PlanId = 1, Feature = "Locker room access" },
                new PlanFeature { PlanFeatureId = 3, PlanId = 1, Feature = "During staffed hours only" },
                // Standard Plan
                new PlanFeature { PlanFeatureId = 4, PlanId = 2, Feature = "All Basic Plan features" },
                new PlanFeature { PlanFeatureId = 5, PlanId = 2, Feature = "2 group classes per week" },
                new PlanFeature { PlanFeatureId = 6, PlanId = 2, Feature = "Nutrition consultation" },
                // Premium Plan
                new PlanFeature { PlanFeatureId = 7, PlanId = 3, Feature = "Unlimited classes & equipment" },
                new PlanFeature { PlanFeatureId = 8, PlanId = 3, Feature = "Personal trainer sessions" },
                new PlanFeature { PlanFeatureId = 9, PlanId = 3, Feature = "Sauna & spa access" }
            );
 
            // ---- Trainers ---------------------------------------------
            modelBuilder.Entity<Trainer>().HasData(
                new Trainer
                {
                    TrainerId   = 1,
                    Name        = "Maryam Hassan",
                    Email       = "maryam@gmail.com",
                    Phone       = "01012345678",
                    DateOfBirth = new DateTime(1992, 4, 15),
                    Gender      = "Female",
                    Address     = "12 El-Tahrir St, Cairo",
                    Specialty   = "Boxing",
                    HireDate    = new DateTime(2022, 1, 10),
                    PhotoPath = "/images/trainers/maryam.jpg",
                },
                new Trainer
                {
                    TrainerId   = 2,
                    Name        = "Omar Mohamed",
                    Email       = "omar@gmail.com",
                    Phone       = "01112345678",
                    DateOfBirth = new DateTime(1988, 9, 22),
                    Gender      = "Male",
                    Address     = "5 Nasr City, Cairo",
                    Specialty   = "Yoga",
                    HireDate    = new DateTime(2021, 6, 1),
                    PhotoPath = "/images/trainers/maryam.jpg",
                },
                new Trainer
                {
                    TrainerId   = 3,
                    Name        = "Mohamed Ahmed",
                    Email       = "mohamedahmed@gmail.com",
                    Phone       = "01212345678",
                    DateOfBirth = new DateTime(1990, 3, 5),
                    Gender      = "Male",
                    Address     = "88 Maadi, Cairo",
                    Specialty   = "GeneralFitness",
                    HireDate    = new DateTime(2023, 3, 20),
                    PhotoPath = "/images/trainers/maryam.jpg",
                }
            );
 
            // ---- Members ----------------------------------------------
            modelBuilder.Entity<Member>().HasData(
                new Member
                {
                    MemberId       = 1,
                    Name           = "Salma Ramy",
                    Email          = "salma@gmail.com",
                    Phone          = "01012340001",
                    DateOfBirth    = new DateTime(1998, 5, 10),
                    Gender         = "Female",
                    BuildingNumber = "3",
                    Street         = "El Nozha St",
                    City           = "Cairo",
                    PhotoPath      = "/images/members/salma.jpg"
                },
                new Member
                {
                    MemberId       = 2,
                    Name           = "Ahmed Alaa",
                    Email          = "ahmed@gmail.com",
                    Phone          = "01112340002",
                    DateOfBirth    = new DateTime(1995, 8, 20),
                    Gender         = "Male",
                    BuildingNumber = "7",
                    Street         = "Ramsis St",
                    City           = "Cairo",
                    PhotoPath      = "/images/members/ahmed.jpg"
                },
                new Member
                {
                    MemberId       = 3,
                    Name           = "Aliaa Tarek",
                    Email          = "aliaa@gmail.com",
                    Phone          = "01212340003",
                    DateOfBirth    = new DateTime(2000, 1, 14),
                    Gender         = "Female",
                    BuildingNumber = "22",
                    Street         = "Haram St",
                    City           = "Giza",
                    PhotoPath      = "/images/members/aliaa.jpg"
                },
                new Member
                {
                    MemberId       = 4,
                    Name           = "Sama Youssef",
                    Email          = "sama@gmail.com",
                    Phone          = "01512340004",
                    DateOfBirth    = new DateTime(1997, 11, 30),
                    Gender         = "Female",
                    BuildingNumber = "1",
                    Street         = "Port Said St",
                    City           = "Alexandria",
                    PhotoPath      = "/images/members/sama.jpg"
                },
                new Member
                {
                    MemberId       = 5,
                    Name           = "Karim Nabil",
                    Email          = "karim@gmail.com",
                    Phone          = "01012340005",
                    DateOfBirth    = new DateTime(1993, 6, 18),
                    Gender         = "Male",
                    BuildingNumber = "9",
                    Street         = "Abbas El Akkad St",
                    City           = "Cairo",
                    PhotoPath      = "/images/members/karim.jpg"
                }
            );
 
            // ---- Health Records ----------------------------------------
            modelBuilder.Entity<HealthRecord>().HasData(
                new HealthRecord { HealthRecordId = 1, MemberId = 1, Height = 165, Weight = 58,  BloodType = "A+",  Notes = "No known conditions" },
                new HealthRecord { HealthRecordId = 2, MemberId = 2, Height = 178, Weight = 82,  BloodType = "O+",  Notes = "Mild knee issue" },
                new HealthRecord { HealthRecordId = 3, MemberId = 3, Height = 160, Weight = 52,  BloodType = "B+",  Notes = "" },
                new HealthRecord { HealthRecordId = 4, MemberId = 4, Height = 168, Weight = 61,  BloodType = "AB-", Notes = "Asthma — avoid high intensity" },
                new HealthRecord { HealthRecordId = 5, MemberId = 5, Height = 182, Weight = 90,  BloodType = "O-",  Notes = "" }
            );
 
            // ---- Memberships -------------------------------------------
            // Salma + Ahmed  → Basic (30 days)
            // Aliaa + Sama   → Standard (60 days)
            // Karim          → Premium (90 days)
            modelBuilder.Entity<Membership>().HasData(
                new Membership { MembershipId = 1, MemberId = 1, PlanId = 1, StartDate = new DateTime(2025, 1, 1),  EndDate = new DateTime(2025, 1, 31) },
                new Membership { MembershipId = 2, MemberId = 2, PlanId = 1, StartDate = new DateTime(2025, 2, 1),  EndDate = new DateTime(2025, 3, 2)  },
                new Membership { MembershipId = 3, MemberId = 3, PlanId = 2, StartDate = new DateTime(2025, 1, 15), EndDate = new DateTime(2025, 3, 15) },
                new Membership { MembershipId = 4, MemberId = 4, PlanId = 2, StartDate = new DateTime(2025, 3, 1),  EndDate = new DateTime(2025, 4, 30) },
                new Membership { MembershipId = 5, MemberId = 5, PlanId = 3, StartDate = new DateTime(2025, 1, 1),  EndDate = new DateTime(2025, 3, 31) }
            );
        }
    }

