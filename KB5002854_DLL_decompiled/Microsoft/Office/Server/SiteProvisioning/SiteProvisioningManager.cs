using System;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.SiteProvisioning;

internal abstract class SiteProvisioningManager<Context> : Microsoft.Office.Server.SiteProvisioning.BaseSiteProvisioningManager where Context : Microsoft.Office.Server.SiteProvisioning.SiteProvisioningContext
{
	public enum SiteReconnectResult
	{
		Conflict = 1,
		NoSiteFound = 3,
		SiteLocked = 2,
		Success = 0
	}

	internal static readonly Guid AllowLockedSiteCollisionsKillSwitch;

	internal static readonly Guid DisableSiteReconnectSiteLockedResolutionKillSwitch;

	internal static readonly string DisableSiteReconnectSiteLockedResolutionKillSwitchDescription;

	internal static readonly string DisableSiteReconnectSiteLockedResolutionKillSwitchModifiedDate;

	internal readonly Guid DisallowInsightDBInfoKillSwitch;

	internal readonly string DisallowInsightDBInfoKillSwitchDescription;

	internal readonly string DisallowInsightDBInfoKillSwitchModifiedDate;

	internal readonly string DisallowUnsafeUpdatesInCreateWorkItemKillSwitchDescription;

	internal readonly string DisallowUnsafeUpdatesInCreateWorkItemKillSwitchModifiedDate;

	internal readonly Guid DisallowUnsafeUpdatesInCreateWorkitemKillSwitch;

	internal readonly Guid DisallowUnsafeUpdatesKillSwitch;

	internal readonly string DisallowUnsafeUpdatesKillSwitchDescription;

	internal readonly string DisallowUnsafeUpdatesKillSwitchModifiedDate;

	protected Context provCtx;

	protected virtual bool IgnoreCollisionWithDeletedSites
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected virtual bool ThrowOnLockedSiteCollision
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected virtual int InitCompatibilityLevel()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual Guid InitCorrelationId()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual string InitDenyPermissionsMaskGroupId()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual string InitDescription()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected abstract Uri InitDesiredAbsoluteUri();

	protected virtual int InitLcid()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual string InitOwner()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual string InitOwnerEmail()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual string InitOwnerName()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual string InitQuotaTemplate()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual bool InitShareByEmailEnabled()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual bool InitIsShareByEmailGuestUser()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected abstract Uri InitRootSiteUri();

	protected virtual string InitSecondaryOwner()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual string InitClassification()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected abstract string InitTitle();

	protected abstract string InitWebTemplate();

	protected abstract void GetCreateSiteMonitorTags(out uint startTag, out uint successTag, out uint unexpectedFailureTag, out uint expectedFailureTag);

	protected virtual void RunPreEnqueueingTasks()
	{
	}

	protected virtual void RunPostEnqueueingTasks()
	{
	}

	protected virtual SiteReconnectResult RunPreProvisioningTasks(out SPSite existingSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual void RunPostProvisioningTasks(SPSite newSite, SPWeb newRootWeb, SPMonitoredScope scope, ref string strError)
	{
	}

	protected virtual void HandleProvisioningException(Exception e)
	{
	}

	protected virtual bool CanSiteReconnect(SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual Uri GetNextAbsoluteUri(int attemptIndex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual void ReconnectToSite(SPSite existingSite)
	{
	}

	internal override void CreateSite()
	{
	}

	internal void CreateSite(out SPSite createdSite)
	{
	}

	internal void EnqueueWorkItem(bool isInteractive, out Guid workItemType)
	{
	}

	[Obsolete("DequeueAndCreateSite is being deprecated: Please use CreatePersonalSiteWorkItem followed by CreatePersonalSiteFromWorkItemCollection instead", false)]
	internal Microsoft.Office.Server.UserProfiles.SiteSyncProvisioningState DequeueAndCreateSite(Guid workItemType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("DequeueAndCreateSite is being deprecated: Please use CreatePersonalSiteWorkItem followed by CreatePersonalSiteFromWorkItemCollection instead", false)]
	internal Microsoft.Office.Server.UserProfiles.SiteSyncProvisioningState DequeueAndCreateSite(Guid workItemType, out SPSite createdSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void CreateWorkItem(out SPWorkItemCollection workItemCollection)
	{
	}

	internal Microsoft.Office.Server.UserProfiles.SiteSyncProvisioningState CreateSite(SPWorkItemCollection workItemCollection)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.SiteSyncProvisioningState CreateSite(SPWorkItemCollection workItemCollection, out SPSite createdSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.SiteSyncProvisioningState SynchronouslyCreateSite(out SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected SiteReconnectResult TestIfSiteCanReconnect(Uri fullUri, string relativeUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool EnsureAllowUnsafeUpdate(Action action, out string outputMsg)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected void InitializeCoreContext()
	{
	}

	protected bool HasExistingSite(Uri siteUri, out SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool GetNewSiteUrl(out string relativeUrl, out string absoluteUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool GetSiteUrl(bool shouldReconnect, ref int siteNamingIndex, out Uri siteUri)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected void DisposeRootSite()
	{
	}
}
