using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SZOFT_ZH.Models;

public partial class ProszcorvContext : DbContext
{
    public ProszcorvContext()
    {
    }

    public ProszcorvContext(DbContextOptions<ProszcorvContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Match> Matches { get; set; }

    public virtual DbSet<Player> Players { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:proszenyaksql.database.windows.net,1433;Initial Catalog=proszcorv;Persist Security Info=False;User ID=proszenyak;Password=Matemajom7510818;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Match>(entity =>
        {
            entity.HasKey(e => e.MatchSk).HasName("PK__Matches__4218F8F198CBC77C");

            entity.Property(e => e.MatchSk).HasColumnName("MatchSK");
            entity.Property(e => e.Score).HasMaxLength(10);
            entity.Property(e => e.Stage).HasMaxLength(50);
            entity.Property(e => e.Team1Fk).HasColumnName("Team1FK");
            entity.Property(e => e.Team2Fk).HasColumnName("Team2FK");

            entity.HasOne(d => d.Team1FkNavigation).WithMany(p => p.MatchTeam1FkNavigations)
                .HasForeignKey(d => d.Team1Fk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Matches_Team1");

            entity.HasOne(d => d.Team2FkNavigation).WithMany(p => p.MatchTeam2FkNavigations)
                .HasForeignKey(d => d.Team2Fk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Matches_Team2");
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(e => e.PlayerSk).HasName("PK__Players__4A49A26924C1FE26");

            entity.Property(e => e.PlayerSk).HasColumnName("PlayerSK");
            entity.Property(e => e.Ign)
                .HasMaxLength(50)
                .HasColumnName("IGN");
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.TeamFk).HasColumnName("TeamFK");

            entity.HasOne(d => d.TeamFkNavigation).WithMany(p => p.Players)
                .HasForeignKey(d => d.TeamFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Players_Teams");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.TeamSk).HasName("PK__Teams__123B367DF3399DE9");

            entity.HasIndex(e => e.TeamCode, "UQ__Teams__550135081081B452").IsUnique();

            entity.Property(e => e.TeamSk).HasColumnName("TeamSK");
            entity.Property(e => e.Region).HasMaxLength(10);
            entity.Property(e => e.TeamCode).HasMaxLength(10);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
