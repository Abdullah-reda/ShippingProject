using BL.Contract;
using BL.Contract.Shipment;
using BL.Contracts;
using BL.Contracts.Shipment;
using BL.Mapping;
using BL.Services;
using BL.Services.Payment;
using BL.Services.Shipment;
using BL.Services.Shipment.ManageState;
using DAL.Contracts;
using DAL.DbContext;
using DAL.Repositories;
using DAL.UserModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Net.Http.Headers;
using Ui.Services;


namespace UI.Services
{
    public class RegisterdServicesHelper
    {
        public static void RegisterServices(WebApplicationBuilder builder)
        {
            builder.Services.AddDbContext<ShippingContext>(options =>
             options.UseSqlServer(builder.Configuration.GetConnectionString("ShippingConnection")));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.AllowedForNewUsers = true;
            })
              .AddEntityFrameworkStores<ShippingContext>()
              .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.Cookie.HttpOnly = true;
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddHttpClient("ApiClient", client =>
            {
                // Base URL will be configured in GenericApiClient constructor using appsettings.json
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            Serilog.Log.Logger = new LoggerConfiguration()
              .WriteTo.Console()
              .WriteTo.MSSqlServer(
              connectionString: builder.Configuration.GetConnectionString("ShippingConnection"),
              tableName: "Log",
              autoCreateSqlTable: true)
              .CreateLogger();
              builder.Host.UseSerilog();

            builder.Services.AddScoped<GenericApiClient>();
            builder.Services.AddScoped(typeof(ITableRepository<>), typeof(TableRepository<>));
            builder.Services.AddScoped(typeof(IViewRepository<>), typeof(ViewRepository<>));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IShippingType, ShippingTypeService>();
            builder.Services.AddScoped<ICity, CityService>();
            builder.Services.AddScoped<ICountry, CountryService>();
            builder.Services.AddScoped<ICarrier, CarrierService>();
            builder.Services.AddScoped<IPaymentMethod, PaymentMethodService>();
            builder.Services.AddScoped<ISetting, SettingService>();

            builder.Services.AddScoped<IShipmentQuery, ShipmentQueryService>();
            builder.Services.AddScoped<IShipmentCommand, ShipmentCommandService>();
            builder.Services.AddScoped<IShipmentStatus, ShipmentStatusService>();
            builder.Services.AddScoped<IShipmentStateHandlerFactory, ShipmentStateHandlerFactory>();
            builder.Services.AddScoped< ApproveShipment>();
            builder.Services.AddScoped<ReadyShipment>();
            builder.Services.AddScoped<ShippedShipment>();
            builder.Services.AddScoped<DelivredShipment>();
            builder.Services.AddScoped<ReturnedShipment>();

            builder.Services.AddHttpClient<PayPalGateway>();
            builder.Services.AddHttpClient<PaymobGateway>();
            builder.Services.AddScoped<PaymentFactory>();

            builder.Services.AddScoped<ISubscriptionPackage, SubscriptionPackageService>();
            builder.Services.AddScoped<IUserReceiver, UserReceiverService>();
            builder.Services.AddScoped<IUserSebder, UserSebderService>();
            builder.Services.AddScoped<IUserSubscription, UserSubscriptionService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IPackageType, PackageTypeService>();
            builder.Services.AddScoped<IRateCalculator, RateCalculatorService>();
            builder.Services.AddScoped<ITrackingNumberCreator, TrackingNumberCreatorService>();
            builder.Services.AddScoped<IRefreshTokens, RefreshTokenService>();
            builder.Services.AddScoped<IRefreshTokenRetriver, RefreshTokenRetriverService>();


            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(MappingProfile).Assembly);
            });

        }
    }
}
