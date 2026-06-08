using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Security.Principal;
using Microsoft.Ceres.Diagnostics;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

public class UnifiedGroupsPreInserter : ISecurityTrimmerPre
{
	private class MembershipCachesLock
	{
	}

	private Guid siteSubscriptionId;

	private IList<Guid?> unifiedGroupIds;

	private SearchServiceApplication searchApplication;

	private readonly Stopwatch cacheStopWatch = Stopwatch.StartNew();

	private static object membershipCachesLock = new MembershipCachesLock();

	private static readonly IDictionary<Guid, TimedMemoryCache<string, List<Guid>>> membershipCaches = new Dictionary<Guid, TimedMemoryCache<string, List<Guid>>>();

	public UnifiedGroupsPreInserter(Guid siteSubscriptionId, IList<Guid?> unifiedGroupIds)
	{
		this.siteSubscriptionId = siteSubscriptionId;
		this.unifiedGroupIds = unifiedGroupIds;
	}

	public void Initialize(NameValueCollection staticProperties, SearchServiceApplication searchApplication)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(5280853u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "UnifiedGroupsPreInserter: Initialize, SSA={0}", new object[1] { ((SPPersistedObject)searchApplication).Id });
			string[] allKeys = staticProperties.AllKeys;
			foreach (string text in allKeys)
			{
				string text2 = staticProperties[text];
				if (text2 == null)
				{
					text2 = "(null)";
				}
				ULS.SendTraceTag(5280854u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "UnifiedGroupsPreInserter: Initialize, static property: {0}={1}", new object[2] { text, text2 });
			}
		}
		this.searchApplication = searchApplication;
	}

	public IEnumerable<Tuple<Claim, bool>> AddAccess(IDictionary<string, object> sessionProperties, IIdentity userIdentity)
	{
		string name = userIdentity.Name;
		IList<Tuple<Claim, bool>> list = null;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(5280855u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "UnifiedGroupsPreInserter: AddAccess, UserIdentity={0}", new object[1] { userIdentity });
			foreach (KeyValuePair<string, object> sessionProperty in sessionProperties)
			{
				ULS.SendTraceTag(5280856u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "UnifiedGroupsPreInserter: AddAccess, session property: {0}={1}", new object[2] { sessionProperty.Key, sessionProperty.Value });
			}
		}
		if (unifiedGroupIds == null)
		{
			list = new List<Tuple<Claim, bool>>();
		}
		else
		{
			list = new List<Tuple<Claim, bool>>(unifiedGroupIds.Count);
			foreach (Guid? unifiedGroupId in unifiedGroupIds)
			{
				list.Add(new Tuple<Claim, bool>(DirectoryAccess.ModernGroupClaim(unifiedGroupId ?? Guid.Empty), item2: false));
			}
		}
		ULS.SendTraceTag(5595731u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "UnifiedGroupsPreInserter: Get groups for user <name>{0}</name>: {1} groups from query property", new object[2]
		{
			name ?? "(null)",
			list.Count
		});
		return list;
	}
}
