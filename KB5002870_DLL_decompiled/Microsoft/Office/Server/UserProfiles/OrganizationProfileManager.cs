using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Obsolete("This class is no longer supported.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class OrganizationProfileManager : ProfileManagerBase
{
	public override long Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public OrganizationProfile RootOrganization
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal OrganizationProfileManager()
	{
	}

	internal OrganizationProfileManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal OrganizationProfileManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, bool ignorePrivacy, bool isWithinProfileSync)
	{
	}

	[Obsolete("ServerContext parameter is obsolete, use SPServiceContext instead.")]
	public OrganizationProfileManager(ServerContext serverContext)
	{
	}

	public OrganizationProfileManager(SPServiceContext serviceContext)
	{
	}

	public override ProfileBase GetProfile(long recordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override ProfileBase GetSafeProfile(SqlDataReader dr)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void RemoveProfile(ProfileBase profile)
	{
	}

	internal override ProfileBase CreateProfileWithBulkProperties(long importExportId, string profileId, Hashtable properties)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal OrganizationProfile[] GetRootOrganizations(bool includeUserRooted)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Dictionary<Guid, OrganizationProfile> GetBulkOrganizationProfileByUserID(List<long> userRecordList, out Dictionary<object, List<Guid>> userOrgMapping)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public OrganizationProfile CreateOrganizationProfile(ProfileSubtype subtype, ProfileBase parentProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void RemoveOrganizationProfile(long recordID)
	{
	}

	public OrganizationProfile GetOrganizationProfile(long recordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal OrganizationProfile GetOrganizationProfile(Guid orgID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override UserProfileChangeCollection GetChanges()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override UserProfileChangeCollection GetChanges(UserProfileChangeToken changeToken)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override UserProfileChangeCollection GetChanges(ProfileBaseChangeQuery changeQuery)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
