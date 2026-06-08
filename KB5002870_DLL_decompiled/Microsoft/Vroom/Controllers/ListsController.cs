using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.ModelBinding;
using System.Web.OData.Query;
using System.Web.OData.Routing;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Application.Routing;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.SitesApi;
using Microsoft.Vroom.Models.SitesApi.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Controllers;

[ODataRoutePrefix("sites({siteKey})")]
[ODataRoutePrefix("sites({siteKey})/oneDrive.getByPath(path={pathKey})")]
internal class ListsController : VroomControllerBase
{
	private readonly IModelHydrator<ISPSite, ISPWeb, ISPList, List> listHydrator;

	public ListsController(IModelHydrator<ISPSite, ISPWeb, ISPList, List> listHydrator)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)listHydrator, "listHydrator");
		this.listHydrator = listHydrator;
	}

	[HttpGet]
	[HttpHead]
	[ODataRoute("lists")]
	public Task<IHttpActionResult> GetListsAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<List> queryOptions)
	{
		ResourceHandle resourceHandle2 = (ResourceHandle)(object)resourceHandle;
		bool includeSystemLists = queryOptions != null && ((ODataQueryOptions)queryOptions).SelectExpand != null && ((ODataQueryOptions)queryOptions).SelectExpand.SelectExpandClause != null && ODataQueryOptionsExtensions.IsPropertySelected((ODataQueryOptions)(object)queryOptions, "system", true);
		ISPSite site = resourceHandle2.GetSite();
		ISPWeb web = resourceHandle2.GetWeb();
		IEnumerable<ISPList> allLists = web.Lists.GetAllLists(includeSystemLists);
		List<List> list = new List<List>();
		foreach (ISPList item in allLists)
		{
			List list2 = new List();
			listHydrator.Hydrate(list2, site, web, item, (ODataQueryOptions)(object)queryOptions);
			list.Add(list2);
		}
		return Task.FromResult<IHttpActionResult>((IHttpActionResult)(object)((VroomControllerBase)this).Ok<ListsFacet>(new ListsFacet(list), (IResponsePathBuilder)null, (string)null, (string)null, true));
	}

	[HttpGet]
	[HttpHead]
	[ODataRoute("lists({listKey})")]
	public Task<IHttpActionResult> GetListAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<List> queryOptions)
	{
		ResourceHandle resourceHandle2 = (ResourceHandle)(object)resourceHandle;
		List list = new List();
		ISPSite site = resourceHandle2.GetSite();
		ISPWeb web = resourceHandle2.GetWeb();
		ISPList list2 = resourceHandle2.GetList(fetchMetadata: true);
		listHydrator.Hydrate(list, site, web, list2, (ODataQueryOptions)(object)queryOptions);
		return Task.FromResult<IHttpActionResult>((IHttpActionResult)(object)((VroomControllerBase)this).Ok<List>(list, (IResponsePathBuilder)null, (string)null, (string)null, true));
	}
}
