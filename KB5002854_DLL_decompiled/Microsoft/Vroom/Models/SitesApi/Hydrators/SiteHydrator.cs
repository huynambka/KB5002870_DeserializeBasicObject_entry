using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models.Edm;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Models.SitesApi.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.SitesApi.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPSite, ISPWeb, Site>))]
internal class SiteHydrator : ModelHydratorBase<Site>, IModelHydrator<ISPSite, ISPWeb, Site>
{
	private readonly IFeatureHelper featureHelper;

	private readonly IStringSerializer<SiteKey> siteKeySerializer;

	public SiteHydrator(ISelma selma, IEdmModelFactory edmModelFactory, IStringSerializer<SiteKey> siteKeySerializer, IFeatureHelper featureHelper)
		: base(selma, edmModelFactory)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)siteKeySerializer, "siteKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		this.siteKeySerializer = siteKeySerializer;
		this.featureHelper = featureHelper;
	}

	public bool CanHydrateFrom(ISPSite site, ISPWeb web)
	{
		if (site != null)
		{
			return web != null;
		}
		return false;
	}

	public void Hydrate(Site model, ISPSite site, ISPWeb web, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)site, "site");
		ObjectExtensions.ThrowIfArgumentNull((object)web, "web");
		ICollection<SelectedProperty> requestedProperties = base.GetRequestedProperties(queryOptions);
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Site, string>>)((Site s) => s.Id), (Func<string>)(() => siteKeySerializer.Serialize(new SiteKey(site.HostName, site.Id, web.Id))));
		base.SetIfRequested<DateTimeOffset?>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Site, DateTimeOffset?>>)((Site s) => s.CreatedDateTime), (Func<DateTimeOffset?>)(() => web.Created));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Site, string>>)((Site s) => s.Description), (Func<string>)(() => web.Description));
		base.SetIfRequested<DateTimeOffset?>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Site, DateTimeOffset?>>)((Site s) => s.LastModifiedDateTime), (Func<DateTimeOffset?>)(() => web.Modified));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Site, string>>)((Site s) => s.Name), (Func<string>)(() => web.Name));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Site, string>>)((Site s) => s.Title), (Func<string>)(() => web.Title));
		if (featureHelper.IsKilled(VroomSPConstants.KillSwitches.UseSPResourcePathForUrls, "20180321", "UseSPResourcePathForUrls"))
		{
			base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Site, string>>)((Site s) => s.WebUrl), (Func<string>)(() => web.Url));
		}
		else
		{
			base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Site, string>>)((Site s) => s.WebUrl), (Func<string>)(() => web.Path.ToUri().AbsoluteUri));
		}
		base.HydrateIfRequested<ISPSite, SiteCollectionFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Site, SiteCollectionFacet>>)((Site s) => s.SiteCollection), (Func<ISPSite>)(() => site), queryOptions);
		base.HydrateIfRequested<ISPSite, ISPWeb, SharepointIdFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, "sharepointIds", (Func<ISPSite>)(() => site), (Func<ISPWeb>)(() => web), queryOptions);
	}
}
