using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.ModelBinding;
using System.Web.OData.Query;
using System.Web.OData.Routing;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Routing;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.SitesApi;
using Microsoft.Vroom.Models.SitesApi.Facets;
using Microsoft.Vroom.Providers;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Controllers;

[ODataRoutePrefix("sites({siteKey})")]
[ODataRoutePrefix("sites({siteKey})/oneDrive.getByPath(path={pathKey})")]
internal class ListItemsController : VroomControllerBase
{
	private readonly ICamlQueryProvider camlQueryProvider;

	private readonly IModelHydrator<ISPSite, ISPWeb, ISPList, List> listHydrator;

	private readonly IModelHydrator<ISPSite, ISPWeb, ISPList, ISPListItem, ListItem> listItemHydrator;

	public ListItemsController(ICamlQueryProvider camlQueryProvider, IModelHydrator<ISPSite, ISPWeb, ISPList, List> listHydrator, IModelHydrator<ISPSite, ISPWeb, ISPList, ISPListItem, ListItem> listItemHydrator)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)camlQueryProvider, "camlQueryProvider");
		ObjectExtensions.ThrowIfArgumentNull((object)listHydrator, "listHydrator");
		ObjectExtensions.ThrowIfArgumentNull((object)listItemHydrator, "listItemHydrator");
		this.camlQueryProvider = camlQueryProvider;
		this.listHydrator = listHydrator;
		this.listItemHydrator = listItemHydrator;
	}

	[HttpGet]
	[HttpHead]
	[ODataRoute("items({listItemKey})")]
	public Task<IHttpActionResult> GetItemAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<BaseItem> queryOptions)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		ResourceHandle resourceHandle2 = (ResourceHandle)(object)resourceHandle;
		if (resourceHandle2.ListItemKey.UniqueId == default(Guid))
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The item id must be provided in guid form")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(24700066u));
		}
		ISPSite site = resourceHandle2.GetSite();
		ISPWeb web = resourceHandle2.GetWeb();
		BaseItem baseItem;
		try
		{
			ISPListItem listItem = web.GetListItem(resourceHandle2.ListItemKey.UniqueId);
			ListItem listItem2 = new ListItem();
			listItemHydrator.Hydrate(listItem2, site, web, listItem.ParentList, listItem, (ODataQueryOptions)(object)queryOptions);
			baseItem = listItem2;
		}
		catch (ItemNotFoundVroomException)
		{
			ISPList list = web.Lists.GetList(resourceHandle2.ListItemKey.UniqueId, fetchMetadata: true);
			List list2 = new List();
			listHydrator.Hydrate(list2, site, web, list, (ODataQueryOptions)(object)queryOptions);
			baseItem = list2;
		}
		return Task.FromResult<IHttpActionResult>((IHttpActionResult)(object)((VroomControllerBase)this).Ok<BaseItem>(baseItem, (IResponsePathBuilder)null, (string)null, (string)null, true));
	}

	[HttpGet]
	[HttpHead]
	[ODataRoute("lists({listKey})/items")]
	public Task<IHttpActionResult> GetListItemsAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<ListItem> queryOptions)
	{
		ResourceHandle resourceHandle2 = (ResourceHandle)(object)resourceHandle;
		List<ListItem> list = new List<ListItem>();
		ISPSite site = resourceHandle2.GetSite();
		ISPWeb web = resourceHandle2.GetWeb();
		ISPList list2 = resourceHandle2.GetList();
		ISPQuery query = camlQueryProvider.BuildQueryForChildren(queryOptions);
		IEnumerable<ISPListItem> items = list2.GetItems(query, (ODataQueryOptions)(object)queryOptions);
		foreach (ISPListItem item in items)
		{
			ListItem listItem = new ListItem();
			listItemHydrator.Hydrate(listItem, site, web, list2, item, (ODataQueryOptions)(object)queryOptions);
			list.Add(listItem);
		}
		return Task.FromResult<IHttpActionResult>((IHttpActionResult)(object)((VroomControllerBase)this).Ok<ListItemsFacet>(new ListItemsFacet(list), (IResponsePathBuilder)null, (string)null, (string)null, true));
	}

	[HttpGet]
	[HttpHead]
	[ODataRoute("lists({listKey})/items({listItemKey})")]
	public Task<IHttpActionResult> GetListItemAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<ListItem> queryOptions)
	{
		ResourceHandle resourceHandle2 = (ResourceHandle)(object)resourceHandle;
		ListItem listItem = new ListItem();
		ISPSite site = resourceHandle2.GetSite();
		ISPWeb web = resourceHandle2.GetWeb();
		ISPList list = resourceHandle2.GetList();
		ISPQuery query = camlQueryProvider.BuildQuery(resourceHandle2.ListItemKey, queryOptions);
		ISPListItem item = list.GetItem(query);
		listItemHydrator.Hydrate(listItem, site, web, list, item, (ODataQueryOptions)(object)queryOptions);
		return Task.FromResult<IHttpActionResult>((IHttpActionResult)(object)((VroomControllerBase)this).Ok<ListItem>(listItem, (IResponsePathBuilder)null, (string)null, (string)null, true));
	}
}
