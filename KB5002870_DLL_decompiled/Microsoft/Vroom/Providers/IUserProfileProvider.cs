using System.Web.OData.Query;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal interface IUserProfileProvider
{
	void RegisterForDirectoryIdResolution(ISPUser user);

	void RegisterForDirectoryIdResolution(ISPList list, ODataQueryOptions queryOptions);

	void RegisterForDirectoryIdResolution(ISPListItem listItem, ODataQueryOptions queryOptions);

	void RegisterForDirectoryIdResolution(ISPSite site, ODataQueryOptions queryOptions);

	void ResolveDirectoryIds();
}
