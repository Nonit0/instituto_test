using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;
using InstitutoBackend.Services;
using InstitutoBackend.Filters;

namespace InstitutoBackend
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

            // ==========================================
            // 1. Service DbContext
            // ==========================================
            string mySqlConnectionStr = Configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<colegioDbContext>(options =>
                options.UseMySql(mySqlConnectionStr, ServerVersion.AutoDetect(mySqlConnectionStr)));
            
            // ==========================================
            // 2. Declarar servicios con inyección de dependencias
            // ==========================================
            // AddScoped = una instancia por petición HTTP (lo más común en web)
            services.AddScoped<IAlergiaService, AlergiaService>();
            services.AddScoped<IAlumnoService, AlumnoService>();
            services.AddScoped<IAlumnoAlergiaService, AlumnoAlergiaService>();
            services.AddScoped<IAlumnoNecesidadEspecialService, AlumnoNecesidadEspecialService>();
            services.AddScoped<IAnioAcademicoService, AnioAcademicoService>();
            services.AddScoped<ICursoService, CursoService>();
            services.AddScoped<IDepartamentoService, DepartamentoService>();
            services.AddScoped<IGrupoService, GrupoService>();
            services.AddScoped<IMatriculaService, MatriculaService>();
            services.AddScoped<INecesidadEspecialService, NecesidadEspecialService>();
            services.AddScoped<IPadreTutorService, PadreTutorService>();
            services.AddScoped<IProfesorService, ProfesorService>();

            // ==========================================
            // 3. Configuración CORS
            // ==========================================
            /*
                        services.AddCors(options =>
            {
                options.AddPolicy("PermitirAngular", builder =>
                {
                    builder.WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });
            */

            // ==========================================
            // 4. AddController / MVC
            // ==========================================
            services.AddControllers(options => 
            {
                // 1. Registramos el Filtro Global de Excepciones
                options.Filters.Add<GlobalExceptionFilter>();
            })
            .AddJsonOptions(x =>
                // Tu parche antibucles (Inception)
                x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve)
                
            // 2. MAGIA PARA SWAGGER: Le decimos que documente automáticamente 
            // los errores 400 y 500 en todos los controladores sin poner etiquetas a mano.
            .ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressMapClientErrors = false; // Permite que .NET mapee errores estándar
            });

            // ==========================================
            // 5. Swagger
            // ==========================================
            services.AddSwaggerGen(c =>
            {
                // 1. Información más completa y profesional
                c.SwaggerDoc("v1", new OpenApiInfo 
                { 
                    Title = "API Instituto Backend", 
                    Version = "v1",
                    Description = "API REST para la gestión integral del instituto.",
                    Contact = new OpenApiContact
                    {
                        Name = "Soporte Técnico",
                        Email = "[EMAIL_ADDRESS]",
                        Url = new Uri("https://tuinstituto.com/contacto")
                    }
                });
            });

            // ==========================================
            // 6. JWT Authentication
            // ==========================================
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "InstitutoBackend v1"));
            }

            app.UseHttpsRedirection();

            // ==========================================
            // 1. Routing
            // ==========================================
            app.UseRouting();

            // ==========================================
            // 2. CORS
            // ==========================================
            /*
            app.UseCors("PermitirAngular");
            */

            // ==========================================
            // 3. Authorization
            // ==========================================
            app.UseAuthorization();

            // ==========================================
            // 4. Endpoints
            // ==========================================
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
