using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class ProfileManagerBase
{
	internal bool m_bIgnorePrivacy;

	public UserFormat AccountNameFormat
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public abstract long Count { get; }

	public UserProfileChangeToken CurrentChangeToken
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileSubtypePropertyManager DefaultProfileSubtypeProperties
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IgnoreUserPrivacy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsAppProfileAdmin
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsProfileAdmin
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsWithinProfileSync
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ProfileSubtypeManager ProfileSubtypeManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("PropertyCollection is replaced by ProfileSubtypePropertyManager. Use ProfilePropertyManager to retrieve proper ProfileSubtypePropertyManager.")]
	public PropertyCollection Properties
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("PropertyCollection is replaced by ProfileSubtypePropertyManager. Use ProfilePropertyManager to retrieve proper ProfileSubtypePropertyManager.")]
	public PropertyCollection PropertiesWithSection
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal PropertyDataTypeCollection PropertyDataTypes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.SiteContext SiteInfoObject
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy UserProfileApplicationProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ProfileManagerBase(SPServiceContext serviceContext)
	{
	}

	internal ProfileManagerBase(SPServiceContext serviceContext, bool ignorePrivacy)
	{
	}

	internal ProfileManagerBase(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal ProfileManagerBase(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, bool ignorePrivacy)
	{
	}

	internal ProfileManagerBase(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, bool ignorePrivacy, bool isWithinProfileSync)
	{
	}

	internal static bool CanManagePeople(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool CanManagePeople(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal abstract ProfileBase CreateProfileWithBulkProperties(long importExportId, string profileId, Hashtable properties);

	public abstract ProfileBase GetProfile(long recordId);

	internal abstract ProfileBase GetSafeProfile(SqlDataReader dr);

	public abstract void RemoveProfile(ProfileBase profile);

	public abstract UserProfileChangeCollection GetChanges();

	public abstract UserProfileChangeCollection GetChanges(UserProfileChangeToken changeToken);

	public abstract UserProfileChangeCollection GetChanges(ProfileBaseChangeQuery changeQuery);

	public virtual IEnumerator GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual IEnumerator GetEnumerator(long recordId, int pageSize)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public ProfileBase[] Search(string searchPattern)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public ProfileBase[] Search(string[] searchPattern)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public ProfileBase[] Search(string[] searchPattern, int nSubtypeId, bool? bDeleted)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is no longer supported.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public ProfileBase[] Search(OrganizationProfile org, string searchPattern)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is no longer supported.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public ProfileBase[] Search(OrganizationProfile org, string[] searchPattern)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public ProfileBase[] ResolveProfile(string searchPattern)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal virtual void PopulateProfiles(SqlDataReader dr, List<ProfileBase> profiles)
	{
	}
}
