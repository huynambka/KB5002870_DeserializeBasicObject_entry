using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.PrincipalMigration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E92 RID: 7826
	internal class SPSecurityGroupGuestSharingAclStore : IMigratableSPAclStore
	{
		// Token: 0x0601356A RID: 79210 RVA: 0x0076AF20 File Offset: 0x00769120
		public string GetStoreDisplayNameForLogging()
		{
			return "SPSecurityGroupGuestSharingAclStore";
		}

		// Token: 0x0601356B RID: 79211 RVA: 0x0076AF28 File Offset: 0x00769128
		public IDictionary<Guid, ICollection<string>> GetPrincipalNamesFromExternalAcls(IEnumerable<Guid> tenants, out ICollection<Guid> failedTenants)
		{
			if (tenants == null)
			{
				ULS.SendTraceTag(22904832U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: parameter is null: tenants.");
				throw new ArgumentNullException("tenants");
			}
			IDictionary<Guid, ICollection<string>> dictionary = new Dictionary<Guid, ICollection<string>>();
			failedTenants = new List<Guid>();
			foreach (Guid guid in tenants)
			{
				if (guid == Guid.Empty)
				{
					ULS.SendTraceTag(22904833U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: empty tenant siteSubscriptionId, skip it.");
				}
				else if (dictionary.ContainsKey(guid))
				{
					ULS.SendTraceTag(22904834U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: tenant {0} has been processed already.", new object[] { guid.ToString("N") });
				}
				else
				{
					ULS.SendTraceTag(22904835U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: start processing tenant {0}.", new object[] { guid.ToString("N") });
					SPSiteSubscription spsiteSubscription = null;
					try
					{
						spsiteSubscription = SPSiteSubscription.Create(guid);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(22904836U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: can not get site subscription for tenant {0}. Exception:{1}", new object[]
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
						spacl = spsiteSubscription.SharingSettings.GuestSharingGroupAcls;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(22904837U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: Can not get site subscription security group guest only sharing acls for tenant {0}. Exception:{1}", new object[]
						{
							guid.ToString("N"),
							ex2.ToString()
						});
						failedTenants.Add(guid);
						continue;
					}
					if (spacl == null)
					{
						ULS.SendTraceTag(22904838U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: Security group guest only sharing acls is not set or invalid for tenant {0}. Getting principal names skipped.", new object[] { guid.ToString("N") });
					}
					else
					{
						Collection<string> collection = new Collection<string>();
						foreach (SPAce<SPShareRights> space in spacl)
						{
							collection.Add(space.PrincipalName);
						}
						dictionary.Add(guid, collection);
						ULS.SendTraceTag(22904839U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSecurityGroupGuestSharingAclStore.GetPrincipalNamesFromExternalAcls: finished processing tenant {0}.", new object[] { guid.ToString("N") });
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0601356C RID: 79212 RVA: 0x0076B1F0 File Offset: 0x007693F0
		public bool MigrateTenantScopedSPAcls(IEnumerable<Guid> tenants, ISPAclMigrator migrator, out ICollection<Guid> failedTenants)
		{
			bool flag = true;
			failedTenants = new Collection<Guid>();
			if (tenants == null)
			{
				ULS.SendTraceTag(22904840U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: parameter is null: tenants.");
				throw new ArgumentNullException("tenants");
			}
			if (migrator == null)
			{
				ULS.SendTraceTag(22904841U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: parameter is null: migrator.");
				throw new ArgumentNullException("migrator");
			}
			foreach (Guid guid in tenants)
			{
				if (guid == Guid.Empty)
				{
					ULS.SendTraceTag(22904842U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: tenants parameter has empty guid.");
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
					ULS.SendTraceTag(22904843U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: can not get site subscription for tenant {0}. Exception:{1}", new object[]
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
					spacl = spsiteSubscription.SharingSettings.GuestSharingGroupAcls;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(22904844U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: Can not get site subscription security group guest only sharing acls for tenant {0}. Exception:{1}", new object[]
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
					ULS.SendTraceTag(22904845U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: Security group guest only sharing acls is not set or invalid for tenant {0}. Migration skipped.", new object[] { guid2.ToString("N") });
				}
				else if (!migrator.TryMigrateAcl<SPShareRights>(guid2, spacl))
				{
					ULS.SendTraceTag(22904846U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: Security group guest only sharing acls migration failed for tenant {0}.", new object[] { guid2.ToString("N") });
					failedTenants.Add(guid2);
					flag = false;
				}
				else
				{
					try
					{
						SPCollaborationTypesHelper.SetSiteSubscriptionSetting(spsiteSubscription, "GuestSharingGroupAllowList", spacl.Serialize());
						ULS.SendTraceTag(22904847U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: Succeed migrating security group guest only sharing acls for tenant {0}.", new object[] { guid2.ToString("N") });
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(22904848U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurityGroupGuestSharingAclStore.MigrateTenantScopedSPAcls: Error when setting new migrated security group guest only sharing acls for tenant {0}. Exception: {1}.", new object[]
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

		// Token: 0x0400C9E3 RID: 51683
		private const string StoreDisplayName = "SPSecurityGroupGuestSharingAclStore";
	}
}
