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

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPList, Drive>))]
[SingletonLifetime]
internal class DriveHydrator : ModelHydratorBase<Drive>, IModelHydrator<ISPList, Drive>
{
	private readonly ISelma selma;

	public DriveHydrator(ISelma selma, IEdmModelFactory edmModelFactory)
		: base(selma, edmModelFactory)
	{
		this.selma = selma;
	}

	public bool CanHydrateFrom(ISPList list)
	{
		return list != null;
	}

	public void Hydrate(Drive drive, ISPList list, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)drive, "drive");
		ObjectExtensions.ThrowIfArgumentNull((object)list, "list");
		ICollection<SelectedProperty> requestedProperties = base.GetRequestedProperties(queryOptions);
		ISPSite site = list.Web.Site;
		base.SetIfRequested<DateTimeOffset?>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, DateTimeOffset?>>)((Drive d) => d.CreatedDateTime), (Func<DateTimeOffset?>)(() => list.Created));
		base.SetIfRequested<string>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, string>>)((Drive d) => d.Description), (Func<string>)(() => list.Description));
		base.SetIfRequested<string>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, string>>)((Drive d) => d.DriveType), (Func<string>)(() => GenerateType(list)));
		base.SetIfRequested<DateTimeOffset?>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, DateTimeOffset?>>)((Drive d) => d.LastModifiedDateTime), (Func<DateTimeOffset?>)(() => list.Modified));
		base.SetIfRequested<string>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, string>>)((Drive d) => d.Name), (Func<string>)(() => GenerateName(site, list)));
		base.SetIfRequested<string>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, string>>)((Drive d) => d.WebUrl), (Func<string>)(() => list.Url));
		base.HydrateIfRequested<ISPUser, IdentitySet>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, IdentitySet>>)((Drive d) => d.CreatedBy), (Func<ISPUser>)(() => list.Creator), queryOptions);
		base.HydrateIfRequested<ISPUser, IdentitySet>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, IdentitySet>>)((Drive d) => d.LastModifiedBy), (Func<ISPUser>)(() => list.Modifier), queryOptions);
		base.HydrateIfRequested<ISPUser, IdentitySet>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, IdentitySet>>)((Drive d) => d.Owner), (Func<ISPUser>)(() => site.Owner), queryOptions);
		base.HydrateIfRequested<ISPList, QuotaFacet>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, QuotaFacet>>)((Drive d) => d.Quota), (Func<ISPList>)(() => list), queryOptions);
		base.HydrateIfRequested<ISPList, SystemFacet>(drive, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Drive, SystemFacet>>)((Drive d) => d.System), (Func<ISPList>)(() => list), queryOptions);
		base.HydrateIfRequested<ISPSite, ISPWeb, ISPList, SharepointIdFacet>(drive, (IEnumerable<SelectedProperty>)requestedProperties, "sharepointIds", (Func<ISPSite>)(() => site), (Func<ISPWeb>)(() => list.Web), (Func<ISPList>)(() => list), queryOptions);
	}

	internal static string GenerateType(ISPList list)
	{
		string result = "documentLibrary";
		if (list.Web.WebTemplateId == 21)
		{
			result = "business";
		}
		return result;
	}

	private static string GenerateName(ISPSite site, ISPList list)
	{
		string result = list.PeekTitle;
		if (list.IsPersonalSite)
		{
			result = "OneDrive";
			string siteSubscriptionName = site.SiteSubscriptionName;
			if (!string.IsNullOrEmpty(siteSubscriptionName))
			{
				result = "OneDrive - " + siteSubscriptionName;
			}
		}
		return result;
	}
}
