using Autofac;
using Autofac.Extensions.DependencyInjection;
using BancoMakers.Aplicacion.Comandos;
using BancoMakers.Aplicacion.Consultas;
using BancoMakers.Aplicacion.Interfaces;
using BancoMakers.Aplicacion.Interfaces.Auth;
using BancoMakers.Aplicacion.Interfaces.Comandos;
using BancoMakers.Aplicacion.Interfaces.Consultas;
using BancoMakers.Auth;
using BancoMakers.Infraestructura.Interfaces.Persistencia;
using BancoMakers.Infraestructura.Interfaces.Repositorio;
using BancoMakers.Infraestructura.Persistencia;
using BancoMakers.Infraestructura.Repositorio;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

builder.Host.ConfigureContainer<ContainerBuilder>(container =>
{
    container.RegisterType<UsuarioRepositorio>()
    .As<IUsuarioRepositorio>()
    .InstancePerLifetimeScope();

    container.RegisterType<JwtTokenService>()
    .As<IJwtTokenService>()
    .InstancePerLifetimeScope();

    container.RegisterType<PrestamoRepositorio>()
    .As<IPrestamoRepositorio>()
    .InstancePerLifetimeScope();

    container.RegisterType<UnitOfWork>()
    .As<IUnitOfWork>()
    .InstancePerLifetimeScope();

    container.RegisterType<SolicitarPrestamoComando>()
    .As<ISolicitarPrestamoComando>()
    .InstancePerLifetimeScope();

    container.RegisterType<ObtenerPrestamosBancariosAdministrador>()
    .As<IObtenerPrestamosBancariosAdministrador>()
    .InstancePerLifetimeScope();

    container.RegisterType<ObtenerPrestamosBancariosPorUsuario>()
    .As<IObtenerPrestamosBancariosPorUsuario>()
    .InstancePerLifetimeScope();

    container.RegisterType<ActualizarEstadoPrestamoComando>()
    .As<IActualizarEstadoPrestamoComando>()
    .InstancePerLifetimeScope();
    
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<BancoDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DevConnection")));

builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
