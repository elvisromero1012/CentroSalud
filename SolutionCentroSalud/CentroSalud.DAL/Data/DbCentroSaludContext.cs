using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.DAL.Data;

public class DbCentroSaludContext : DbContext
{
    public DbCentroSaludContext(DbContextOptions<DbCentroSaludContext> options)
        : base(options)
    {
    }

    // Cada DbSet será una tabla en la base de datos
    public DbSet<Especialidad> Especialidades { get; set; }
    public DbSet<Medico> Medicos { get; set; }
    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<Departamento> Departamentos { get; set; }
    public DbSet<Empleado> Empleados { get; set; }
    public DbSet<Rol> Roles { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Menu> Menus { get; set; }
    public DbSet<RolMenu> RolMenus { get; set; }
    public DbSet<Cita> Citas { get; set; }
    public DbSet<Horario> Horarios { get; set; }
    public DbSet<Sustitucion> Sustituciones { get; set; }
    public DbSet<Vacacion> Vacaciones { get; set; }
    public DbSet<Configuracion> Configuraciones { get; set; }
    public DbSet<NumeroCorrelativo> NumerosCorrelativos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Especialidad (1) -> Medico (muchos)
        modelBuilder.Entity<Especialidad>(entity =>
        {
            entity.HasKey(e => e.IdEspecialidad);
            entity.HasMany(e => e.Medicos)
                  .WithOne(m => m.Especialidad)
                  .HasForeignKey(m => m.IdEspecialidad)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Medico (1) -> Cita (muchos)
        modelBuilder.Entity<Medico>(entity =>
        {
            entity.HasKey(m => m.IdMedico);
            entity.HasMany(m => m.Citas)
                  .WithOne(c => c.Medico)
                  .HasForeignKey(c => c.IdMedico)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Paciente (1) -> Cita (muchos); y el médico y la ficha del paciente
        modelBuilder.Entity<Paciente>(entity =>
        {
            entity.HasKey(p => p.IdPaciente);
            entity.HasMany(p => p.Citas)
                  .WithOne(c => c.Paciente)
                  .HasForeignKey(c => c.IdPaciente)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Medico>().WithMany()
                  .HasForeignKey(p => p.IdMedico)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Especialidad>().WithMany()
                  .HasForeignKey(p => p.IdEspecialidad)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Departamento (1) -> Empleado (muchos)
        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(d => d.IdDepartamento);
            entity.HasMany(d => d.Empleados)
                  .WithOne(e => e.Departamento)
                  .HasForeignKey(e => e.IdDepartamento)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Rol (1) -> Usuario (muchos) y Rol (1) -> RolMenu (muchos)
        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(r => r.IdRol);
            entity.HasMany(r => r.Usuarios)
                  .WithOne(u => u.Rol)
                  .HasForeignKey(u => u.IdRol)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(r => r.RolMenus)
                  .WithOne(rm => rm.Rol)
                  .HasForeignKey(rm => rm.IdRol)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Menu (1) -> RolMenu (muchos) y Menu padre (1) -> Menu hijos (muchos)
        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(m => m.IdMenu);
            entity.HasMany(m => m.RolMenus)
                  .WithOne(rm => rm.Menu)
                  .HasForeignKey(rm => rm.IdMenu)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(m => m.MenuHijos)
                  .WithOne(h => h.MenuPadre)
                  .HasForeignKey(h => h.IdMenuPadre)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Solo llave primaria
        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado);
            entity.HasOne<Especialidad>().WithMany()
                  .HasForeignKey(e => e.IdEspecialidad)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Usuario>(entity => entity.HasKey(u => u.IdUsuario));
        modelBuilder.Entity<RolMenu>(entity => entity.HasKey(rm => rm.IdRolMenu));
        modelBuilder.Entity<Cita>(entity => entity.HasKey(c => c.IdCita));
        modelBuilder.Entity<Configuracion>(entity => entity.HasKey(c => c.IdConfiguracion));
        modelBuilder.Entity<NumeroCorrelativo>(entity => entity.HasKey(n => n.IdNumeroCorrelativo));

        // Médico (1) -> Horario (muchos). Si se borra el médico, se borran sus horarios.
        modelBuilder.Entity<Horario>(entity =>
        {
            entity.HasKey(h => h.IdHorario);
            entity.HasOne(h => h.Medico)
                  .WithMany()
                  .HasForeignKey(h => h.IdMedico)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Médico (1) -> Sustitucion (muchos)
        modelBuilder.Entity<Sustitucion>(entity =>
        {
            entity.HasKey(s => s.IdSustitucion);
            entity.HasOne(s => s.Medico)
                  .WithMany()
                  .HasForeignKey(s => s.IdMedico)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Vacacion: pertenece a un médico O a un empleado (los dos Id aceptan null)
        modelBuilder.Entity<Vacacion>(entity =>
        {
            entity.HasKey(v => v.IdVacacion);
            entity.HasOne(v => v.Medico)
                  .WithMany()
                  .HasForeignKey(v => v.IdMedico)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(v => v.Empleado)
                  .WithMany()
                  .HasForeignKey(v => v.IdEmpleado)
                  .OnDelete(DeleteBehavior.Cascade);
        });

    }
}