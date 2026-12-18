using gymus_server.Src.Shared.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace gymus_server.Src.Shared.Database.Data;

public partial class GymusDbContext : DbContext
{
    public GymusDbContext()
    {
    }

    public GymusDbContext(DbContextOptions<GymusDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<MemberAttendance> MemberAttendances { get; set; }

    public virtual DbSet<MemberDocument> MemberDocuments { get; set; }

    public virtual DbSet<MembersCard> MembersCards { get; set; }

    public virtual DbSet<Membership> Memberships { get; set; }

    public virtual DbSet<MembershipRenewal> MembershipRenewals { get; set; }

    public virtual DbSet<MembershipType> MembershipTypes { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public virtual DbSet<SessionType> SessionTypes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=gymus_dotnet;Username=postgres;Password=123456"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("members_pkey");

                entity.ToTable("members");

                entity.HasIndex(e => e.Email, "members_email_key").IsUnique();

                entity.HasIndex(e => e.PhoneNumber, "members_phonenumber_key").IsUnique();

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.Address).HasColumnName("address");
                entity.Property(e => e.Birthdate).HasColumnName("birthdate");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .HasColumnName("email");
                entity.Property(e => e.FirstName)
                    .HasMaxLength(100)
                    .HasColumnName("first_name");
                entity.Property(e => e.LastName)
                    .HasMaxLength(100)
                    .HasColumnName("last_name");
                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(25)
                    .HasColumnName("phone_number");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.Members)
                    .HasForeignKey(d => d.CreatedBy)
                    .HasConstraintName("members_created_by_fkey");
            }
        );

        modelBuilder.Entity<MemberAttendance>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("member_attendances_pkey");

                entity.ToTable("member_attendances");

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.CheckedDate)
                    .HasDefaultValueSql("CURRENT_DATE")
                    .HasColumnName("checked_date");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.MemberId).HasColumnName("member_id");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.MemberAttendances)
                    .HasForeignKey(d => d.CreatedBy)
                    .HasConstraintName("member_attendances_created_by_fkey");

                entity.HasOne(d => d.Member)
                    .WithMany(p => p.MemberAttendances)
                    .HasForeignKey(d => d.MemberId)
                    .HasConstraintName("member_attendances_member_id_fkey");
            }
        );

        modelBuilder.Entity<MemberDocument>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("member_documents_pkey");

                entity.ToTable("member_documents");

                entity.HasIndex(e => e.MemberId, "member_documents_member_id_key").IsUnique();

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.AddedBy).HasColumnName("added_by");
                entity.Property(e => e.BirthCertificate).HasColumnName("birth_certificate");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.MedicalCertificate).HasColumnName("medical_certificate");
                entity.Property(e => e.MemberId).HasColumnName("member_id");
                entity.Property(e => e.ParentalAuthorization)
                    .HasColumnName("parental_authorization");
                entity.Property(e => e.PersonalPhoto).HasColumnName("personal_photo");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");

                entity.HasOne(d => d.AddedByNavigation)
                    .WithMany(p => p.MemberDocuments)
                    .HasForeignKey(d => d.AddedBy)
                    .HasConstraintName("member_documents_added_by_fkey");

                entity.HasOne(d => d.Member)
                    .WithOne(p => p.MemberDocument)
                    .HasForeignKey<MemberDocument>(d => d.MemberId)
                    .HasConstraintName("member_documents_member_id_fkey");
            }
        );

        modelBuilder.Entity<MembersCard>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("members_cards_pkey");

                entity.ToTable("members_cards");

                entity.HasIndex(e => e.MemberId, "members_cards_member_id_key").IsUnique();

                entity.HasIndex(e => e.MembershipId, "members_cards_membership_id_key").IsUnique();

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.JoinDate)
                    .HasDefaultValueSql("CURRENT_DATE")
                    .HasColumnName("join_date");
                entity.Property(e => e.MemberId).HasColumnName("member_id");
                entity.Property(e => e.MembershipId).HasColumnName("membership_id");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.MembersCards)
                    .HasForeignKey(d => d.CreatedBy)
                    .HasConstraintName("members_cards_created_by_fkey");

                entity.HasOne(d => d.Member)
                    .WithOne(p => p.MembersCard)
                    .HasForeignKey<MembersCard>(d => d.MemberId)
                    .HasConstraintName("members_cards_member_id_fkey");

                entity.HasOne(d => d.Membership)
                    .WithOne(p => p.MembersCard)
                    .HasForeignKey<MembersCard>(d => d.MembershipId)
                    .HasConstraintName("members_cards_membership_id_fkey");
            }
        );

        modelBuilder.Entity<Membership>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("memberships_pkey");

                entity.ToTable("memberships");

                entity.HasIndex(e => e.MemberId, "memberships_member_id_key").IsUnique();

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.EndDate)
                    .HasDefaultValueSql("(CURRENT_DATE + 30)")
                    .HasColumnName("end_date");
                entity.Property(e => e.MemberId).HasColumnName("member_id");
                entity.Property(e => e.MembershipTypeId).HasColumnName("membership_type_id");
                entity.Property(e => e.StartDate)
                    .HasDefaultValueSql("CURRENT_DATE")
                    .HasColumnName("start_date");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.Memberships)
                    .HasForeignKey(d => d.CreatedBy)
                    .HasConstraintName("memberships_created_by_fkey");

                entity.HasOne(d => d.Member)
                    .WithOne(p => p.Membership)
                    .HasForeignKey<Membership>(d => d.MemberId)
                    .HasConstraintName("memberships_member_id_fkey");

                entity.HasOne(d => d.MembershipType)
                    .WithMany(p => p.Memberships)
                    .HasForeignKey(d => d.MembershipTypeId)
                    .HasConstraintName("memberships_membership_type_id_fkey");
            }
        );

        modelBuilder.Entity<MembershipRenewal>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("membership_renewals_pkey");

                entity.ToTable("membership_renewals");

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.MemberId).HasColumnName("member_id");
                entity.Property(e => e.MembershipId).HasColumnName("membership_id");
                entity.Property(e => e.RenewedDate)
                    .HasDefaultValueSql("CURRENT_DATE")
                    .HasColumnName("renewed_date");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.MembershipRenewals)
                    .HasForeignKey(d => d.CreatedBy)
                    .HasConstraintName("membership_renewals_created_by_fkey");

                entity.HasOne(d => d.Member)
                    .WithMany(p => p.MembershipRenewals)
                    .HasForeignKey(d => d.MemberId)
                    .HasConstraintName("membership_renewals_member_id_fkey");

                entity.HasOne(d => d.Membership)
                    .WithMany(p => p.MembershipRenewals)
                    .HasForeignKey(d => d.MembershipId)
                    .HasConstraintName("membership_renewals_membership_id_fkey");
            }
        );

        modelBuilder.Entity<MembershipType>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("membership_type_pkey");

                entity.ToTable("membership_types");

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .HasColumnName("name");
                entity.Property(e => e.Price).HasColumnName("price");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");
            }
        );

        modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("products_pkey");

                entity.ToTable("products");

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.AddedBy).HasColumnName("added_by");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.Price).HasColumnName("price");
                entity.Property(e => e.ProductDescription).HasColumnName("product_description");
                entity.Property(e => e.ProductImage).HasColumnName("product_image");
                entity.Property(e => e.ProductName)
                    .HasMaxLength(255)
                    .HasColumnName("product_name");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");

                entity.HasOne(d => d.AddedByNavigation)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.AddedBy)
                    .HasConstraintName("products_added_by_fkey");
            }
        );

        modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(e => e.Token).HasName("refresh_tokens_pkey");

                entity.ToTable("refresh_tokens");

                entity.Property(e => e.Token).HasColumnName("token");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.ExpiresAt)
                    .HasDefaultValueSql("(CURRENT_DATE + 7)")
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("expires_at");
                entity.Property(e => e.RevokedAt)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("revoked_at");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("updated_at");
                entity.Property(e => e.UserId).HasColumnName("user_id");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.RefreshTokens)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("refresh_tokens_user_id_fkey");
            }
        );

        modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("sales_pkey");

                entity.ToTable("sales");

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.MadeBy).HasColumnName("made_by");
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.TotalPrice).HasColumnName("total_price");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");

                entity.HasOne(d => d.MadeByNavigation)
                    .WithMany(p => p.Sales)
                    .HasForeignKey(d => d.MadeBy)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("sales_made_by_fkey");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.Sales)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("sales_product_id_fkey");
            }
        );

        modelBuilder.Entity<Session>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("sessions_pkey");

                entity.ToTable("sessions");

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.FullName)
                    .HasMaxLength(255)
                    .HasColumnName("full_name");
                entity.Property(e => e.SessionTypeId).HasColumnName("session_type_id");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.Sessions)
                    .HasForeignKey(d => d.CreatedBy)
                    .HasConstraintName("sessions_created_by_fkey");

                entity.HasOne(d => d.SessionType)
                    .WithMany(p => p.Sessions)
                    .HasForeignKey(d => d.SessionTypeId)
                    .HasConstraintName("sessions_session_type_id_fkey");
            }
        );

        modelBuilder.Entity<SessionType>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("session_types_pkey");

                entity.ToTable("session_types");

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("name");
                entity.Property(e => e.Price).HasColumnName("price");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");
            }
        );

        modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("users_pkey");

                entity.ToTable("users");

                entity.HasIndex(e => e.Username, "users_username_key").IsUnique();

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("created_at");
                entity.Property(e => e.Password)
                    .HasMaxLength(255)
                    .HasColumnName("password");
                entity.Property(e => e.Role)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("'OWNER'::character varying")
                    .HasColumnName("role");
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP(2)")
                    .HasColumnType("timestamp(2) without time zone")
                    .HasColumnName("updated_at");
                entity.Property(e => e.Username)
                    .HasMaxLength(255)
                    .HasColumnName("username");
            }
        );

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}