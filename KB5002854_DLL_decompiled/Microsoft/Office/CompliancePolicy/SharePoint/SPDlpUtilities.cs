using System;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.ComplianceTask;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public sealed class SPDlpUtilities
{
	private static readonly Guid AccessScopeCacheKillSwitch = new Guid("5a5fd5f8-094b-4a22-8aab-da744a2a87b1");

	internal static bool HasPendingInvitations(SPListItem item)
	{
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Expected O, but got Unknown
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected O, but got Unknown
		SPWeb web = item.Web;
		SPList val = default(SPList);
		if (SPAccessRequestsUtility.TryGetAccessRequestList(web.FirstUniqueAncestorWeb, ref val))
		{
			if (!SPKillSwitch.IsActivated(AccessScopeCacheKillSwitch, "7/20/2017", "Use cache for access scope v2"))
			{
				SPMonitoredScope val2 = new SPMonitoredScope("SPPolicyStoreProxy:HasPendingInvitations with cache");
				try
				{
					SPMonitoredScope val3 = new SPMonitoredScope("SPPolicyStoreProxy:HasPendingInvitations with cache for SPItem");
					try
					{
						string key = ("SPItem_" + ((SPItem)item).ID).GetHashCode().ToString("X");
						object obj = DlpPeriodicPolicyTask.AccessScopeCache.Get(key);
						if (obj == null)
						{
							obj = SPAccessRequestsUtility.DoesItemHavePendingInvitations(val, item);
							DlpPeriodicPolicyTask.AccessScopeCache.Add(key, obj, DateTimeOffset.UtcNow.AddMinutes(DlpPeriodicPolicyTask.AccessScopeCacheDurationInMinutes));
							ULS.SendTraceTag(23949529u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Add hasPendingInvitations flag to cache for SPListItem:[{0}] for {1}.", web.Site.ID, LogListItem(item));
						}
						if (obj != null && (bool)obj)
						{
							ULS.SendTraceTag(23949530u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Found at least one pending invitation on in cache for SPListItem:[{0}] for {1}.", web.Site.ID, LogListItem(item));
							return true;
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					SPMonitoredScope val4 = new SPMonitoredScope("SPPolicyStoreProxy:HasPendingInvitations with cache for ParentList");
					try
					{
						string key2 = ("SPList_" + item.ParentList.ID).GetHashCode().ToString("X");
						object obj2 = DlpPeriodicPolicyTask.AccessScopeCache.Get(key2);
						if (obj2 == null)
						{
							obj2 = SPAccessRequestsUtility.DoesListHavePendingInvitations(val, item.ParentList);
							DlpPeriodicPolicyTask.AccessScopeCache.Add(key2, obj2, DateTimeOffset.UtcNow.AddMinutes(DlpPeriodicPolicyTask.AccessScopeCacheDurationInMinutes));
							ULS.SendTraceTag(23949531u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Add hasPendingInvitations flag in cache for the paraent list of SPListItem:[{0}] for {1}.", web.Site.ID, LogListItem(item));
						}
						if (obj2 != null && (bool)obj2)
						{
							ULS.SendTraceTag(23949532u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Found at least one pending invitation in cache on the paraent list of SPListItem:[{0}] for {1}.", web.Site.ID, LogListItem(item));
							return true;
						}
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
					SPMonitoredScope val5 = new SPMonitoredScope("SPPolicyStoreProxy:HasPendingInvitations with cache for root SPWeb");
					try
					{
						string key3 = ("SPWeb_" + web.FirstUniqueAncestorWeb.ID).GetHashCode().ToString("X");
						object obj3 = DlpPeriodicPolicyTask.AccessScopeCache.Get(key3);
						if (obj3 == null)
						{
							obj3 = SPAccessRequestsUtility.DoesWebHavePendingInvitations(val, web.FirstUniqueAncestorWeb);
							DlpPeriodicPolicyTask.AccessScopeCache.Add(key3, obj3, DateTimeOffset.UtcNow.AddMinutes(DlpPeriodicPolicyTask.AccessScopeCacheDurationInMinutes));
							ULS.SendTraceTag(23949533u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Add hasPendingInvitations flag to cache for the first unique ancestor web of SPListItem:[{0}] for {1}.", web.Site.ID, LogListItem(item));
						}
						if (obj3 != null && (bool)obj3)
						{
							ULS.SendTraceTag(23949534u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Found at least one pending invitation in cache on the first unique ancestor web of SPListItem:[{0}] for {1}.", web.Site.ID, LogListItem(item));
							return true;
						}
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			else
			{
				SPMonitoredScope val6 = new SPMonitoredScope("SPPolicyStoreProxy:HasPendingInvitations Without Cache");
				try
				{
					SPMonitoredScope val7 = new SPMonitoredScope("SPPolicyStoreProxy:HasPendingInvitations for SPItem");
					try
					{
						if (SPAccessRequestsUtility.DoesItemHavePendingInvitations(val, item))
						{
							ULS.SendTraceTag(22123104u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Found at least one pending invitation on SPListItem:[{0}] for {1}.", web.Site.ID, LogListItem(item));
							return true;
						}
					}
					finally
					{
						((IDisposable)val7)?.Dispose();
					}
					SPMonitoredScope val8 = new SPMonitoredScope("SPPolicyStoreProxy:HasPendingInvitations for ParentList");
					try
					{
						if (SPAccessRequestsUtility.DoesListHavePendingInvitations(val, item.ParentList))
						{
							ULS.SendTraceTag(22123105u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Found at least one pending invitation on the paraent list of SPListItem:[{0}] for {1}.", web.Site.ID, LogListItem(item));
							return true;
						}
					}
					finally
					{
						((IDisposable)val8)?.Dispose();
					}
					SPMonitoredScope val9 = new SPMonitoredScope("SPPolicyStoreProxy:HasPendingInvitations for root SPWeb");
					try
					{
						if (SPAccessRequestsUtility.DoesWebHavePendingInvitations(val, web.FirstUniqueAncestorWeb))
						{
							ULS.SendTraceTag(22123106u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Found at least one pending invitation on the first unique ancestor web of SPListItem:[{0}] for {1}.", web.Site.ID, LogListItem(item));
							return true;
						}
					}
					finally
					{
						((IDisposable)val9)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val6)?.Dispose();
				}
			}
		}
		return false;
	}

	internal static string LogListItem(SPListItem item)
	{
		string result = string.Empty;
		if (item != null)
		{
			result = string.Format(CultureInfo.InvariantCulture, "SPListItem[UID:{0},URL:{1}", new object[2] { item.UniqueId, item.Url });
		}
		return result;
	}
}
