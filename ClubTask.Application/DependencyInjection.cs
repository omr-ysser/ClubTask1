using ClubTask.Application.Features.Cities.Commands.AddCity;
using ClubTask.Application.Features.Cities.Queries.GetCitiesByCountryId;
using ClubTask.Application.Features.Cities.Queries.GetCityById;
using ClubTask.Application.Features.Clubs.Commands;
using ClubTask.Application.Features.Clubs.Commands.CreateClub;
using ClubTask.Application.Features.Clubs.Commands.DeleteClub;
using ClubTask.Application.Features.Clubs.Commands.RestoreClub;
using ClubTask.Application.Features.Clubs.Commands.UpdateClub;
using ClubTask.Application.Features.Clubs.Commands.UpdateShowInPoloCamps;
using ClubTask.Application.Features.Clubs.Queries.GetAllClubs;
using ClubTask.Application.Features.Clubs.Queries.GetClubById;
using ClubTask.Application.Features.Countries.Commands.AddCountry;
using ClubTask.Application.Features.Countries.Queries.GetAllCountries;
using ClubTask.Application.Features.Countries.Queries.GetCountryById;
using ClubTask.Application.Features.Documents.Commands.CreateDocument;
using ClubTask.Application.Features.Documents.Commands.DeleteDocumentImage;
using ClubTask.Application.Features.Documents.Queries.GetAllDocuments;
using ClubTask.Application.Features.Documents.Queries.GetDocumentContent;
using Microsoft.Extensions.DependencyInjection;

namespace ClubTask.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<AddCountryValidator>();
        services.AddScoped<AddCountryHandler>();
        services.AddScoped<GetCountryByIdValidator>();
        services.AddScoped<GetCountryByIdHandler>();
        services.AddScoped<GetAllCountriesValidator>();
        services.AddScoped<GetAllCountriesHandler>();

        services.AddScoped<AddCityValidator>();
        services.AddScoped<AddCityHandler>();
        services.AddScoped<GetCityByIdValidator>();
        services.AddScoped<GetCityByIdHandler>();
        services.AddScoped<GetCitiesByCountryIdValidator>();
        services.AddScoped<GetCitiesByCountryIdHandler>();

        services.AddScoped<CreateDocumentValidator>();
        services.AddScoped<CreateDocumentHandler>();
        services.AddScoped<GetAllDocumentsValidator>();
        services.AddScoped<GetAllDocumentsHandler>();
        services.AddScoped<GetDocumentContentValidator>();
        services.AddScoped<GetDocumentContentHandler>();
        services.AddScoped<DeleteDocumentImageHandler>();

        services.AddScoped<ClubRelationsValidator>();
        services.AddScoped<CreateClubValidator>();
        services.AddScoped<CreateClubHandler>();
        services.AddScoped<UpdateClubValidator>();
        services.AddScoped<UpdateClubHandler>();
        services.AddScoped<DeleteClubValidator>();
        services.AddScoped<DeleteClubHandler>();
        services.AddScoped<RestoreClubValidator>();
        services.AddScoped<RestoreClubHandler>();
        services.AddScoped<UpdateShowInPoloCampsValidator>();
        services.AddScoped<UpdateShowInPoloCampsHandler>();
        services.AddScoped<GetClubByIdValidator>();
        services.AddScoped<GetClubByIdHandler>();
        services.AddScoped<GetAllClubsValidator>();
        services.AddScoped<GetAllClubsHandler>();

        return services;
    }
}