using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.PrincipalMigration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing;

internal class SPSecurityGroupGuestSharingAclStore : IMigratableSPAclStore
{
	private const string StoreDisplayName = "SPSecurityGroupGuestSharingAclStore";

	public string GetStoreDisplayNameForLogging()
	{
		return "SPSecurityGroupGuestSharingAclStore";
	}

	public IDictionary<Guid, ICollection<string>> GetPrincipalNamesFromExternalAcls(IEnumerable<Guid> tenants, out ICollection<Guid> failedTenants)
	{
		if (tenants == null)
		{
			ULS.SendTraceTag(22904832u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: parameter is null: tenants.");
			throw new ArgumentNullException("tenants");
		}
		IDictionary<Guid, ICollection<string>> dictionary = new Dictionary<Guid, ICollection<string>>();
		failedTenants = new List<Guid>();
		foreach (Guid tenant in tenants)
		{
			if (tenant == Guid.Empty)
			{
				ULS.SendTraceTag(22904833u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: empty tenant siteSubscriptionId, skip it.");
				continue;
			}
			if (dictionary.ContainsKey(tenant))
			{
				ULS.SendTraceTag(22904834u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: tenant {0} has been processed already.", tenant.ToString("N"));
				continue;
			}
			ULS.SendTraceTag(22904835u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: start processing tenant {0}.", tenant.ToString("N"));
			SPSiteSubscription sPSiteSubscription = null;
			try
			{
				sPSiteSubscription = SPSiteSubscription.Create(tenant);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22904836u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: can not get site subscription for tenant {0}. Exception:{1}", tenant.ToString("N"), ex.ToString());
				failedTenants.Add(tenant);
				continue;
			}
			SPAcl<SPShareRights> sPAcl = null;
			try
			{
				sPAcl = sPSiteSubscription.SharingSettings.GuestSharingGroupAcls;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22904837u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: Can not get site subscription security group guest only sharing acls for tenant {0}. Exception:{1}", tenant.ToString("N"), ex2.ToString());
				failedTenants.Add(tenant);
				continue;
			}
			if (sPAcl == null)
			{
				ULS.SendTraceTag(22904838u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: Security group guest only sharing acls is not set or invalid for tenant {0}. Getting principal names skipped.", tenant.ToString("N"));
				continue;
			}
			Collection<string> collection = new Collection<string>();
			foreach (SPAce<SPShareRights> item in sPAcl)
			{
				collection.Add(item.PrincipalName);
			}
			dictionary.Add(tenant, collection);
			ULS.SendTraceTag(22904839u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: finished processing tenant {0}.", tenant.ToString("N"));
		}
		return dictionary;
	}

	public bool MigrateTenantScopedSPAcls(IEnumerable<Guid> tenants, ISPAclMigrator migrator, out ICollection<Guid> failedTenants)
	{
		bool result = true;
		failedTenants = new Collection<Guid>();
		if (tenants == null)
		{
			ULS.SendTraceTag(22904840u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: parameter is null: tenants.");
			throw new ArgumentNullException("tenants");
		}
		if (migrator == null)
		{
			ULS.SendTraceTag(22904841u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: parameter is null: migrator.");
			throw new ArgumentNullException("migrator");
		}
		foreach (Guid tenant in tenants)
		{
			if (tenant == Guid.Empty)
			{
				ULS.SendTraceTag(22904842u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: tenants parameter has empty guid.");
				throw new ArgumentException("Empty tenant guid", "tenants");
			}
		}
		foreach (Guid tenant2 in tenants)
		{
			SPSiteSubscription sPSiteSubscription = null;
			try
			{
				sPSiteSubscription = SPSiteSubscription.Create(tenant2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22904843u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: can not get site subscription for tenant {0}. Exception:{1}", tenant2.ToString("N"), ex.ToString());
				failedTenants.Add(tenant2);
				result = false;
				continue;
			}
			SPAcl<SPShareRights> sPAcl = null;
			try
			{
				sPAcl = sPSiteSubscription.SharingSettings.GuestSharingGroupAcls;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22904844u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: Can not get site subscription security group guest only sharing acls for tenant {0}. Exception:{1}", tenant2.ToString("N"), ex2.ToString());
				failedTenants.Add(tenant2);
				result = false;
				continue;
			}
			if (sPAcl == null)
			{
				ULS.SendTraceTag(22904845u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: Security group guest only sharing acls is not set or invalid for tenant {0}. Migration skipped.", tenant2.ToString("N"));
				continue;
			}
			if (!migrator.TryMigrateAcl(tenant2, sPAcl))
			{
				ULS.SendTraceTag(22904846u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: Security group guest only sharing acls migration failed for tenant {0}.", tenant2.ToString("N"));
				failedTenants.Add(tenant2);
				result = false;
				continue;
			}
			try
			{
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting(sPSiteSubscription, "GuestSharingGroupAllowList", sPAcl.Serialize());
				ULS.SendTraceTag(22904847u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: Succeed migrating security group guest only sharing acls for tenant {0}.", tenant2.ToString("N"));
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(22904848u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: Error when setting new migrated security group guest only sharing acls for tenant {0}. Exception: {1}.", tenant2.ToString("N"), ex3.ToString());
				failedTenants.Add(tenant2);
				result = false;
			}
		}
		return result;
	}
}
