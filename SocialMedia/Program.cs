
using Scalar.AspNetCore;
using SocialMedia.Helpers;
using SocialMedia.Interface;
using SocialMedia.Service;
using SocialMedia.Service.MetaService;

namespace SocialMedia
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddHttpClient<InstagramServiceRSS>();
            builder.Services.AddHttpClient<IYouTubeService, YouTubeService>();
            builder.Services.AddHttpClient<MetaAuthService>();
            builder.Services.AddHttpClient<FacebookPageService>();
            builder.Services.AddHttpClient<InstagramService>();
            builder.Services.AddHttpClient<MessengerService>();
            builder.Services.AddHttpClient<MetaTokenHelper>();
            builder.Services.AddHttpClient<XService>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
