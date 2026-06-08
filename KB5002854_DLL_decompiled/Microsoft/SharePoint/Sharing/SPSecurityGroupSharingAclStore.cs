using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.PrincipalMigration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing;

internal class SPSecurityGroupSharingAclStore : IMigratableSPAclStore
{
	private const string StoreDisplayName = "SPSecurityGroupSharingAclStore";

	public string GetStoreDisplayNameForLogging()
	{
		return "SPSecurityGroupSharingAclStore";
	}

	public IDictionary<Guid, ICollection<string>> GetPrincipalNamesFromExternalAcls(IEnumerable<Guid> tenants, out ICollection<Guid> failedTenants)
	{
		if (tenants == null)
		{
			ULS.SendTraceTag(21878098u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: parameter is null: tenants.");
			throw new ArgumentNullException("tenants");
		}
		IDictionary<Guid, ICollection<string>> dictionary = new Dictionary<Guid, ICollection<string>>();
		failedTenants = new List<Guid>();
		foreach (Guid tenant in tenants)
		{
			if (tenant == Guid.Empty)
			{
				ULS.SendTraceTag(21878099u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: empty tenant siteSubscriptionId, skip it.");
				continue;
			}
			if (dictionary.ContainsKey(tenant))
			{
				ULS.SendTraceTag(21878100u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: tenant {0} has been processed already.", tenant.ToString("N"));
				continue;
			}
			ULS.SendTraceTag(21878101u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: start processing tenant {0}.", tenant.ToString("N"));
			SPSiteSubscription sPSiteSubscription = null;
			try
			{
				sPSiteSubscription = SPSiteSubscription.Create(tenant);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21878102u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: can not get site subscription for tenant {0}. Exception:{1}", tenant.ToString("N"), ex.ToString());
				failedTenants.Add(tenant);
				continue;
			}
			SPAcl<SPShareRights> sPAcl = null;
			try
			{
				string tenantWhoCanShareAllowList = SPCollaborationTypesHelper.GetTenantWhoCanShareAllowList(sPSiteSubscription);
				if (!string.IsNullOrEmpty(tenantWhoCanShareAllowList))
				{
					sPAcl = SPSharingUtility.GetAcls(tenantWhoCanShareAllowList);
				}
				else
				{
					ULS.SendTraceTag(21878103u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: Security group sharing acl setting is not set for tenant {0}.", tenant.ToString("N"));
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(21878104u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: Can not get site subscription security group sharing acls for tenant {0}. Exception:{1}", tenant.ToString("N"), ex2.ToString());
				failedTenants.Add(tenant);
				continue;
			}
			if (sPAcl == null)
			{
				ULS.SendTraceTag(21878105u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: Security group sharing acls is not set or invalid for tenant {0}. Getting principal names skipped.", tenant.ToString("N"));
				continue;
			}
			Collection<string> collection = new Collection<string>();
			foreach (SPAce<SPShareRights> item in sPAcl)
			{
				collection.Add(item.PrincipalName);
			}
			dictionary.Add(tenant, collection);
			ULS.SendTraceTag(21878106u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: finished processing tenant {0}.", tenant.ToString("N"));
		}
		return dictionary;
	}

	public bool MigrateTenantScopedSPAcls(IEnumerable<Guid> tenants, ISPAclMigrator migrator, out ICollection<Guid> failedTenants)
	{
		bool result = true;
		failedTenants = new Collection<Guid>();
		if (tenants == null)
		{
			ULS.SendTraceTag(20731602u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: parameter is null: tenants.");
			throw new ArgumentNullException("tenants");
		}
		if (migrator == null)
		{
			ULS.SendTraceTag(20731603u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: parameter is null: migrator.");
			throw new ArgumentNullException("migrator");
		}
		foreach (Guid tenant in tenants)
		{
			if (tenant == Guid.Empty)
			{
				ULS.SendTraceTag(20731604u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: tenants parameter has empty guid.");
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
				ULS.SendTraceTag(20731605u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: can not get site subscription for tenant {0}. Exception:{1}", tenant2.ToString("N"), ex.ToString());
				failedTenants.Add(tenant2);
				result = false;
				continue;
			}
			SPAcl<SPShareRights> sPAcl = null;
			try
			{
				string tenantWhoCanShareAllowList = SPCollaborationTypesHelper.GetTenantWhoCanShareAllowList(sPSiteSubscription);
				if (!string.IsNullOrEmpty(tenantWhoCanShareAllowList))
				{
					sPAcl = SPSharingUtility.GetAcls(tenantWhoCanShareAllowList);
				}
				else
				{
					ULS.SendTraceTag(20809935u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Security group sharing acl setting is not set for tenant {0}.", tenant2.ToString("N"));
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(20809936u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Can not get site subscription security group sharing acls for tenant {0}. Exception:{1}", tenant2.ToString("N"), ex2.ToString());
				failedTenants.Add(tenant2);
				result = false;
				continue;
			}
			if (sPAcl == null)
			{
				ULS.SendTraceTag(20731606u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Security group sharing acls is not set or invalid for tenant {0}. Migration skipped.", tenant2.ToString("N"));
				continue;
			}
			if (!migrator.TryMigrateAcl(tenant2, sPAcl))
			{
				ULS.SendTraceTag(20731607u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Security group sharing acls migration failed for tenant {0}.", tenant2.ToString("N"));
				failedTenants.Add(tenant2);
				result = false;
				continue;
			}
			try
			{
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting(sPSiteSubscription, "WhoCanShareAllowList", sPAcl.Serialize());
				ULS.SendTraceTag(20731608u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Succeed migrating security group acls for tenant {0}.", tenant2.ToString("N"));
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(20731609u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Error when setting new migrated acls for tenant {0}. Exception: {1}.", tenant2.ToString("N"), ex3.ToString());
				failedTenants.Add(tenant2);
				result = false;
			}
		}
		return result;
	}
}
