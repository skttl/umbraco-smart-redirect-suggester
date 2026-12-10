using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Api.Common.OpenApi;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Api.Management.OpenApi;
using Umbraco.Community.SmartRedirectSuggester.Services;

namespace Umbraco.Community.SmartRedirectSuggester.Composers
{
    public class SmartRedirectSuggesterApiComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            builder.Services.AddSingleton<ISmartRedirectSuggesterService, SmartRedirectSuggesterService>();
            builder.AddBackOfficeOpenApiDocument(
                Constants.ApiName,
                document => document
                    .WithTitle("Smart Redirect Suggester Backoffice API")
                    .ConfigureOpenApiOptions(options => options.AddBackofficeSecurityRequirements()));
        }
    }
}
