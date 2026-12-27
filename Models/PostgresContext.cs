using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FactoryAPI;

public partial class PostgresContext : DbContext
{
    public PostgresContext()
    {
    }

    public PostgresContext(DbContextOptions<PostgresContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Brigade> Brigades { get; set; }

    public virtual DbSet<BrigadesXWorkshop> BrigadesXWorkshops { get; set; }

    public virtual DbSet<Equipment> Equipments { get; set; }

    public virtual DbSet<Journal> Journals { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<MaterialsXRequest> MaterialsXRequests { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<TypesTo> TypesTos { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WorkOrder> WorkOrders { get; set; }

    public virtual DbSet<Workshop> Workshops { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=1234");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("dev_team", "project_status", new[] { "draft", "in_progress", "pending_approval", "completed", "closed", "frozen" })
            .HasPostgresEnum("dev_team", "task_status", new[] { "new", "in_progress", "on_review", "done", "cancelled" })
            .HasPostgresExtension("finpay", "pgcrypto")
            .HasPostgresExtension("pgagent", "pgagent");

        modelBuilder.Entity<Brigade>(entity =>
        {
            entity.HasKey(e => e.CodeBrigade).HasName("brigades_pkey");

            entity.ToTable("brigades", "factory");

            entity.Property(e => e.CodeBrigade).HasColumnName("code_brigade");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
            entity.Property(e => e.Specialization)
                .HasMaxLength(40)
                .HasColumnName("specialization");
        });

        modelBuilder.Entity<BrigadesXWorkshop>(entity =>
        {
            entity.HasKey(e => e.IdBrigadesXWorkshop).HasName("brigades_x_workshop_pkey");

            entity.ToTable("brigades_x_workshop", "factory");

            entity.Property(e => e.IdBrigadesXWorkshop).HasColumnName("id_brigades_x_workshop");
            entity.Property(e => e.IdBrigades).HasColumnName("id_brigades");
            entity.Property(e => e.IdWorkshop).HasColumnName("id_workshop");

            entity.HasOne(d => d.IdBrigadesNavigation).WithMany(p => p.BrigadesXWorkshops)
                .HasForeignKey(d => d.IdBrigades)
                .HasConstraintName("brigades_x_workshop_id_brigades_fkey");

            entity.HasOne(d => d.IdWorkshopNavigation).WithMany(p => p.BrigadesXWorkshops)
                .HasForeignKey(d => d.IdWorkshop)
                .HasConstraintName("brigades_x_workshop_id_workshop_fkey");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.EquipmentNumber).HasName("equipments_pkey");

            entity.ToTable("equipments", "factory");

            entity.Property(e => e.EquipmentNumber)
                .HasMaxLength(35)
                .HasColumnName("equipment_number");
            entity.Property(e => e.CommissionDate).HasColumnName("commission_date");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.GarantiaDate).HasColumnName("garantia_date");
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(100)
                .HasColumnName("manufacturer");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .HasColumnName("model");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
            entity.Property(e => e.PassportLink)
                .HasMaxLength(200)
                .HasColumnName("passport_link");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("status");
            entity.Property(e => e.WorkDate).HasColumnName("work_date");
            entity.Property(e => e.WorkshopId).HasColumnName("workshop_id");
            entity.Property(e => e.ZavodNumber)
                .HasMaxLength(30)
                .HasColumnName("zavod_number");

            entity.HasOne(d => d.Workshop).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("equipments_workshop_id_fkey");
        });

        modelBuilder.Entity<Journal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("journal_pkey");

            entity.ToTable("journal", "factory");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateAndTimeOperation)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("date_and_time_operation");
            entity.Property(e => e.EntityId)
                .HasMaxLength(50)
                .HasColumnName("entity_id");
            entity.Property(e => e.IdUsers).HasColumnName("id_users");
            entity.Property(e => e.NewZnachenie).HasColumnName("new_znachenie");
            entity.Property(e => e.PreviousZnachenie).HasColumnName("previous_znachenie");
            entity.Property(e => e.TypeOfAction)
                .HasMaxLength(30)
                .HasColumnName("type_of_action");
            entity.Property(e => e.TypeOfEntity)
                .HasMaxLength(40)
                .HasColumnName("type_of_entity");

            entity.HasOne(d => d.IdUsersNavigation).WithMany(p => p.Journals)
                .HasForeignKey(d => d.IdUsers)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("journal_id_users_fkey");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.IdMaterials).HasName("materials_pkey");

            entity.ToTable("materials", "factory");

            entity.Property(e => e.IdMaterials).HasColumnName("id_materials");
            entity.Property(e => e.BalanceOnStore)
                .HasPrecision(12, 3)
                .HasColumnName("balance_on_store");
            entity.Property(e => e.CostPerOne)
                .HasPrecision(12, 3)
                .HasColumnName("cost_per_one");
            entity.Property(e => e.MinBalanceOnStore).HasColumnName("min_balance_on_store");
            entity.Property(e => e.Name)
                .HasMaxLength(25)
                .HasColumnName("name");
            entity.Property(e => e.Point)
                .HasMaxLength(30)
                .HasColumnName("point");
            entity.Property(e => e.Postavshik)
                .HasMaxLength(50)
                .HasColumnName("postavshik");
            entity.Property(e => e.Units)
                .HasMaxLength(20)
                .HasColumnName("units");
        });

        modelBuilder.Entity<MaterialsXRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("materials_x_request_pkey");

            entity.ToTable("materials_x_request", "factory");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdMaterisals).HasColumnName("id_materisals");
            entity.Property(e => e.IdRequest).HasColumnName("id_request");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.IdMaterisalsNavigation).WithMany(p => p.MaterialsXRequests)
                .HasForeignKey(d => d.IdMaterisals)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("materials_x_request_id_materisals_fkey");

            entity.HasOne(d => d.IdRequestNavigation).WithMany(p => p.MaterialsXRequests)
                .HasForeignKey(d => d.IdRequest)
                .HasConstraintName("materials_x_request_id_request_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole).HasName("roles_pkey");

            entity.ToTable("roles", "factory");

            entity.HasIndex(e => e.Name, "roles_name_key").IsUnique();

            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("schedule_pkey");

            entity.ToTable("schedule", "factory");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BrigadeId).HasColumnName("brigade_id");
            entity.Property(e => e.CodeTypesTo)
                .HasMaxLength(40)
                .HasColumnName("code_types_to");
            entity.Property(e => e.EquipmentNumber)
                .HasMaxLength(35)
                .HasColumnName("equipment_number");
            entity.Property(e => e.PlannedDate).HasColumnName("planned_date");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'запланировано'::character varying")
                .HasColumnName("status");

            entity.HasOne(d => d.Brigade).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.BrigadeId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("schedule_brigade_id_fkey");

            entity.HasOne(d => d.CodeTypesToNavigation).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.CodeTypesTo)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("schedule_code_types_to_fkey");

            entity.HasOne(d => d.EquipmentNumberNavigation).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.EquipmentNumber)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("schedule_equipment_number_fkey");
        });

        modelBuilder.Entity<TypesTo>(entity =>
        {
            entity.HasKey(e => e.CodeTypesTo).HasName("types_to_pkey");

            entity.ToTable("types_to", "factory");

            entity.Property(e => e.CodeTypesTo)
                .HasMaxLength(40)
                .HasColumnName("code_types_to");
            entity.Property(e => e.Description)
                .HasMaxLength(100)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
            entity.Property(e => e.NeedToStop).HasColumnName("need_to_stop");
            entity.Property(e => e.Periods).HasColumnName("periods");
            entity.Property(e => e.TimeOfWork).HasColumnName("time_of_work");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("users_pkey");

            entity.ToTable("users", "factory");

            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.DateOfRegister)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("date_of_register");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.HashPassword)
                .HasMaxLength(255)
                .HasColumnName("hash_password");
            entity.Property(e => e.IdBrigades).HasColumnName("id_brigades");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.IdWorkshop).HasColumnName("id_workshop");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(20)
                .HasColumnName("middle_name");
            entity.Property(e => e.Name)
                .HasMaxLength(15)
                .HasColumnName("name");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.Status)
                .HasDefaultValue(true)
                .HasColumnName("status");
            entity.Property(e => e.Surname)
                .HasMaxLength(20)
                .HasColumnName("surname");

            entity.HasOne(d => d.IdBrigadesNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdBrigades)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("users_id_brigades_fkey");

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("users_id_role_fkey");

            entity.HasOne(d => d.IdWorkshopNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdWorkshop)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("users_id_workshop_fkey");
        });

        modelBuilder.Entity<WorkOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("work_orders_pkey");

            entity.ToTable("work_orders", "factory");

            entity.HasIndex(e => e.Number, "work_orders_number_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BrigadesId).HasColumnName("brigades_id");
            entity.Property(e => e.DateOfEnd).HasColumnName("date_of_end");
            entity.Property(e => e.DateOfStart).HasColumnName("date_of_start");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DowntimeHours).HasColumnName("downtime_hours");
            entity.Property(e => e.EquipmentNumber)
                .HasMaxLength(35)
                .HasColumnName("equipment_number");
            entity.Property(e => e.Number)
                .HasMaxLength(30)
                .HasColumnName("number");
            entity.Property(e => e.Prioritet)
                .HasMaxLength(20)
                .HasColumnName("prioritet");
            entity.Property(e => e.RealDateOfEnd).HasColumnName("real_date_of_end");
            entity.Property(e => e.RealDateOfStart).HasColumnName("real_date_of_start");
            entity.Property(e => e.Reason)
                .HasMaxLength(30)
                .HasColumnName("reason");
            entity.Property(e => e.Report).HasColumnName("report");
            entity.Property(e => e.Types)
                .HasMaxLength(20)
                .HasColumnName("types");
            entity.Property(e => e.UsersId).HasColumnName("users_id");

            entity.HasOne(d => d.Brigades).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.BrigadesId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_brigades_id_fkey");

            entity.HasOne(d => d.EquipmentNumberNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.EquipmentNumber)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_equipment_number_fkey");

            entity.HasOne(d => d.Users).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.UsersId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_users_id_fkey");
        });

        modelBuilder.Entity<Workshop>(entity =>
        {
            entity.HasKey(e => e.IdWorkshop).HasName("workshops_pkey");

            entity.ToTable("workshops", "factory");

            entity.Property(e => e.IdWorkshop).HasColumnName("id_workshop");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
