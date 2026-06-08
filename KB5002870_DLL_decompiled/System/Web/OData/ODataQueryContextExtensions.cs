using System.Linq;
using System.Web.Http.Dispatcher;
using System.Web.OData.Query;
using Microsoft.Extensions.DependencyInjection;

namespace System.Web.OData;

internal static class ODataQueryContextExtensions
{
	public static IAssembliesResolver GetAssembliesResolver(this ODataQueryContext context)
	{
		return ServiceProviderServiceExtensions.GetRequiredService<IAssembliesResolver>(context.RequestContainer);
	}

	public static ODataQuerySettings UpdateQuerySettings(this ODataQueryContext context, ODataQuerySettings querySettings, IQueryable query)
	{
		ODataQuerySettings requiredService = ServiceProviderServiceExtensions.GetRequiredService<ODataQuerySettings>(context.RequestContainer);
		requiredService.CopyFrom(querySettings);
		if (requiredService.HandleNullPropagation == HandleNullPropagationOption.Default)
		{
			requiredService.HandleNullPropagation = ((query == null) ? HandleNullPropagationOption.True : HandleNullPropagationOptionHelper.GetDefaultHandleNullPropagationOption(query));
		}
		return requiredService;
	}
}
