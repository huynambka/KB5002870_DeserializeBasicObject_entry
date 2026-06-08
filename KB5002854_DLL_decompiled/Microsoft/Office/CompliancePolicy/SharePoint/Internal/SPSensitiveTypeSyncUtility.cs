using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

public static class SPSensitiveTypeSyncUtility
{
	public static readonly Guid CustomSensitiveTypeSyncNormalWorkItemType = new Guid("6a5adc67-cdbf-44bf-bb88-ae39bedd2167");

	public static readonly Guid CustomSensitiveTypeSyncUrgentWorkItemType = new Guid("68519e4e-030e-477b-b6e4-69c406d55ade");

	internal static FileSyncWorkItem CreateSyncWorkItem(Guid tenantId, string policyCenterUrl, Guid workItemType)
	{
		string policyFileSyncSvcUrl = SPFileSyncUtility.GetPolicyFileSyncSvcUrl(policyCenterUrl, workItemType);
		string text = Guid.NewGuid().ToString();
		FileSyncWorkItem fileSyncWorkItem = new FileSyncWorkItem(text, SPFileSyncUtility.GetTenantContext(tenantId, policyCenterUrl), ConfigurationObjectType.CustomClassification, SPFileSyncUtility.TheWorkLoad, Guid.NewGuid(), policyFileSyncSvcUrl);
		fileSyncWorkItem.WorkItemId = text;
		return fileSyncWorkItem;
	}

	internal static bool UpdateWorkItemForNewExecution(FileSyncWorkItem syncWorkItem, string policyCenterUrl, Guid workItemType)
	{
		if (syncWorkItem == null)
		{
			throw new ArgumentNullException("syncWorkItem");
		}
		if (string.IsNullOrEmpty(policyCenterUrl))
		{
			throw new ArgumentException("policyCenterUrl");
		}
		string policyFileSyncSvcUrl = SPFileSyncUtility.GetPolicyFileSyncSvcUrl(policyCenterUrl, workItemType);
		if (!string.Equals(policyFileSyncSvcUrl, syncWorkItem.SyncSvcUrl, StringComparison.OrdinalIgnoreCase))
		{
			syncWorkItem.SyncSvcUrl = policyFileSyncSvcUrl;
			ULS.SendTraceTag(19732638u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Update work item for new execution. [SyncSvcUrl: {0}].", syncWorkItem.SyncSvcUrl);
			return true;
		}
		return false;
	}
}
