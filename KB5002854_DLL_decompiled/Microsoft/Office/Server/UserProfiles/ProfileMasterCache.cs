using System;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class ProfileMasterCache
{
	public int CacheVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	[Obsolete("This property is no longer supported.")]
	public OrganizationProfileManager OrganizationProfileManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Microsoft.Office.Server.UserProfiles.ProfileTreeCache OrganizationTree
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileManager UserProfileManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Microsoft.Office.Server.UserProfiles.ProfileTreeCache UserTree
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Microsoft.Office.Server.UserProfiles.ProfileMasterCache GetProfileMasterCache(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.UserProfiles.ProfileMasterCache GetInstanceForProxy(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.UserProfiles.ProfileMasterCache GetProfileMasterCache()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.UserProfiles.ProfileMasterCache GetProfileMasterCache(SPServiceContext context)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Clear()
	{
	}

	public void UpdateSingleNode(ProfileBase profile)
	{
	}

	public Microsoft.Office.Server.UserProfiles.ProfileTreeNodeBase GetProfileTreeNodeForUser(long RecordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is no longer supported.")]
	public Microsoft.Office.Server.UserProfiles.ProfileTreeNodeOrganization GetProfileTreeNodeForOrganization(long RecordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Microsoft.Office.Server.UserProfiles.ProfileTree RetrieveProfileTree(string searchPattern, ProfileSearchFlags sFlags)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Microsoft.Office.Server.UserProfiles.ProfileTree RetrieveProfileTree(string searchPattern, ProfileSearchFlags sFlags, bool fRefresh)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
