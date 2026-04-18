using Domain.Entitie;
using Domain.Interface;
using Domain.ValueObject;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>, IUnitOfWork
{
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<Screening> Screenings { get; set; }
    public DbSet<FestivalParticipation> FestivalParticipations { get; set; }
    
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) 
        : base(options)
    { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Movie>(entity =>
        {
            entity.OwnsOne(m => m.Year, year =>
            {
                year.Property(y => y.Value)
                    .HasColumnName("Year")
                    .IsRequired();
            });

            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(m => m.CreatorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Rating>(entity =>
        {
            entity.OwnsOne(r => r.Score, score =>
            {
                score.Property(s => s.Value)
                    .HasColumnName("Score")
                    .IsRequired();
            });
            
            entity.HasIndex(rating => new { rating.MovieId, rating.UserId})
                .IsUnique();
            
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(rating => rating.Movie)
                .WithMany(m => m.Ratings)
                .HasForeignKey(rating => rating.MovieId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Subscription>(entity =>
        {
            entity.HasIndex(sub => new { sub.MovieId, sub.UserId })
                .IsUnique();
            
            entity.HasOne(sub => sub.Movie)
                .WithMany(m => m.Subscriptions)
                .HasForeignKey(sub => sub.MovieId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<FestivalParticipation>(entity =>
        {
            entity.OwnsOne(m => m.Year, year =>
            {
                year.Property(y => y.Value)
                    .HasColumnName("Year")
                    .IsRequired();
            });
            
            entity.HasOne(festival => festival.Movie)
                .WithMany(m => m.FestivalParticipations)
                .HasForeignKey(festival => festival.MovieId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Screening>(entity =>
        {
            entity.HasOne(screening => screening.Movie)
                .WithMany(m => m.Screenings)
                .HasForeignKey(screening => screening.MovieId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(refreshToken => refreshToken.TokenId).IsUnique();
            entity.HasIndex(refreshToken => new { refreshToken.UserId, refreshToken.RevokedAt })
                .HasDatabaseName("IX_RefreshTokens_RevokedAt");
            
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(refreshToken => refreshToken.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.Property(rt => rt.TokenId).HasMaxLength(128).IsRequired();
            entity.Property(rt => rt.ReplacedByTokenId).HasMaxLength(128).IsRequired(false);;
            entity.Property(rt => rt.ExpiryDate).IsRequired();
            entity.Property(rt => rt.CreatedAt).IsRequired();
            entity.Property(rt => rt.UserId).HasMaxLength(128).IsRequired();
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return base.SaveChangesAsync(cancellationToken);
    }
}