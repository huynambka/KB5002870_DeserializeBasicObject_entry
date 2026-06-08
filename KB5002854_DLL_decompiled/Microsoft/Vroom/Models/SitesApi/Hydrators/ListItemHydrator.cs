using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Models.Edm;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.SitesApi.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPSite, ISPWeb, ISPList, ISPListItem, ListItem>))]
internal class ListItemHydrator : ModelHydratorBase<ListItem>, IModelHydrator<ISPSite, ISPWeb, ISPList, ISPListItem, ListItem>
{
	public ListItemHydrator(ISelma selma, IEdmModelFactory edmModelFactory)
		: base(selma, edmModelFactory)
	{
	}

	public bool CanHydrateFrom(ISPSite site, ISPWeb web, ISPList list, ISPListItem listItem)
	{
		if (site != null && web != null && list != null)
		{
			return listItem != null;
		}
		return false;
	}

	public void Hydrate(ListItem model, ISPSite site, ISPWeb web, ISPList list, ISPListItem listItem, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)site, "site");
		ObjectExtensions.ThrowIfArgumentNull((object)web, "web");
		ObjectExtensions.ThrowIfArgumentNull((object)list, "list");
		ObjectExtensions.ThrowIfArgumentNull((object)listItem, "listItem");
		ICollection<SelectedProperty> requestedProperties = base.GetRequestedProperties(queryOptions);
		base.SetIfRequested<DateTimeOffset?>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<ListItem, DateTimeOffset?>>)((ListItem i) => i.CreatedDateTime), (Func<DateTimeOffset?>)(() => listItem.CreatedDateTime));
		base.SetIfRequested<DateTimeOffset?>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<ListItem, DateTimeOffset?>>)((ListItem i) => i.LastModifiedDateTime), (Func<DateTimeOffset?>)(() => ((IHaveModifiedDateTime)listItem).LastModifiedDateTime));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<ListItem, string>>)((ListItem i) => i.ETag), (Func<string>)(() => ((IHaveETag)listItem).ETag));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<ListItem, string>>)((ListItem i) => i.Id), (Func<string>)(() => listItem.Id.ToString()));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<ListItem, string>>)((ListItem i) => i.WebUrl), (Func<string>)(() => listItem.Url));
		base.HydrateIfRequested<ISPUser, IdentitySet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<ListItem, IdentitySet>>)((ListItem i) => i.CreatedBy), (Func<ISPUser>)(() => listItem.CreatedBy), queryOptions);
		base.HydrateIfRequested<ISPUser, IdentitySet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<ListItem, IdentitySet>>)((ListItem i) => i.LastModifiedBy), (Func<ISPUser>)(() => listItem.LastModifiedBy), queryOptions);
		base.SetIfRequested<ItemReference>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<ListItem, ItemReference>>)((ListItem i) => i.ParentReference), (Func<ItemReference>)delegate
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			ItemReference val = new ItemReference();
			((VroomObject)val).DynamicProperties.Add("listId", list.Id.ToString());
			((VroomObject)val).DynamicProperties.Add("siteId", site.Id.ToString());
			return val;
		});
		base.HydrateIfRequested<ISPSite, ISPWeb, ISPList, ISPListItem, SharepointIdFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, "sharepointIds", (Func<ISPSite>)(() => site), (Func<ISPWeb>)(() => web), (Func<ISPList>)(() => list), (Func<ISPListItem>)(() => listItem), queryOptions);
	}
}
