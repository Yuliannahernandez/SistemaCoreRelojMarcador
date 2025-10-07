using MySql.Data.MySqlClient;
using SistemaRelojMarcador.Repository.Implementations;
using SistemaRelojMarcador.Repository.Interfaces;
using SistemaRelojMarcador.Services.Implementations;
using SistemaRelojMarcador.Services.Interfaces;
using RelojMarcador.Repository.Implementations;
using RelojMarcador.Repository.Interfaces;
using RelojMarcador.Services.Implementations;
using RelojMarcador.Services.Interfaces;
using SistemaRelojMarcador.Filters;

var builder = WebApplication.CreateBuilder(args);

// Obtener connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


Console.WriteLine("=== Probando conexión a MySQL ===");
try
{
    using var connection = new MySqlConnection(connectionString);
    connection.Open();
    Console.WriteLine("Conexión exitosa a MySQL");
    connection.Close();
}
catch (Exception ex)
{
    Console.WriteLine($"Error de conexión: {ex.Message}");
}
Console.WriteLine("==============================\n");

// Configurar Razor Pages
builder.Services.AddRazorPages();

builder.Services.AddScoped<IRolRepository>(provider => new RolRepository(connectionString!));
builder.Services.AddScoped<IFuncionarioRepository>(provider => new FuncionarioRepository(connectionString!));
builder.Services.AddScoped<ITipoIdentificacionRepository>(provider => new TipoIdentificacionRepository(connectionString!));

builder.Services.AddScoped<IRolService, RolService>();
builder.Services.AddScoped<IFuncionarioService, FuncionarioService>();
builder.Services.AddScoped<ITipoIdentificacionService, TipoIdentificacionService>();
builder.Services.AddScoped<IAreaRepository>(provider =>
    new AreaRepository(connectionString!));
builder.Services.AddScoped<IAreaFuncionarioRepository>(provider =>
    new AreaFuncionarioRepository(connectionString!));
builder.Services.AddScoped<IAreaFuncionarioService, AreaFuncionarioService>();

// Configurar sesiones
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(5);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".RelojMarcador.Session";
});


builder.Services.AddRazorPages(options =>
{
    
    options.Conventions.ConfigureFilter(new SessionCheckPageFilter());
});

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

// Registrar repositorios con connection string
builder.Services.AddScoped<IFuncionarioRepository>(provider =>
    new FuncionarioRepository(connectionString!));
builder.Services.AddScoped<IRolRepository>(provider =>
    new RolRepository(connectionString!));
builder.Services.AddScoped<ITipoIdentificacionRepository>(provider =>
    new TipoIdentificacionRepository(connectionString!));
builder.Services.AddScoped<ISesionRepository>(provider =>
    new SesionRepository(connectionString!));
builder.Services.AddScoped<IBitacoraRepository>(provider =>
    new BitacoraRepository(connectionString!));
builder.Services.AddScoped<IMotivoAusenciaRepository>(provider =>
    new MotivoAusenciaRepository(connectionString!));
builder.Services.AddScoped<ITipoInconsistenciaRepository>(provider =>
    new TipoInconsistenciaRepository(connectionString!));

// Registrar servicios
builder.Services.AddScoped<IFuncionarioService, FuncionarioService>();
builder.Services.AddScoped<IRolService, RolService>();
builder.Services.AddScoped<ITipoIdentificacionService, TipoIdentificacionService>();
builder.Services.AddScoped<ISesionService, SesionService>();
builder.Services.AddScoped<IMotivoAusenciaService, MotivoAusenciaService>();
builder.Services.AddScoped<ITipoInconsistenciaService, TipoInconsistenciaService>();
builder.Services.AddScoped<IAreaService, AreaService>();
builder.Services.AddScoped<IHorarioService, HorarioService>();

//// Configurar HTTPS 
//builder.Services.AddHttpsRedirection(options =>
//{
//    options.HttpsPort = 7182;
//});

var app = builder.Build();

// Configurar el pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
  

app.MapRazorPages();

app.Run();