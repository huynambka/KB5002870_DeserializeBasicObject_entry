using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class UpdateExpireDate : SPItemEventReceiver
{
	private bool cancelFurtherProcessing;

	private bool dirtyCachedFormula;

	public override void ItemAdded(SPItemEventProperties properties)
	{
		OnEvent(properties, delegate(SPListItem spListItem)
		{
			spListItem.Properties.Remove(Expiration.ItemRetentionFormulaProperty);
			dirtyCachedFormula = spListItem.Properties.Contains("_dlc_ItemStageId");
			SPList parentList = spListItem.ParentList;
			if (!ListPolicySettings.CanItemsOfThisContentTypeExpire(spListItem.ContentType) && parentList != null)
			{
				ListPolicySettings listPolicySettings = new ListPolicySettings(parentList);
				cancelFurtherProcessing = listPolicySettings.ListPolicySystemSetting;
			}
		}, null);
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		OnEvent(properties, delegate(SPListItem spListItem)
		{
			SPItemEventDataCollection beforeProperties = properties.BeforeProperties;
			SPItemEventDataCollection afterProperties = properties.AfterProperties;
			SPList parentList = spListItem.ParentList;
			if (!ListPolicySettings.CanItemsOfThisContentTypeExpire(spListItem.ContentType) && parentList != null)
			{
				ListPolicySettings listPolicySettings = new ListPolicySettings(parentList);
				cancelFurtherProcessing = listPolicySettings.ListPolicySystemSetting;
			}
			else if (spListItem.Properties.ContainsKey(Expiration.ItemRetentionFormulaProperty) && beforeProperties != null && afterProperties != null)
			{
				dirtyCachedFormula = (string)beforeProperties["ContentTypeId"] != (string)afterProperties["ContentTypeId"];
			}
		}, null);
	}

	public override void ItemFileMoved(SPItemEventProperties properties)
	{
		OnEvent(properties, delegate(SPListItem spListItem)
		{
			SPList parentList = spListItem.ParentList;
			string beforeUrl = properties.BeforeUrl;
			string afterUrl = properties.AfterUrl;
			string fileName = Path.GetFileName(afterUrl);
			string fileName2 = Path.GetFileName(beforeUrl);
			bool flag = !string.IsNullOrEmpty(fileName2) && !string.IsNullOrEmpty(fileName) && string.Compare(fileName2, fileName, StringComparison.OrdinalIgnoreCase) != 0;
			if (!ListPolicySettings.CanItemsOfThisContentTypeExpire(spListItem.ContentType) && parentList != null)
			{
				ListPolicySettings listPolicySettings = new ListPolicySettings(parentList);
				if (flag)
				{
					beforeUrl = CommonUtilities.ConcatUrls(spListItem.Web.ServerRelativeUrl, beforeUrl);
					listPolicySettings.HandleFolderRename(beforeUrl, fileName2, fileName, bUpdate: true);
				}
				cancelFurtherProcessing = listPolicySettings.ListPolicySystemSetting;
			}
			else if (spListItem.Properties.ContainsKey(Expiration.ItemRetentionFormulaProperty))
			{
				string directoryName = Path.GetDirectoryName(beforeUrl);
				string directoryName2 = Path.GetDirectoryName(afterUrl);
				bool flag2 = string.Compare(directoryName, directoryName2, StringComparison.OrdinalIgnoreCase) != 0;
				dirtyCachedFormula = flag2;
				cancelFurtherProcessing = !flag2;
			}
		}, null);
	}

	public override void ItemCheckedIn(SPItemEventProperties properties)
	{
		OnEvent(properties, delegate(SPListItem spListItem)
		{
			SPList parentList = spListItem.ParentList;
			if (!ListPolicySettings.CanItemsOfThisContentTypeExpire(spListItem.ContentType) && parentList != null)
			{
				ListPolicySettings listPolicySettings = new ListPolicySettings(parentList);
				cancelFurtherProcessing = listPolicySettings.ListPolicySystemSetting;
			}
			else
			{
				dirtyCachedFormula = true;
			}
		}, null);
	}

	public override void ItemUncheckedOut(SPItemEventProperties properties)
	{
		OnEvent(properties);
	}

	private void OnEvent(SPItemEventProperties properties)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Retention Policy Calculation", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(100) });
		try
		{
			SPSqlQueryCounter monitor = val.GetMonitor<SPSqlQueryCounter>();
			OnEvent(properties, null, null);
			ULS.SendTraceTag(1647589485u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Retention Policy Calculation EventReceiver: {0}", monitor.RenderValueForWeb());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void OnEvent(SPItemEventProperties properties, Action<SPListItem> preAction, Action<SPListItem> postAction)
	{
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("UpdateExpireDate.OnEvent", 1000u, 10, 1);
		EventReceiverUtility.RunAndHandleVersionConflictsEx(monitoredScopeWrapper, disableEventFiring: true, properties, delegate(SPListItem spListItem)
		{
			if (spListItem == null)
			{
				ULS.SendTraceTag(1667971120u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Retention Policy Calculation EventReceiver receives null ListItem: id {0}", properties.ListItemId);
			}
			else
			{
				dirtyCachedFormula = false;
				cancelFurtherProcessing = false;
				if (preAction != null)
				{
					preAction(spListItem);
				}
				if (!cancelFurtherProcessing)
				{
					if (spListItem.Properties.ContainsKey(Expiration.ItemRetentionFormulaProperty) && !dirtyCachedFormula)
					{
						DateTime? expireDate = null;
						string text = (string)spListItem.Properties[Expiration.ItemRetentionFormulaProperty];
						if (!string.IsNullOrEmpty(text))
						{
							expireDate = Expiration.GetExpirationDateForItem(spListItem, text, bCachedFormula: true, out var _, out var _);
						}
						Expiration.SetExpirationDateForItem(spListItem, expireDate, bUpdate: true, bUpdateCanFail: true);
						ULS.SendTraceTag(892614769u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "item {0} was updated with the expiration date of {1}", spListItem.Url, (!expireDate.HasValue) ? string.Empty : expireDate.ToString());
					}
					else
					{
						SPSite site = spListItem.Web.Site;
						string retentionSourceId = string.Empty;
						RetentionScheduleSource retnSrc = RetentionScheduleSource.None;
						string retentionPolicyForItem = Expiration.GetRetentionPolicyForItem(site, spListItem, useCachedSettings: true, out retnSrc, out retentionSourceId);
						if (dirtyCachedFormula)
						{
							object obj = spListItem.Properties["_dlc_ItemStageId"];
							if (obj != null && !string.IsNullOrEmpty(obj.ToString()))
							{
								Expiration.ClearRetentionInformationOnItemIfStale(spListItem, retentionSourceId);
							}
						}
						Expiration.ApplyRetentionPolicy(site, retentionPolicyForItem, retentionSourceId, spListItem, bUpdate: true);
					}
					if (postAction != null)
					{
						postAction(spListItem);
					}
				}
			}
		});
	}
}
