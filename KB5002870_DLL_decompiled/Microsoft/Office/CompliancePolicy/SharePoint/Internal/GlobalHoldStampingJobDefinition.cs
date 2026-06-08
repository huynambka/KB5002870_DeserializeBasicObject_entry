using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("59381225-51A1-45D0-81DD-40C9CC99BFFF")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class GlobalHoldStampingJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string JobName = "GlobalHoldStampingJob";

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.GlobalHoldStampingJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.GlobalHoldStampingJobDescription);

	public GlobalHoldStampingJobDefinition()
	{
	}

	public GlobalHoldStampingJobDefinition(SPWebApplication webApp)
		: base("GlobalHoldStampingJob", webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(19768405u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[GlobalHoldStampingJob] Stamping hold job has started.");
		if (!SPComplianceUtility.IsIPGlobalHoldStampingJobFlightEnabled())
		{
			ULS.SendTraceTag(19768406u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[GlobalHoldStampingJob] Skip running stamping hold job because the flight is not enabled.");
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase))
		{
			ULS.SendTraceTag(19768407u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[GlobalHoldStampingJob] SPContentDatabase [Id={0}, Name={1}, Status={2}, IsReadonly={3}] cannot be processed. Skip.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status, ((SPDatabase)contentDatabase).IsReadOnly);
		}
		else
		{
			IEnumerable<SPSiteInfo> policySites = SPComplianceUtility.GetPolicySites(contentDatabase);
			SPComplianceUtility.ProcessPolicySites(policySites, "StampingHoldJob", StampingHolds);
			ULS.SendTraceTag(19768408u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[GlobalHoldStampingJob] Global hold stamping job has finished. Time Spent: {0}.", DateTime.UtcNow.Subtract(utcNow).ToString());
		}
	}

	internal void StampingHolds(SPSite policySite)
	{
		//IL_00b4: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (!SPGlobal.IsSPO)
		{
			return;
		}
		SPSiteSubscription siteSubscription = policySite.SiteSubscription;
		ULS.SendTraceTag(19768409u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Starting stamping hold event receivers on tenant: {0}, policy center: {1} ", siteSubscription.Id.Id, policySite.Url);
		TenantHoldSettings tenantHoldSettings = new TenantHoldSettings(siteSubscription);
		if (tenantHoldSettings.GetAllHolds().Count <= 0)
		{
			return;
		}
		foreach (SPEventReceiverType holdEventReceiverType in SPComplianceUtility.HoldEventReceiverTypes)
		{
			Dictionary<SPContentDatabase, string> dictionary = new Dictionary<SPContentDatabase, string>();
			try
			{
				string eventReceiverClass;
				string tenantReceiverName = SPTenantComplianceItemContainer.GetTenantReceiverName(holdEventReceiverType, out eventReceiverClass);
				siteSubscription.RegisterEventReceiver(tenantReceiverName, (SPEventReceiverSynchronization)0, holdEventReceiverType, 999, SPComplianceConstants.PolicyAssemblyFullName, eventReceiverClass, (IEnumerable<int>)SPComplianceConstants.ExcludedSiteTemplateIds, ref dictionary);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				StringBuilder stringBuilder = new StringBuilder();
				if (dictionary.Count > 0)
				{
					foreach (SPContentDatabase key in dictionary.Keys)
					{
						stringBuilder.Append(string.Format("{0}{1}", ((SPPersistedObject)key).Name, ","));
					}
				}
				ULS.SendTraceTag(19768410u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Fail to bulk registering event receiver for Tenant {0}, EventReceiver: {1}, FailedDB: {2}. Exception : {3} ", siteSubscription.Id.Id, ((object)holdEventReceiverType).ToString(), stringBuilder.ToString(), ex2);
			}
		}
	}
}
