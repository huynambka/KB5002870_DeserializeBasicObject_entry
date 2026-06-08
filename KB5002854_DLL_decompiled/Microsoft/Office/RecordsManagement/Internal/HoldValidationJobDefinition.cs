using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Discovery;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Internal;

[Guid("14368862-1534-4EB1-8BED-9DCBE193DF3E")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class HoldValidationJobDefinition : EdiscoverySiteProcessingJobDefinition
{
	internal const string JobName = "HoldValidationJob";

	internal const string CaseWebHoldValidationCompletedTimeFieldName = "CaseWebExchangeHoldValidationCompletedTime";

	private static readonly TimeSpan minWaitTime = TimeSpan.FromDays(2.0);

	private static readonly TimeSpan skipDuration = TimeSpan.FromDays(1.0);

	private static readonly TimeSpan validationWindow = TimeSpan.FromDays(7.0);

	private static readonly TimeSpan exceptionSuppressInterval = TimeSpan.FromDays(14.0);

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.HoldValidationTimerJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.HoldValidationTimerJobDescription);

	public HoldValidationJobDefinition()
	{
	}

	public HoldValidationJobDefinition(SPWebApplication webApp)
		: base("HoldValidationJob", webApp)
	{
	}

	protected override bool ShouldProcessSite(SPSite site)
	{
		if (site == null)
		{
			ULS.SendTraceTag(19399119u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Site is null");
			return false;
		}
		if (site.IsReadLocked)
		{
			ULS.SendTraceTag(19206355u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Site {0} is read locked while the action requires read/write. This site is skipped.", site.ID);
			return false;
		}
		return true;
	}

	protected override bool ShouldProcessWeb(SPWeb web)
	{
		if (string.IsNullOrWhiteSpace(web.WebTemplate) || !web.WebTemplate.Equals("EDISC", StringComparison.InvariantCultureIgnoreCase) || web.Configuration != 1)
		{
			return false;
		}
		DateTime? dateTime = (DateTime?)web.GetProperty((object)"CaseWebExchangeHoldValidationCompletedTime");
		if (dateTime.HasValue && DateTime.UtcNow - dateTime.Value < skipDuration)
		{
			ULS.SendTraceTag(19206356u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Case {0} will not be processed because it is already validated at {1}.", web.ID, dateTime);
			return false;
		}
		return true;
	}

	protected override void ProcessWeb(SPWeb web, SPJobState jobState)
	{
		SPSite site = web.Site;
		Case obj = new Case(web);
		Guid guid = Guid.Empty;
		Guid iD = site.ID;
		Guid iD2 = web.ID;
		if (site.SiteSubscription != null && site.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
		{
			guid = site.SiteSubscription.Id.Id;
		}
		ULS.SendTraceTag(19399120u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Validating holds for Tenant Subscription Id: {0}, eDiscoverySiteId: {1}, Case Id: {2}", guid, iD, iD2);
		DateTime currentTime = DateTime.UtcNow;
		Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
		Dictionary<Guid, string> dictionary2 = new Dictionary<Guid, string>();
		IEnumerable<SourceGroup> sourceGroups = obj.SourceGroups;
		sourceGroups = sourceGroups.Where((SourceGroup hold) => ShouldValidateSourceGroup(hold, currentTime));
		sourceGroups = sourceGroups.OrderBy((SourceGroup hold) => hold.HoldValidationProcessTime);
		int num = 0;
		foreach (SourceGroup item in sourceGroups)
		{
			DateTime dateTime = (DateTime)((SPItem)item.Item)["Modified"];
			try
			{
				List<Guid> invalidSourceIds = new List<Guid>();
				if (IsHoldValid(item, site, out invalidSourceIds))
				{
					item.HoldValidationStatus = HoldValidationStatus.Valid;
					item.HoldValidationSuccessTime = currentTime;
					num++;
				}
				else
				{
					dictionary[item.HoldId] = invalidSourceIds;
					item.HoldValidationStatus = HoldValidationStatus.Invalid;
				}
			}
			catch (Exception ex)
			{
				if (currentTime - (item.HoldValidationSuccessTime ?? dateTime) > exceptionSuppressInterval)
				{
					dictionary2.Add(item.HoldId, ex.ToString());
				}
				item.HoldValidationStatus = HoldValidationStatus.Failed;
			}
			item.HoldValidationProcessTime = currentTime;
			item.Item.SystemUpdate();
		}
		if (dictionary.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<Guid, List<Guid>> item2 in dictionary)
			{
				stringBuilder.Append("HoldId: ").Append(item2.Key).Append(" Mailbox Source Ids:[")
					.Append(string.Join(",", item2.Value.Select((Guid mb) => mb.ToString())))
					.Append("]")
					.AppendLine();
			}
			ULSEvent.eventDlcHoldValidationInconsistentHoldsError_ssss.Send(guid.ToString(), iD.ToString(), iD2.ToString(), stringBuilder.ToString());
		}
		if (dictionary2.Count > 0)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (KeyValuePair<Guid, string> item3 in dictionary2)
			{
				stringBuilder2.Append("HoldId: ").Append(item3.Key).Append(" Exception:[")
					.Append(item3.Value)
					.Append("]")
					.AppendLine();
			}
			ULSEvent.eventDlcHoldValidationFailedError_ssss.Send(guid.ToString(), iD.ToString(), iD2.ToString(), stringBuilder2.ToString());
		}
		uint num2 = 0u;
		if (dictionary2.Count != 0)
		{
			num2 = ((num <= 0) ? TaggingUtilities.ReserveTag(19399124u) : TaggingUtilities.ReserveTag(19399123u));
		}
		else
		{
			num2 = ((num <= 0) ? TaggingUtilities.ReserveTag(19399122u) : TaggingUtilities.ReserveTag(19399121u));
			web.SetProperty((object)"CaseWebExchangeHoldValidationCompletedTime", (object)currentTime);
			web.Update();
		}
		ULS.SendTraceTag(num2, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Hold validation completed for Tenant Subscription Id: {0}, eDiscoverySiteId: {1}, Case Id: {2}. Valid Holds: {3}, Invalid: {4}, Failed: {5}.", guid, iD, iD2, num, dictionary.Count, dictionary2.Count);
	}

	private static bool ShouldValidateSourceGroup(SourceGroup sourceGroup, DateTime currentTime)
	{
		if (!sourceGroup.Preserve)
		{
			return false;
		}
		if (currentTime - (DateTime)((SPItem)sourceGroup.Item)["Modified"] < minWaitTime)
		{
			return false;
		}
		if (!sourceGroup.HoldValidationProcessTime.HasValue || !sourceGroup.HoldValidationStatus.HasValue)
		{
			return true;
		}
		switch (sourceGroup.HoldValidationStatus)
		{
		case HoldValidationStatus.Valid:
		{
			DateTime? holdValidationProcessTime2 = sourceGroup.HoldValidationProcessTime;
			return currentTime - holdValidationProcessTime2 >= validationWindow;
		}
		case HoldValidationStatus.Invalid:
		{
			DateTime? holdValidationProcessTime = sourceGroup.HoldValidationProcessTime;
			return currentTime - holdValidationProcessTime >= skipDuration;
		}
		default:
			return true;
		}
	}

	private bool IsHoldValid(SourceGroup hold, SPSite site, out List<Guid> invalidSourceIds)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		invalidSourceIds = new List<Guid>();
		List<SourceHoldInfo> list = new List<SourceHoldInfo>();
		foreach (SourceHoldInfo item in Utility.GetSourceHoldInfo(hold.ParentCase, hold))
		{
			if (item.Source.IsMailbox)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return true;
		}
		SPServiceContext context = SPServiceContext.GetContext(site);
		SearchServiceApplicationProxy val = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(context);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(19206357u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "No proxy was found for Site {0}, CaseId: {1}, HoldId: {2}", site.ID, hold.ParentCase.Id, hold.HoldId);
			return false;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Source.SetExchangeSettings(context, site.WebApplication, dictionary, shouldTryAllRealm: true);
		if (dictionary.Count == 0)
		{
			ULS.SendTraceTag(19399125u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Exchange properties are empty");
		}
		DiscoverySource[] holdStatus = val.GetHoldStatus(site, "exchange", hold.HoldId, dictionary);
		Dictionary<string, DiscoveryStatus> dictionary2 = new Dictionary<string, DiscoveryStatus>();
		DiscoverySource[] array = holdStatus;
		foreach (DiscoverySource val2 in array)
		{
			DiscoveryStatus result = (DiscoveryStatus)1;
			Enum.TryParse<DiscoveryStatus>(val2.PropertyBag["status"] as string, out result);
			dictionary2[val2.ContainerId] = result;
		}
		bool result2 = true;
		foreach (SourceHoldInfo item2 in list)
		{
			if (!dictionary2.ContainsKey(item2.Source.ContainerId) || dictionary2[item2.Source.ContainerId] != item2.HoldPreservationStatus)
			{
				invalidSourceIds.Add(item2.Source.SourceId);
				result2 = false;
			}
		}
		return result2;
	}
}
