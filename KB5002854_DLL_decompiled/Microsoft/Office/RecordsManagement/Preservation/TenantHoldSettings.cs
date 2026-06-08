using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.RecordsManagement.Preservation;

public class TenantHoldSettings
{
	private const char HOLD_DELIMITER = ';';

	private static readonly Guid NoUseSubscriptionCache = new Guid("330AA622-FB0D-41F2-8900-16F1C066A5D6");

	private static Guid CheckExcludedHoldKillSwitch = new Guid("D6E294D2-C0F5-4A01-8A05-7251FB35ADE0");

	private SPSiteSubscription siteSubscription;

	private List<HoldInfo> holds;

	public static bool NoUseSubscriptionSettingCache()
	{
		return !SPKillSwitch.IsActivated(NoUseSubscriptionCache, "4/11/2017", "Not use SiteSubscription Settings Cache");
	}

	private static bool ShouldCheckExcludedHold()
	{
		return !SPKillSwitch.IsActivated(CheckExcludedHoldKillSwitch, "3/28/2018", "CheckExcludedHold");
	}

	public TenantHoldSettings(SPSiteSubscription siteSubScription)
	{
		if (siteSubScription == null)
		{
			throw new ArgumentNullException("siteSubScription");
		}
		siteSubscription = siteSubScription;
		holds = new List<HoldInfo>();
		Init();
	}

	private void Init()
	{
		string tenantHoldsProperty = GetTenantHoldsProperty();
		if (string.IsNullOrEmpty(tenantHoldsProperty))
		{
			return;
		}
		string[] array = tenantHoldsProperty.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			HoldInfo holdInfo = HoldInfo.Parse(array[i]);
			if (holdInfo != null)
			{
				holdInfo.GracePeriodInDays = HoldInfo.GetGracePeriodInDays(siteSubscription).Days;
				if (!holdInfo.IsHoldReleasePeriodExpired())
				{
					holds.Add(holdInfo);
				}
			}
		}
	}

	internal string GetTenantHoldsProperty()
	{
		SPSiteSubscriptionSettings val = null;
		val = ((!NoUseSubscriptionSettingCache()) ? SPSiteSubscriptionSettings.GetSettings(siteSubscription) : SPSiteSubscriptionSettings.GetSettings(siteSubscription, false));
		string result = default(string);
		if (!val.TryGetProperty("TenantHolds", ref result))
		{
			return string.Empty;
		}
		return result;
	}

	internal void SetTenantHoldsProperty(string property)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
		if (local != null)
		{
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
			properties.SetValue("TenantHolds", property);
			((SPSiteSubscriptionSettingsObject)properties).Update();
			return;
		}
		ULS.SendTraceTag(18494289u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSettingsManager.Local in tenant {0} is null", siteSubscription.Id);
		throw new SPException("SPSiteSubscriptionSettingsManager.Local is null");
	}

	public List<HoldInfo> GetAllHolds()
	{
		return holds;
	}

	internal List<HoldInfo> GetWorkLoadHolds(HoldWorkLoad workLoad)
	{
		return holds.Where((HoldInfo h) => h.WorkLoad == workLoad).ToList();
	}

	internal HoldInfo GetHold(HoldInfo predicate)
	{
		HoldInfo result = null;
		foreach (HoldInfo hold in holds)
		{
			if (hold.Equals(predicate))
			{
				result = hold;
				break;
			}
		}
		return result;
	}

	public void Update()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (HoldInfo hold in holds)
		{
			stringBuilder.Append(hold.ToString());
			stringBuilder.Append(';');
		}
		SetTenantHoldsProperty(stringBuilder.ToString());
	}

	internal HoldStatus AddHold(HoldInfo hold, out string errorMessage)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		HoldStatus result = HoldStatus.Failure;
		errorMessage = string.Empty;
		if (!holds.Contains(hold))
		{
			hold.HoldAddedDate = DateTime.UtcNow;
			hold.HoldUpdatedDate = DateTime.MinValue;
			hold.HoldReleasedDate = DateTime.MaxValue;
			holds.Add(hold);
			hold.Action = (DiscoveryActionType)0;
			result = HoldStatus.Success;
		}
		else
		{
			int num = HoldInfo.FindUnexpiredHold(holds, hold);
			if (num != -1)
			{
				holds[num].HoldAddedDate = DateTime.UtcNow;
				holds[num].HoldUpdatedDate = DateTime.MinValue;
				holds[num].HoldReleasedDate = DateTime.MaxValue;
				holds[num].Action = (DiscoveryActionType)0;
				result = HoldStatus.Success;
				holds[num].Culture = hold.Culture;
				holds[num].ItemHoldPeriod = hold.ItemHoldPeriod;
				holds[num].ItemHoldPeriodType = hold.ItemHoldPeriodType;
				holds[num].ItemHoldPeriodSourceColumn = hold.ItemHoldPeriodSourceColumn;
				holds[num].Origin = HoldOrigin.Policy;
				holds[num].GracePeriodInDays = hold.GracePeriodInDays;
			}
			else
			{
				errorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_AddHoldFailedErrorMsg);
			}
		}
		return result;
	}

	public HoldStatus AddToHold(Guid caseId, Guid holdId, HoldWorkLoad workLoad, CultureInfo culture, int itemHoldPeriod, HoldPeriodType itemHoldPeriodType, HoldPeriodSourceColumn itemHoldPeriodSourceType, out HoldInfo hold, out string errorMessage)
	{
		hold = FillInHoldInfo(caseId, holdId, workLoad, culture, itemHoldPeriod, itemHoldPeriodType, itemHoldPeriodSourceType);
		return AddHold(hold, out errorMessage);
	}

	internal HoldStatus ReleaseHold(HoldInfo hold, out string errorMessage)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		HoldStatus result = HoldStatus.Failure;
		errorMessage = string.Empty;
		HoldInfo hold2 = GetHold(hold);
		if (hold2.GracePeriodInDays != 0)
		{
			if (hold2 != null && !hold2.IsHoldReleased())
			{
				hold2.HoldReleasedDate = DateTime.UtcNow;
				hold.HoldReleasedDate = hold2.HoldReleasedDate;
				hold.Action = (DiscoveryActionType)2;
				result = HoldStatus.Success;
			}
			else
			{
				errorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_ReleaseHoldFailedErrorMsg);
			}
		}
		else if (holds.Remove(hold2))
		{
			hold.Action = (DiscoveryActionType)2;
			result = HoldStatus.Success;
		}
		else
		{
			errorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_ReleaseHoldFailedErrorMsg);
		}
		return result;
	}

	public HoldStatus ReleaseFromHold(Guid caseId, Guid holdId, HoldWorkLoad workLoad, out string errorMessage)
	{
		HoldInfo hold = FillInHoldInfo(caseId, holdId, workLoad, null, 0, HoldPeriodType.Day, HoldPeriodSourceColumn.Created);
		return ReleaseHold(hold, out errorMessage);
	}

	internal HoldStatus UpdateHold(HoldInfo hold, out string errorMessage)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		HoldStatus result = HoldStatus.Failure;
		errorMessage = string.Empty;
		HoldInfo hold2 = GetHold(hold);
		if (hold2 != null && !hold2.IsHoldReleased())
		{
			hold2.Query = hold.Query;
			hold2.Culture = hold.Culture;
			hold2.ItemHoldPeriod = hold.ItemHoldPeriod;
			hold2.ItemHoldPeriodType = hold.ItemHoldPeriodType;
			hold2.ItemHoldPeriodSourceColumn = hold.ItemHoldPeriodSourceColumn;
			hold2.HoldUpdatedDate = DateTime.UtcNow;
			hold2.Action = (DiscoveryActionType)1;
			hold.CaseId = hold2.CaseId;
			hold.HoldUpdatedDate = hold2.HoldUpdatedDate;
			hold.HoldReleasedDate = hold2.HoldReleasedDate;
			result = HoldStatus.Success;
		}
		else
		{
			errorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_UpdateHoldFailedErrorMsg);
		}
		return result;
	}

	public HoldStatus UpdateHold(Guid caseId, Guid holdId, HoldWorkLoad workLoad, CultureInfo culture, out HoldInfo hold, out string errorMessage)
	{
		return UpdateHold(caseId, holdId, workLoad, culture, 0, HoldPeriodType.Day, HoldPeriodSourceColumn.Created, out hold, out errorMessage);
	}

	public HoldStatus UpdateHold(Guid caseId, Guid holdId, HoldWorkLoad workLoad, CultureInfo culture, int itemHoldPeriod, HoldPeriodType itemHoldPeriodType, HoldPeriodSourceColumn itemHoldPeriodSourceType, out HoldInfo hold, out string errorMessage)
	{
		hold = FillInHoldInfo(caseId, holdId, workLoad, culture, itemHoldPeriod, itemHoldPeriodType, itemHoldPeriodSourceType);
		return UpdateHold(hold, out errorMessage);
	}

	internal bool IsOnHold(SPListItem listItem, DateTime createdDate, DateTime modifiedDate, out List<HoldInfo> applicableHolds, out DateTime lastHoldAddedDate)
	{
		bool result = false;
		lastHoldAddedDate = DateTime.MinValue;
		applicableHolds = new List<HoldInfo>();
		if (listItem != null)
		{
			SPSite site = listItem.Web.Site;
			SPWeb web = listItem.Web;
			if (HasHold(site, out var list))
			{
				HoldSettings holdSettings = null;
				List<HoldInfo> siteExcludedHolds = null;
				if (ShouldCheckExcludedHold())
				{
					holdSettings = PreservationUtility.GetHoldSettingsWithElevated(site);
					siteExcludedHolds = holdSettings.GetExcludedHolds();
				}
				foreach (HoldInfo item in list)
				{
					if (ShouldCheckExcludedHold() && ShouldExclude(item, siteExcludedHolds, web))
					{
						continue;
					}
					bool flag = false;
					if (item.ItemHoldPeriod > 0)
					{
						switch (item.ItemHoldPeriodSourceColumn)
						{
						case HoldPeriodSourceColumn.Created:
							flag = createdDate > item.TimeBasedHoldDate;
							break;
						case HoldPeriodSourceColumn.Modified:
							flag = modifiedDate > item.TimeBasedHoldDate;
							break;
						}
					}
					else if (item.ItemHoldPeriod == 0)
					{
						flag = true;
					}
					if (flag)
					{
						result = true;
						applicableHolds.Add(item);
					}
				}
			}
		}
		if (applicableHolds.Count > 0)
		{
			lastHoldAddedDate = applicableHolds.Max((HoldInfo h) => h.HoldAddedDate);
		}
		return result;
	}

	internal bool ShouldExclude(HoldInfo workLoadHold, List<HoldInfo> siteExcludedHolds, SPWeb web)
	{
		if (siteExcludedHolds == null || siteExcludedHolds.Count == 0)
		{
			return false;
		}
		string webRelativeUrl = web.ServerRelativeUrl;
		if (!webRelativeUrl.EndsWith("/", StringComparison.Ordinal))
		{
			webRelativeUrl += '/';
		}
		return siteExcludedHolds.Any((HoldInfo h) => h.HoldId == workLoadHold.HoldId && webRelativeUrl.StartsWith(h.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase));
	}

	internal bool IsOnHold(SPListItem listItem, DateTime createdDate, DateTime modifiedDate, out DateTime lastHoldAddedDate)
	{
		List<HoldInfo> applicableHolds = new List<HoldInfo>();
		return IsOnHold(listItem, createdDate, modifiedDate, out applicableHolds, out lastHoldAddedDate);
	}

	internal bool IsOnHold(SPListItem listItem, DateTime createdDate, DateTime modifiedDate)
	{
		DateTime lastHoldAddedDate = DateTime.MaxValue;
		return IsOnHold(listItem, createdDate, modifiedDate, out lastHoldAddedDate);
	}

	internal bool IsOnHold(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		DateTime lastHoldAddedDate = DateTime.MaxValue;
		DateTime createdDate = PreservationUtility.GetCreatedDate(listItem);
		DateTime modifiedDate = PreservationUtility.GetModifiedDate(listItem);
		return IsOnHold(listItem, createdDate, modifiedDate, out lastHoldAddedDate);
	}

	internal bool HasHold(SPSite site, out IList<HoldInfo> holds)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		holds = new List<HoldInfo>();
		string siteTemplate = SPComplianceUtility.GetTemplatePrefix(site);
		bool result = false;
		if (!SPComplianceConstants.ExcludedSiteTemplates.Exists((string template) => string.Compare(template, siteTemplate, StringComparison.CurrentCultureIgnoreCase) == 0))
		{
			HoldWorkLoad holdWorkLoad = HoldWorkLoad.SPO;
			holdWorkLoad = ((siteTemplate == SPComplianceConstants.MySiteTemplate) ? HoldWorkLoad.OD4B : ((!(siteTemplate == SPComplianceConstants.GroupSiteTemplate)) ? HoldWorkLoad.SPO : HoldWorkLoad.ModernGroup));
			holds = GetWorkLoadHolds(holdWorkLoad);
			result = holds.Count > 0;
		}
		return result;
	}

	internal bool HasHold(SPSite site)
	{
		IList<HoldInfo> list;
		return HasHold(site, out list);
	}

	private HoldInfo FillInHoldInfo(Guid caseId, Guid holdId, HoldWorkLoad workLoad, CultureInfo culture, int itemHoldPeriod, HoldPeriodType itemHoldPeriodType, HoldPeriodSourceColumn itemHoldPeriodSourceType)
	{
		HoldInfo holdInfo = new HoldInfo();
		holdInfo.CaseId = caseId;
		holdInfo.HoldId = holdId;
		holdInfo.Culture = culture;
		holdInfo.ServerRelativeUrl = string.Empty;
		holdInfo.ItemHoldPeriod = itemHoldPeriod;
		holdInfo.ItemHoldPeriodType = itemHoldPeriodType;
		holdInfo.ItemHoldPeriodSourceColumn = itemHoldPeriodSourceType;
		holdInfo.WorkLoad = workLoad;
		holdInfo.Origin = HoldOrigin.Policy;
		holdInfo.GracePeriodInDays = HoldInfo.GetGracePeriodInDays(siteSubscription).Days;
		return holdInfo;
	}

	internal static void EnsureTenantHoldEventReceivers(SPSite site)
	{
		EnsureTenantHoldEventReceivers(site, forTags: false, force: false);
	}

	internal static void EnsureTenantHoldEventReceivers(SPSite site, bool forTags, bool force)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		bool flag = false;
		SPEventReceiverDefinitionCollection eventReceivers = site.EventReceivers;
		if (!force)
		{
			foreach (SPEventReceiverDefinition item in (SPBaseCollection)eventReceivers)
			{
				SPEventReceiverDefinition val = item;
				if (val.Name == "TenantHoldSiteEventReceiver")
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag || force)
		{
			if (forTags)
			{
				CommonUtility.AddEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", typeof(TenantHoldSiteEventReceiver), (SPEventReceiverType)3, 999);
				return;
			}
			CommonUtility.AddEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", typeof(TenantHoldSiteEventReceiver), (SPEventReceiverType)1, 999);
			CommonUtility.AddEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", typeof(TenantHoldSiteEventReceiver), (SPEventReceiverType)3, 999);
			CommonUtility.AddEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", typeof(TenantHoldSiteEventReceiver), (SPEventReceiverType)2, 999);
			CommonUtility.AddEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", typeof(TenantHoldSiteEventReceiver), (SPEventReceiverType)11, 999);
			CommonUtility.AddEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", typeof(TenantHoldSiteEventReceiver), (SPEventReceiverType)8, 999);
			CommonUtility.AddEventHandler(eventReceivers, "TenantHoldListEventReceiver", typeof(TenantHoldListEventReceiver), (SPEventReceiverType)105, 999);
			CommonUtility.AddEventHandler(eventReceivers, "TenantHoldWebEventReceiver", typeof(TenantHoldWebEventReceiver), (SPEventReceiverType)202, 999);
			CommonUtility.AddEventHandler(eventReceivers, "TenantHoldWebEventReceiver", typeof(TenantHoldWebEventReceiver), (SPEventReceiverType)203, 999);
			CommonUtility.AddEventHandler(eventReceivers, "TenantHoldWebEventReceiver", typeof(TenantHoldWebEventReceiver), (SPEventReceiverType)201, 999);
		}
	}

	internal static void UnregisterTenantHoldEventReceivers(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPEventReceiverDefinitionCollection eventReceivers = site.EventReceivers;
		CommonUtility.RemoveEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", (SPEventReceiverType)1);
		CommonUtility.RemoveEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", (SPEventReceiverType)3);
		CommonUtility.RemoveEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", (SPEventReceiverType)2);
		CommonUtility.RemoveEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", (SPEventReceiverType)11);
		CommonUtility.RemoveEventHandler(eventReceivers, "TenantHoldSiteEventReceiver", (SPEventReceiverType)8);
		CommonUtility.RemoveEventHandler(eventReceivers, "TenantHoldListEventReceiver", (SPEventReceiverType)105);
		CommonUtility.RemoveEventHandler(eventReceivers, "TenantHoldWebEventReceiver", (SPEventReceiverType)202);
		CommonUtility.RemoveEventHandler(eventReceivers, "TenantHoldWebEventReceiver", (SPEventReceiverType)203);
		CommonUtility.RemoveEventHandler(eventReceivers, "TenantHoldWebEventReceiver", (SPEventReceiverType)201);
	}
}
