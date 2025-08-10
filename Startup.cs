using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MiPrimerAppMVC.Data;
using MiPrimerAppMVC.Data.Repository;
using MiPrimerAppMVC.Data.Repository.Interfaces;

namespace MiPrimerAppMVC
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            // RECIBE LA CONFIGURACIÓN DE LA APLICACIÓN
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            // CONFIGURACIÓN DE SERVICIOS SQLITE
            services.AddControllersWithViews();
            services.AddDbContext<ProductosContext>(options =>
                        options.UseSqlite(Configuration.GetConnectionString("ProductosContext"))
            );

            services.AddScoped<IProductoRepository,ProductoRepository>();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // CONFIGURACIÓN DEL ENTORNO DE DESARROLLO
            if (env.IsDevelopment())
            {
                // PRUEBAS INTERNAS
                app.UseDeveloperExceptionPage();
            }
            else
            {
                // PRUEBAS EXTERNAS 
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            // CONFIGURACIÓN DE HTTPS
            app.UseHttpsRedirection();
            // CONFIGURACIÓN DE ARCHIVOS ESTÁTICOS
            app.UseStaticFiles();
            // CONFIGURACIÓN DE RUTEO
            app.UseRouting();
            // CONFIGURACIÓN DE AUTORIZACIÓN
            app.UseAuthorization();
            // CONFIGURACIÓN DE ENDPOINTS
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
