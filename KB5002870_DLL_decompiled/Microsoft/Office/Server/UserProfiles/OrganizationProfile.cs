using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Obsolete("This class is no longer supported.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class OrganizationProfile : ProfileBase
{
	public override string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool HasChildren
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override Guid ID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsValid
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public OrganizationProfileValueCollection this[string propName]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public long MembersCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public OrganizationProfileManager OrganizationProfileManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override ProfileBase Parent
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal sealed override Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override ProfileManagerBase ProfileManagerBase
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override ProfileType ProfileType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override Uri PublicUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal sealed override UserProfileManager UserProfileManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal OrganizationProfile(long recordID)
	{
	}

	internal OrganizationProfile(OrganizationProfileManager objManager, long recordID)
	{
	}

	internal OrganizationProfile(OrganizationProfileManager objManager, UserProfileManager userManager, Guid guid)
	{
	}

	internal OrganizationProfile(OrganizationProfileManager objManager, UserProfileManager userManager, long recordID)
	{
	}

	internal OrganizationProfile(OrganizationProfileManager objManager, int profileSubtypeId, long recordID, string displayName, ProfileType parentType, long parentRecordId, int childrenCount)
	{
	}

	internal OrganizationProfile(OrganizationProfileManager objManager, UserProfileManager userManager, int profileSubtypeId, long recordID, Guid orgId, string displayName, ProfileType parentType, long parentRecordId, int childrenCount)
	{
	}

	internal string[] GetUsersAccountName(OrganizationMembershipType type)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal override int GetViewerRights()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override void RemoveProfile(long importExportId)
	{
	}

	internal override void BulkPropertiesUpdate(long importExportId, Hashtable properties, string profileId)
	{
	}

	public override ProfileValueCollectionBase GetProfileValueCollection(string propName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override bool IsProfileOwner(UserProfile possibleOwner)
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

	public override void Commit()
	{
	}

	public UserProfile[] GetImmediateMembers()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile[] GetLeaders()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile[] GetUsers(OrganizationMembershipType type)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void AddMember(string strAccountName, OrganizationMembershipType type)
	{
	}

	public void AddMember(long userRecordID, OrganizationMembershipType type)
	{
	}

	public void RemoveMember(string strAccountName)
	{
	}

	public void RemoveMember(long userRecordID)
	{
	}

	public OrganizationProfile[] GetChildren()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public OrganizationProfile[] GetSiblings()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public OrganizationProfile[] GetAncestors()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
