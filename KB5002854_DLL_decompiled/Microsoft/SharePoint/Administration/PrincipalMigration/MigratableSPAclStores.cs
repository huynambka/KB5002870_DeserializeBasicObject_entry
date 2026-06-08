using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal static class MigratableSPAclStores
{
	private enum MappingFileIdentifierTransformResult
	{
		Success,
		Failure,
		NotUsedInMappingFile
	}

	internal static ICollection<IMigratableSPAclStore> GetAclStoresToMigrate()
	{
		ICollection<IMigratableSPAclStore> collection = new List<IMigratableSPAclStore>();
		try
		{
			CreateWhoCanShareStoreAndAddToList(collection);
			CreateGuestSharingGroupStoreAndAddToList(collection);
			ULS.SendTraceTag(20829212u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigratableSPAclStores.GetAclStoresToMigrate returns collection of stores. Count: '{0}'.", collection.Count.ToString(CultureInfo.InvariantCulture));
		}
		catch (Exception ex)
		{
			collection = new List<IMigratableSPAclStore>();
			ULS.SendTraceTag(20829213u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "GetAclStoresToMigrate fails. Returning empty list. Exception: '{0}'.", ex);
		}
		return collection;
	}

	public static IDictionary<Guid, ICollection<string>> GetPrincipalIdentifiersForAclFixupMappingFile(IEnumerable<Guid> tenants, out ICollection<Guid> failedTenants)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(21857794u), ULSCat.msoulscat_WSS_Migrate, "tenants", tenants);
		IDictionary<Guid, ICollection<string>> dictionary = new Dictionary<Guid, ICollection<string>>();
		failedTenants = new HashSet<Guid>();
		try
		{
			ICollection<IMigratableSPAclStore> aclStoresToMigrate = GetAclStoresToMigrate();
			foreach (IMigratableSPAclStore item in aclStoresToMigrate)
			{
				ICollection<Guid> failedTenants2 = null;
				IDictionary<Guid, ICollection<string>> principalNamesFromExternalAcls = item.GetPrincipalNamesFromExternalAcls(tenants, out failedTenants2);
				foreach (Guid key in principalNamesFromExternalAcls.Keys)
				{
					if (key == Guid.Empty)
					{
						ULS.SendTraceTag(21857795u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Skipping empty tenant site subscription ID from ACL store. Store: '{0}'.", item.GetStoreDisplayNameForLogging());
						continue;
					}
					if (principalNamesFromExternalAcls[key] == null)
					{
						ULS.SendTraceTag(21857796u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Skipping null principal collection from ACL store. Tenant: '{0}', Store: '{1}'.", key.ToString(), item.GetStoreDisplayNameForLogging());
						continue;
					}
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, new HashSet<string>());
					}
					foreach (string item2 in principalNamesFromExternalAcls[key])
					{
						string mappingFileIdentifier = string.Empty;
						switch (TryTransformPrincipalNameToMappingFileIdentifier(item2, out mappingFileIdentifier))
						{
						case MappingFileIdentifierTransformResult.Failure:
							failedTenants.Add(key);
							ULS.SendTraceTag(21857797u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Unable to transform principal name from store to mapping file format. Principal name: '{0}', Tenant: '{1}', Store: '{2}'.", item2 ?? "Null", key.ToString(), item.GetStoreDisplayNameForLogging());
							break;
						case MappingFileIdentifierTransformResult.NotUsedInMappingFile:
							ULS.SendTraceTag(21857798u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Skipping principal name that is not used in mapping files. Principal name: '{0}', Tenant: '{1}', Store: '{2}'.", item2 ?? "Null", key.ToString(), item.GetStoreDisplayNameForLogging());
							break;
						default:
							ULS.SendTraceTag(21857799u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Adding SID from ACL store. Principal name: '{0}', Tenant: '{1}', Store: '{2}'.", item2 ?? "Null", key.ToString(), item.GetStoreDisplayNameForLogging());
							dictionary[key].Add(mappingFileIdentifier);
							break;
						}
					}
				}
				foreach (Guid item3 in failedTenants2)
				{
					failedTenants.Add(item3);
					ULS.SendTraceTag(21857800u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Store failed tenant. Tenant: '{0}', Store: '{1}'.", item3.ToString(), item.GetStoreDisplayNameForLogging());
				}
			}
		}
		catch (Exception ex)
		{
			dictionary = new Dictionary<Guid, ICollection<string>>();
			failedTenants = new List<Guid>(tenants);
			ULS.SendTraceTag(21857801u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "GetExternallyStoredPrincipalNamesToMap fails. Exception: '{0}'.", ex);
		}
		return dictionary;
	}

	private static void CreateWhoCanShareStoreAndAddToList(ICollection<IMigratableSPAclStore> stores)
	{
		try
		{
			ULS.SendTraceTag(20829214u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigratableSPAclStores.CreateWhoCanShareStore attempts to create SPSecurityGroupSharingAclStore.");
			IMigratableSPAclStore migratableSPAclStore = new SPSecurityGroupSharingAclStore();
			stores.Add(migratableSPAclStore);
			ULS.SendTraceTag(20829215u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigratableSPAclStores.CreateWhoCanShareStore creates SPSecurityGroupSharingAclStore. Store name: '{0}'.", migratableSPAclStore.GetStoreDisplayNameForLogging());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20829216u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSecurityGroupSharingAclStore constructor fails. Exception: '{0}'.", ex);
		}
	}

	private static void CreateGuestSharingGroupStoreAndAddToList(ICollection<IMigratableSPAclStore> stores)
	{
		try
		{
			ULS.SendTraceTag(22903009u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigratableSPAclStores.CreateGuestSharingGroupStore attempts to create SPSecurityGroupGuestSharingAclStore.");
			IMigratableSPAclStore migratableSPAclStore = new SPSecurityGroupGuestSharingAclStore();
			stores.Add(migratableSPAclStore);
			ULS.SendTraceTag(22903010u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigratableSPAclStores.CreateGuestSharingGroupStore creates SPSecurityGroupGuestSharingAclStore. Store name: '{0}'.", migratableSPAclStore.GetStoreDisplayNameForLogging());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22903011u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSecurityGroupGuestSharingAclStore constructor fails. Exception: '{0}'.", ex);
		}
	}

	private static MappingFileIdentifierTransformResult TryTransformPrincipalNameToMappingFileIdentifier(string principalName, out string mappingFileIdentifier)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(21857802u), ULSCat.msoulscat_WSS_Migrate, "principalName", principalName);
		MappingFileIdentifierTransformResult mappingFileIdentifierTransformResult = MappingFileIdentifierTransformResult.NotUsedInMappingFile;
		mappingFileIdentifier = string.Empty;
		try
		{
			SecurityIdentifier sid = null;
			if (SPSecurityGroupIdentifierUtility.TryGetSecurityIdentifierFromEncodedClaim(principalName, out sid))
			{
				mappingFileIdentifierTransformResult = MappingFileIdentifierTransformResult.Success;
				mappingFileIdentifier = sid.Value;
				ULS.SendTraceTag(21857803u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Successfully transformed encoded SID claim to mapping file identifier. Principal name: '{0}', Mapping file ID: '{1}'.", principalName, mappingFileIdentifier);
			}
			else if (SPSecurityGroupIdentifierUtility.TryGetSecurityIdentifierFromSidString(principalName, out sid))
			{
				mappingFileIdentifierTransformResult = MappingFileIdentifierTransformResult.Success;
				mappingFileIdentifier = sid.Value;
				ULS.SendTraceTag(21857804u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Received bare SID. No transformation to mapping file identifier required. Principal name: '{0}', Mapping file ID: '{1}'.", principalName, mappingFileIdentifier);
			}
			else
			{
				mappingFileIdentifierTransformResult = MappingFileIdentifierTransformResult.NotUsedInMappingFile;
				mappingFileIdentifier = string.Empty;
				ULS.SendTraceTag(21857805u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Skipping transformation of non-SID principal name. Principal name: '{0}'.", principalName);
			}
		}
		catch (Exception ex)
		{
			mappingFileIdentifierTransformResult = MappingFileIdentifierTransformResult.Failure;
			mappingFileIdentifier = string.Empty;
			ULS.SendTraceTag(21857806u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryTransformPrincipalNameToMappingFileIdentifier fails. Exception: '{0}'.", ex);
		}
		return mappingFileIdentifierTransformResult;
	}
}
