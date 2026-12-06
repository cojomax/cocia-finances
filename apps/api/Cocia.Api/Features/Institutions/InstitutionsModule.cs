namespace Cocia.Api.Features.Institutions;

public static class InstitutionsModule
{
    public static IServiceCollection AddInstitutions(this IServiceCollection services) =>
        services.AddScoped<ListInstitutions.Handler>();

    public static IEndpointRouteBuilder MapInstitutions(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/institutions").WithTags("Institutions");
        ListInstitutions.Map(group);

        return app;
    }
}
