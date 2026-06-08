using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class ContentDatabaseHelpers
{
	private enum ContentDatabaseMappingPromise
	{
		None,
		ServiceDatabaseOnly,
		LocalOnly,
		LocalOrServiceDatabase
	}

	private const string PromisePropertyBagKey = "TaxonomyDatabaseExtensionMappingPromise";

	public static List<Guid> GetMappedDatabasesForAllPartitionsInDatabase(SPContentDatabase contentDatabase, MetadataWebServiceApplicationProxy proxy)
	{
		CommonUtilities.ConfirmNotNull(contentDatabase, "contentDatabase");
		CommonUtilities.ConfirmNotNull(proxy, "proxy");
		ContentDatabaseMappingPromise contentDatabaseMappingPromise = ((!proxy.GetIsServiceDataMapEnabled()) ? ContentDatabaseMappingPromise.ServiceDatabaseOnly : GetContentDatabaseMappingPromise(contentDatabase));
		Guid[] array = null;
		switch (contentDatabaseMappingPromise)
		{
		case ContentDatabaseMappingPromise.ServiceDatabaseOnly:
			array = new Guid[1] { Guid.Empty };
			break;
		case ContentDatabaseMappingPromise.LocalOnly:
			array = new Guid[1] { ((SPPersistedObject)contentDatabase).Id };
			break;
		case ContentDatabaseMappingPromise.LocalOrServiceDatabase:
			array = new Guid[2]
			{
				Guid.Empty,
				((SPPersistedObject)contentDatabase).Id
			};
			break;
		}
		if (array != null)
		{
			ULS.SendTraceTag(7173764u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "GetMappedDatabasesForAllPartitionsInDatabase used promise {0} for database {1}", contentDatabaseMappingPromise, ((SPPersistedObject)contentDatabase).Id);
			return array.ToList();
		}
		ULS.SendTraceTag(7173765u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "GetMappedDatabasesForAllPartitionsInDatabase will use the default algorithm for database {0}", ((SPPersistedObject)contentDatabase).Id);
		List<Guid> list = (from SPSiteSubscription x in (IEnumerable)contentDatabase.SiteSubscriptions
			select x.Id.Id).ToList();
		if (list.Count > 20)
		{
			ULS.SendTraceTag(7173766u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "GetMappedDatabasesForAllPartitionsInDatabase: Perf problem!  Content database {0} has {1} site subscriptions but is not using the \"{2}\" option", ((SPPersistedObject)contentDatabase).Id, ((SPBaseCollection)contentDatabase.SiteSubscriptions).Count, "TaxonomyDatabaseExtensionMappingPromise");
		}
		List<Guid?> mappedDatabasesForPartitions = proxy.GetMappedDatabasesForPartitions(list);
		HashSet<Guid> hashSet = new HashSet<Guid>();
		for (int num = 0; num < list.Count; num = checked(num + 1))
		{
			Guid guid = list[num];
			Guid? guid2 = mappedDatabasesForPartitions[num];
			if (!guid2.HasValue)
			{
				ULS.SendTraceTag(7173767u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "GetMappedDatabasesForAllPartitionsInDatabase: Lookup failed for site subscription {0}", guid);
			}
			else
			{
				hashSet.Add(guid2.Value);
			}
		}
		List<Guid> list2 = new List<Guid>(hashSet);
		list2.Sort();
		ULS.SendTraceTag(7173768u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "GetMappedDatabasesForAllPartitionsInDatabase looked up {0} site subscriptions from database {1} and returned {2} results", list.Count, ((SPPersistedObject)contentDatabase).Id, list2.Count);
		return list2;
	}

	private static ContentDatabaseMappingPromise GetContentDatabaseMappingPromise(SPContentDatabase contentDatabase)
	{
		string text = ((SPPersistedObject)contentDatabase).Properties["TaxonomyDatabaseExtensionMappingPromise"] as string;
		if (string.IsNullOrWhiteSpace(text))
		{
			return ContentDatabaseMappingPromise.None;
		}
		if (!Enum.TryParse<ContentDatabaseMappingPromise>(text.Trim(), ignoreCase: true, out var result))
		{
			ULS.SendTraceTag(7173769u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "GetContentDatabaseMappingPromise:  Invalid value \"{0}\" for {1} property on content database {2}", text, "TaxonomyDatabaseExtensionMappingPromise", ((SPPersistedObject)contentDatabase).Id);
			return ContentDatabaseMappingPromise.None;
		}
		return result;
	}
}
