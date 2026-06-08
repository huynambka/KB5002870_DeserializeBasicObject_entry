using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Models.Edm;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Models.SitesApi.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.SitesApi.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPSite, ISPWeb, ISPList, List>))]
internal class ListHydrator : ModelHydratorBase<List>, IModelHydrator<ISPSite, ISPWeb, ISPList, List>
{
	private readonly IStringSerializer<SiteKey> siteKeySerializer;

	public ListHydrator(ISelma selma, IEdmModelFactory edmModelFactory, IStringSerializer<SiteKey> siteKeySerializer)
		: base(selma, edmModelFactory)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)siteKeySerializer, "siteKeySerializer");
		this.siteKeySerializer = siteKeySerializer;
	}

	public bool CanHydrateFrom(ISPSite site, ISPWeb web, ISPList list)
	{
		if (site != null && web != null)
		{
			return list != null;
		}
		return false;
	}

	public void Hydrate(List model, ISPSite site, ISPWeb web, ISPList list, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)site, "site");
		ObjectExtensions.ThrowIfArgumentNull((object)web, "web");
		ObjectExtensions.ThrowIfArgumentNull((object)list, "list");
		ICollection<SelectedProperty> requestedProperties = base.GetRequestedProperties(queryOptions);
		base.SetIfRequested<DateTimeOffset?>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, DateTimeOffset?>>)((List l) => l.CreatedDateTime), (Func<DateTimeOffset?>)(() => list.Created));
		base.SetIfRequested<DateTimeOffset?>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, DateTimeOffset?>>)((List l) => l.LastModifiedDateTime), (Func<DateTimeOffset?>)(() => list.Modified));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, string>>)((List l) => l.Description), (Func<string>)(() => list.Description));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, string>>)((List l) => l.DisplayName), (Func<string>)(() => list.Title));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, string>>)((List l) => l.ETag), (Func<string>)(() => list.ETag));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, string>>)((List l) => l.Id), (Func<string>)(() => list.Id.ToString()));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, string>>)((List l) => l.Name), (Func<string>)delegate
		{
			string url = list.Url;
			return (!string.IsNullOrEmpty(url)) ? Uri.UnescapeDataString(url.Substring(url.LastIndexOf('/') + 1)) : string.Empty;
		});
		base.SetIfRequested<ItemReference>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, ItemReference>>)((List l) => l.ParentReference), (Func<ItemReference>)delegate
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			ItemReference val = new ItemReference();
			SiteKey instance = new SiteKey(site.HostName, site.Id, web.Id);
			((VroomObject)val).DynamicProperties.Add("siteId", siteKeySerializer.Serialize(instance));
			return val;
		});
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, string>>)((List l) => l.WebUrl), (Func<string>)(() => list.Url));
		base.HydrateIfRequested<ISPList, ListInfoFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, ListInfoFacet>>)((List l) => l.ListInfo), (Func<ISPList>)(() => list), queryOptions);
		base.HydrateIfRequested<ISPUser, IdentitySet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, IdentitySet>>)((List l) => l.CreatedBy), (Func<ISPUser>)(() => list.Creator), queryOptions);
		base.HydrateIfRequested<ISPUser, IdentitySet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, IdentitySet>>)((List l) => l.LastModifiedBy), (Func<ISPUser>)(() => list.Modifier), queryOptions);
		base.HydrateIfRequested<ISPList, SystemFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<List, SystemFacet>>)((List l) => l.System), (Func<ISPList>)(() => list), queryOptions);
		base.HydrateIfRequested<ISPSite, ISPWeb, ISPList, SharepointIdFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, "sharepointIds", (Func<ISPSite>)(() => site), (Func<ISPWeb>)(() => web), (Func<ISPList>)(() => list), queryOptions);
	}
}
