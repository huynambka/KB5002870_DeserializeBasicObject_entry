using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class ProjectInstanceDataUtil
{
	public static bool ShouldUseSuspendedLicenseFeature()
	{
		return !KillSwitch.SuspendProjectLicenseKillSwitch_IsActivated;
	}

	public static ProjectInstanceData ReadProjectInstanceData(IPlatformContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context", "null context");
		}
		ProjectInstanceData projectInstanceData = null;
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(context);
		if (readOnlySettings != null && readOnlySettings.HasData())
		{
			bool isOverQuota = false;
			if (SPFarm.IsSPO)
			{
				isOverQuota = !readOnlySettings.IsNull("WADMIN_OVER_QUOTA") && readOnlySettings.GetValue<bool>("WADMIN_OVER_QUOTA");
			}
			return new ProjectInstanceData(!readOnlySettings.IsNull("WADMIN_IS_UPDATING") && readOnlySettings.GetValue<bool>("WADMIN_IS_UPDATING"), !readOnlySettings.IsNull("WADMIN_LOGICAL_READONLY") && readOnlySettings.GetValue<bool>("WADMIN_LOGICAL_READONLY"), isOverQuota, !readOnlySettings.IsNull("WADMIN_IS_DELETED") && readOnlySettings.GetValue<bool>("WADMIN_IS_DELETED"), !readOnlySettings.IsNull("WADMIN_IS_LICENSE_SUSPENDED") && readOnlySettings.GetValue<bool>("WADMIN_IS_LICENSE_SUSPENDED"), readOnlySettings.GetValue<int>("WADMIN_DEFAULT_LANGUAGE"), (ProjectProvisionResultsType)(readOnlySettings.IsNull("WADMIN_PROVISIONING_RESULT") ? 0 : readOnlySettings.GetValue<int>("WADMIN_PROVISIONING_RESULT")));
		}
		throw new ProjectInstanceNotFoundException($"Could not get instance data for site {context.SiteId}.");
	}

	public static void WriteProjectInstanceData(IPlatformContext context, ProjectInstanceData instanceData)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context", "null context");
		}
		if (instanceData == null)
		{
			throw new ArgumentNullException("instanceData", "null instanceData");
		}
		if (!instanceData.IsDirty)
		{
			return;
		}
		Admin admin = new Admin(context);
		WebAdminDataSet webAdminDataSet = admin.ReadServerConfigSettings();
		if (webAdminDataSet != null && webAdminDataSet.WebAdmin.Rows.Count > 0)
		{
			webAdminDataSet.WebAdmin[0].WADMIN_IS_UPDATING = instanceData.IsUpdating;
			webAdminDataSet.WebAdmin[0].WADMIN_LOGICAL_READONLY = instanceData.IsReadOnlyMode;
			webAdminDataSet.WebAdmin[0].WADMIN_OVER_QUOTA = instanceData.IsOverQuota;
			webAdminDataSet.WebAdmin[0].WADMIN_IS_DELETED = instanceData.IsDeleted;
			webAdminDataSet.WebAdmin[0].WADMIN_DEFAULT_LANGUAGE = instanceData.Lcid;
			webAdminDataSet.WebAdmin[0].WADMIN_PROVISIONING_RESULT = (int)instanceData.ProvisioningResult;
			if (ShouldUseSuspendedLicenseFeature())
			{
				webAdminDataSet.WebAdmin[0].WADMIN_IS_LICENSE_SUSPENDED = instanceData.IsSuspendedLicense;
			}
			admin.UpdateServerConfigSettings(webAdminDataSet);
		}
	}
}
