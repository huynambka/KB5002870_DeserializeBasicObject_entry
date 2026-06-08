using System;
using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPSite, ISPWeb, ISPList, ISPListItem, SharepointIdFacet>))]
[ServiceImplementation(typeof(IModelHydrator<ISPSite, ISPWeb, ISPList, SharepointIdFacet>))]
[ServiceImplementation(typeof(IModelHydrator<ISPSite, ISPWeb, SharepointIdFacet>))]
internal class SharepointIdsHydrator : IModelHydrator<ISPSite, ISPWeb, SharepointIdFacet>, IModelHydrator<ISPSite, ISPWeb, ISPList, SharepointIdFacet>, IModelHydrator<ISPSite, ISPWeb, ISPList, ISPListItem, SharepointIdFacet>
{
	private readonly IFeatureHelper featureHelper;

	public SharepointIdsHydrator(IFeatureHelper featureHelper)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		this.featureHelper = featureHelper;
	}

	public bool CanHydrateFrom(ISPSite site, ISPWeb web, ISPList list, ISPListItem listItem)
	{
		if (listItem != null)
		{
			return CanHydrateFrom(site, web, list);
		}
		return false;
	}

	public bool CanHydrateFrom(ISPSite site, ISPWeb web, ISPList list)
	{
		if (list != null)
		{
			return CanHydrateFrom(site, web);
		}
		return false;
	}

	public bool CanHydrateFrom(ISPSite site, ISPWeb web)
	{
		if (site != null)
		{
			return web != null;
		}
		return false;
	}

	public void Hydrate(SharepointIdFacet model, ISPSite site, ISPWeb web, ISPList list, ISPListItem listItem, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)listItem, "listItem");
		model.ListItemId = listItem.Id.ToString();
		model.ListItemUniqueId = listItem.UniqueId.ToString();
		model.SyncResourceId = SyncUtils.ResourceIdFromUniqueId(listItem.UniqueId);
		Hydrate(model, site, web, list, queryOptions);
	}

	public void Hydrate(SharepointIdFacet model, ISPSite site, ISPWeb web, ISPList list, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)list, "list");
		model.ListId = list.Id.ToString();
		Hydrate(model, site, web, queryOptions);
	}

	public void Hydrate(SharepointIdFacet model, ISPSite site, ISPWeb web, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)site, "site");
		ObjectExtensions.ThrowIfArgumentNull((object)web, "web");
		if (featureHelper.IsKilled(VroomSPConstants.KillSwitches.UseSPResourcePathForUrls, "20180321", "UseSPResourcePathForUrls"))
		{
			model.SiteUrl = web.Url;
		}
		else
		{
			model.SiteUrl = web.Path.ToUri().AbsoluteUri;
		}
		model.WebId = web.Id.ToString();
		model.SiteId = site.Id.ToString();
		string tenantId = null;
		try
		{
			SPTenantStore val = SPTenantStore.TryLoadFromSiteSubscriptionId(SPSiteSubscriptionIdentifier.op_Implicit(SPServiceContext.Current.SiteSubscriptionId), true);
			if (val != null)
			{
				tenantId = val.CompanyId.ToString();
				val.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24700103u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Site: SiteSubscriptionId is not available. " + ex.ToString());
		}
		model.TenantId = tenantId;
	}
}
