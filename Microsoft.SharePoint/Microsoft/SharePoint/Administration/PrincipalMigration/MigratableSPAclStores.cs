using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DD4 RID: 7636
	internal static class MigratableSPAclStores
	{
		// Token: 0x06012E00 RID: 77312 RVA: 0x00741AD8 File Offset: 0x0073FCD8
		internal static ICollection<IMigratableSPAclStore> GetAclStoresToMigrate()
		{
			ICollection<IMigratableSPAclStore> collection = new List<IMigratableSPAclStore>();
			try
			{
				MigratableSPAclStores.CreateWhoCanShareStoreAndAddToList(collection);
				MigratableSPAclStores.CreateGuestSharingGroupStoreAndAddToList(collection);
				ULS.SendTraceTag(20829212U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigratableSPAclStores.GetAclStoresToMigrate returns collection of stores. Count: '{0}'.", new object[] { collection.Count.ToString(CultureInfo.InvariantCulture) });
			}
			catch (Exception ex)
			{
				collection = new List<IMigratableSPAclStore>();
				ULS.SendTraceTag(20829213U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "GetAclStoresToMigrate fails. Returning empty list. Exception: '{0}'.", new object[] { ex });
			}
			return collection;
		}

		// Token: 0x06012E01 RID: 77313 RVA: 0x00741B6C File Offset: 0x0073FD6C
		public static IDictionary<Guid, ICollection<string>> GetPrincipalIdentifiersForAclFixupMappingFile(IEnumerable<Guid> tenants, out ICollection<Guid> failedTenants)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(21857794U), ULSCat.msoulscat_WSS_Migrate, "tenants", tenants);
			IDictionary<Guid, ICollection<string>> dictionary = new Dictionary<Guid, ICollection<string>>();
			failedTenants = new HashSet<Guid>();
			try
			{
				ICollection<IMigratableSPAclStore> aclStoresToMigrate = MigratableSPAclStores.GetAclStoresToMigrate();
				foreach (IMigratableSPAclStore migratableSPAclStore in aclStoresToMigrate)
				{
					ICollection<Guid> collection = null;
					IDictionary<Guid, ICollection<string>> principalNamesFromExternalAcls = migratableSPAclStore.GetPrincipalNamesFromExternalAcls(tenants, out collection);
					foreach (Guid guid in principalNamesFromExternalAcls.Keys)
					{
						if (guid == Guid.Empty)
						{
							ULS.SendTraceTag(21857795U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Skipping empty tenant site subscription ID from ACL store. Store: '{0}'.", new object[] { migratableSPAclStore.GetStoreDisplayNameForLogging() });
						}
						else if (principalNamesFromExternalAcls[guid] == null)
						{
							ULS.SendTraceTag(21857796U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Skipping null principal collection from ACL store. Tenant: '{0}', Store: '{1}'.", new object[]
							{
								guid.ToString(),
								migratableSPAclStore.GetStoreDisplayNameForLogging()
							});
						}
						else
						{
							if (!dictionary.ContainsKey(guid))
							{
								dictionary.Add(guid, new HashSet<string>());
							}
							foreach (string text in principalNamesFromExternalAcls[guid])
							{
								string empty = string.Empty;
								MigratableSPAclStores.MappingFileIdentifierTransformResult mappingFileIdentifierTransformResult = MigratableSPAclStores.TryTransformPrincipalNameToMappingFileIdentifier(text, out empty);
								if (mappingFileIdentifierTransformResult == MigratableSPAclStores.MappingFileIdentifierTransformResult.Failure)
								{
									failedTenants.Add(guid);
									ULS.SendTraceTag(21857797U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Unable to transform principal name from store to mapping file format. Principal name: '{0}', Tenant: '{1}', Store: '{2}'.", new object[]
									{
										text ?? "Null",
										guid.ToString(),
										migratableSPAclStore.GetStoreDisplayNameForLogging()
									});
								}
								else if (mappingFileIdentifierTransformResult == MigratableSPAclStores.MappingFileIdentifierTransformResult.NotUsedInMappingFile)
								{
									ULS.SendTraceTag(21857798U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Skipping principal name that is not used in mapping files. Principal name: '{0}', Tenant: '{1}', Store: '{2}'.", new object[]
									{
										text ?? "Null",
										guid.ToString(),
										migratableSPAclStore.GetStoreDisplayNameForLogging()
									});
								}
								else
								{
									ULS.SendTraceTag(21857799U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Adding SID from ACL store. Principal name: '{0}', Tenant: '{1}', Store: '{2}'.", new object[]
									{
										text ?? "Null",
										guid.ToString(),
										migratableSPAclStore.GetStoreDisplayNameForLogging()
									});
									dictionary[guid].Add(empty);
								}
							}
						}
					}
					foreach (Guid guid2 in collection)
					{
						failedTenants.Add(guid2);
						ULS.SendTraceTag(21857800U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Store failed tenant. Tenant: '{0}', Store: '{1}'.", new object[]
						{
							guid2.ToString(),
							migratableSPAclStore.GetStoreDisplayNameForLogging()
						});
					}
				}
			}
			catch (Exception ex)
			{
				dictionary = new Dictionary<Guid, ICollection<string>>();
				failedTenants = new List<Guid>(tenants);
				ULS.SendTraceTag(21857801U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "GetExternallyStoredPrincipalNamesToMap fails. Exception: '{0}'.", new object[] { ex });
			}
			return dictionary;
		}

		// Token: 0x06012E02 RID: 77314 RVA: 0x00741F30 File Offset: 0x00740130
		private static void CreateWhoCanShareStoreAndAddToList(ICollection<IMigratableSPAclStore> stores)
		{
			try
			{
				ULS.SendTraceTag(20829214U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigratableSPAclStores.CreateWhoCanShareStore attempts to create SPSecurityGroupSharingAclStore.");
				IMigratableSPAclStore migratableSPAclStore = new SPSecurityGroupSharingAclStore();
				stores.Add(migratableSPAclStore);
				ULS.SendTraceTag(20829215U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigratableSPAclStores.CreateWhoCanShareStore creates SPSecurityGroupSharingAclStore. Store name: '{0}'.", new object[] { migratableSPAclStore.GetStoreDisplayNameForLogging() });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20829216U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSecurityGroupSharingAclStore constructor fails. Exception: '{0}'.", new object[] { ex });
			}
		}

		// Token: 0x06012E03 RID: 77315 RVA: 0x00741FC0 File Offset: 0x007401C0
		private static void CreateGuestSharingGroupStoreAndAddToList(ICollection<IMigratableSPAclStore> stores)
		{
			try
			{
				ULS.SendTraceTag(22903009U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigratableSPAclStores.CreateGuestSharingGroupStore attempts to create SPSecurityGroupGuestSharingAclStore.");
				IMigratableSPAclStore migratableSPAclStore = new SPSecurityGroupGuestSharingAclStore();
				stores.Add(migratableSPAclStore);
				ULS.SendTraceTag(22903010U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigratableSPAclStores.CreateGuestSharingGroupStore creates SPSecurityGroupGuestSharingAclStore. Store name: '{0}'.", new object[] { migratableSPAclStore.GetStoreDisplayNameForLogging() });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22903011U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSecurityGroupGuestSharingAclStore constructor fails. Exception: '{0}'.", new object[] { ex });
			}
		}

		// Token: 0x06012E04 RID: 77316 RVA: 0x00742050 File Offset: 0x00740250
		private static MigratableSPAclStores.MappingFileIdentifierTransformResult TryTransformPrincipalNameToMappingFileIdentifier(string principalName, out string mappingFileIdentifier)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(21857802U), ULSCat.msoulscat_WSS_Migrate, "principalName", principalName);
			MigratableSPAclStores.MappingFileIdentifierTransformResult mappingFileIdentifierTransformResult = MigratableSPAclStores.MappingFileIdentifierTransformResult.NotUsedInMappingFile;
			mappingFileIdentifier = string.Empty;
			try
			{
				SecurityIdentifier securityIdentifier = null;
				if (SPSecurityGroupIdentifierUtility.TryGetSecurityIdentifierFromEncodedClaim(principalName, out securityIdentifier))
				{
					mappingFileIdentifierTransformResult = MigratableSPAclStores.MappingFileIdentifierTransformResult.Success;
					mappingFileIdentifier = securityIdentifier.Value;
					ULS.SendTraceTag(21857803U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Successfully transformed encoded SID claim to mapping file identifier. Principal name: '{0}', Mapping file ID: '{1}'.", new object[] { principalName, mappingFileIdentifier });
				}
				else if (SPSecurityGroupIdentifierUtility.TryGetSecurityIdentifierFromSidString(principalName, out securityIdentifier))
				{
					mappingFileIdentifierTransformResult = MigratableSPAclStores.MappingFileIdentifierTransformResult.Success;
					mappingFileIdentifier = securityIdentifier.Value;
					ULS.SendTraceTag(21857804U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Received bare SID. No transformation to mapping file identifier required. Principal name: '{0}', Mapping file ID: '{1}'.", new object[] { principalName, mappingFileIdentifier });
				}
				else
				{
					mappingFileIdentifierTransformResult = MigratableSPAclStores.MappingFileIdentifierTransformResult.NotUsedInMappingFile;
					mappingFileIdentifier = string.Empty;
					ULS.SendTraceTag(21857805U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Skipping transformation of non-SID principal name. Principal name: '{0}'.", new object[] { principalName });
				}
			}
			catch (Exception ex)
			{
				mappingFileIdentifierTransformResult = MigratableSPAclStores.MappingFileIdentifierTransformResult.Failure;
				mappingFileIdentifier = string.Empty;
				ULS.SendTraceTag(21857806U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryTransformPrincipalNameToMappingFileIdentifier fails. Exception: '{0}'.", new object[] { ex });
			}
			return mappingFileIdentifierTransformResult;
		}

		// Token: 0x02001DD5 RID: 7637
		private enum MappingFileIdentifierTransformResult
		{
			// Token: 0x0400C62A RID: 50730
			Success,
			// Token: 0x0400C62B RID: 50731
			Failure,
			// Token: 0x0400C62C RID: 50732
			NotUsedInMappingFile
		}
	}
}
