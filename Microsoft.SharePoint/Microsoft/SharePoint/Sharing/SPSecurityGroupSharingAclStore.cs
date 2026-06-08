using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.PrincipalMigration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E91 RID: 7825
	internal class SPSecurityGroupSharingAclStore : IMigratableSPAclStore
	{
		// Token: 0x06013566 RID: 79206 RVA: 0x0076A89A File Offset: 0x00768A9A
		public string GetStoreDisplayNameForLogging()
		{
			return "SPSecurityGroupSharingAclStore";
		}

		// Token: 0x06013567 RID: 79207 RVA: 0x0076A8A4 File Offset: 0x00768AA4
		public IDictionary<Guid, ICollection<string>> GetPrincipalNamesFromExternalAcls(IEnumerable<Guid> tenants, out ICollection<Guid> failedTenants)
		{
			if (tenants == null)
			{
				ULS.SendTraceTag(21878098U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: parameter is null: tenants.");
				throw new ArgumentNullException("tenants");
			}
			IDictionary<Guid, ICollection<string>> dictionary = new Dictionary<Guid, ICollection<string>>();
			failedTenants = new List<Guid>();
			foreach (Guid guid in tenants)
			{
				if (guid == Guid.Empty)
				{
					ULS.SendTraceTag(21878099U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: empty tenant siteSubscriptionId, skip it.");
				}
				else if (dictionary.ContainsKey(guid))
				{
					ULS.SendTraceTag(21878100U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: tenant {0} has been processed already.", new object[] { guid.ToString("N") });
				}
				else
				{
					ULS.SendTraceTag(21878101U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: start processing tenant {0}.", new object[] { guid.ToString("N") });
					SPSiteSubscription spsiteSubscription = null;
					try
					{
						spsiteSubscription = SPSiteSubscription.Create(guid);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(21878102U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: can not get site subscription for tenant {0}. Exception:{1}", new object[]
						{
							guid.ToString("N"),
							ex.ToString()
						});
						failedTenants.Add(guid);
						continue;
					}
					SPAcl<SPShareRights> spacl = null;
					try
					{
						string tenantWhoCanShareAllowList = SPCollaborationTypesHelper.GetTenantWhoCanShareAllowList(spsiteSubscription);
						if (!string.IsNullOrEmpty(tenantWhoCanShareAllowList))
						{
							spacl = SPSharingUtility.GetAcls(tenantWhoCanShareAllowList);
						}
						else
						{
							ULS.SendTraceTag(21878103U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: Security group sharing acl setting is not set for tenant {0}.", new object[] { guid.ToString("N") });
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(21878104U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: Can not get site subscription security group sharing acls for tenant {0}. Exception:{1}", new object[]
						{
							guid.ToString("N"),
							ex2.ToString()
						});
						failedTenants.Add(guid);
						continue;
					}
					if (spacl == null)
					{
						ULS.SendTraceTag(21878105U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: Security group sharing acls is not set or invalid for tenant {0}. Getting principal names skipped.", new object[] { guid.ToString("N") });
					}
					else
					{
						Collection<string> collection = new Collection<string>();
						foreach (SPAce<SPShareRights> space in spacl)
						{
							collection.Add(space.PrincipalName);
						}
						dictionary.Add(guid, collection);
						ULS.SendTraceTag(21878106U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSecurityGroupSharingAclStore.GetPrincipalNamesFromExternalAcls: finished processing tenant {0}.", new object[] { guid.ToString("N") });
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06013568 RID: 79208 RVA: 0x0076ABAC File Offset: 0x00768DAC
		public bool MigrateTenantScopedSPAcls(IEnumerable<Guid> tenants, ISPAclMigrator migrator, out ICollection<Guid> failedTenants)
		{
			bool flag = true;
			failedTenants = new Collection<Guid>();
			if (tenants == null)
			{
				ULS.SendTraceTag(20731602U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: parameter is null: tenants.");
				throw new ArgumentNullException("tenants");
			}
			if (migrator == null)
			{
				ULS.SendTraceTag(20731603U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: parameter is null: migrator.");
				throw new ArgumentNullException("migrator");
			}
			foreach (Guid guid in tenants)
			{
				if (guid == Guid.Empty)
				{
					ULS.SendTraceTag(20731604U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: tenants parameter has empty guid.");
					throw new ArgumentException("Empty tenant guid", "tenants");
				}
			}
			foreach (Guid guid2 in tenants)
			{
				SPSiteSubscription spsiteSubscription = null;
				try
				{
					spsiteSubscription = SPSiteSubscription.Create(guid2);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20731605U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: can not get site subscription for tenant {0}. Exception:{1}", new object[]
					{
						guid2.ToString("N"),
						ex.ToString()
					});
					failedTenants.Add(guid2);
					flag = false;
					continue;
				}
				SPAcl<SPShareRights> spacl = null;
				try
				{
					string tenantWhoCanShareAllowList = SPCollaborationTypesHelper.GetTenantWhoCanShareAllowList(spsiteSubscription);
					if (!string.IsNullOrEmpty(tenantWhoCanShareAllowList))
					{
						spacl = SPSharingUtility.GetAcls(tenantWhoCanShareAllowList);
					}
					else
					{
						ULS.SendTraceTag(20809935U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Security group sharing acl setting is not set for tenant {0}.", new object[] { guid2.ToString("N") });
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20809936U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Can not get site subscription security group sharing acls for tenant {0}. Exception:{1}", new object[]
					{
						guid2.ToString("N"),
						ex2.ToString()
					});
					failedTenants.Add(guid2);
					flag = false;
					continue;
				}
				if (spacl == null)
				{
					ULS.SendTraceTag(20731606U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Security group sharing acls is not set or invalid for tenant {0}. Migration skipped.", new object[] { guid2.ToString("N") });
				}
				else if (!migrator.TryMigrateAcl<SPShareRights>(guid2, spacl))
				{
					ULS.SendTraceTag(20731607U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Security group sharing acls migration failed for tenant {0}.", new object[] { guid2.ToString("N") });
					failedTenants.Add(guid2);
					flag = false;
				}
				else
				{
					try
					{
						SPCollaborationTypesHelper.SetSiteSubscriptionSetting(spsiteSubscription, "WhoCanShareAllowList", spacl.Serialize());
						ULS.SendTraceTag(20731608U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Succeed migrating security group acls for tenant {0}.", new object[] { guid2.ToString("N") });
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(20731609U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupSharingAclStore.MigrateTenantScopedSPAcls: Error when setting new migrated acls for tenant {0}. Exception: {1}.", new object[]
						{
							guid2.ToString("N"),
							ex3.ToString()
						});
						failedTenants.Add(guid2);
						flag = false;
					}
				}
			}
			return flag;
		}

		// Token: 0x0400C9E2 RID: 51682
		private const string StoreDisplayName = "SPSecurityGroupSharingAclStore";
	}
}
