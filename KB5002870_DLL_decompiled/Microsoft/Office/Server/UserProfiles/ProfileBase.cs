using System;
using System.Collections;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ProfileBase
{
	internal Guid m_Guid;

	internal long m_RecordId;

	internal int m_ViewerRights;

	internal byte[] m_bSID;

	public UserProfileChangeToken CurrentChangeToken
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public abstract string DisplayName { get; set; }

	public virtual Guid ID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public abstract ProfileBase Parent { get; set; }

	internal abstract Guid PartitionID { get; }

	public abstract ProfileManagerBase ProfileManagerBase { get; }

	public ProfileSubtype ProfileSubtype
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	protected int ProfileSubtypeId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public abstract ProfileType ProfileType { get; }

	public ProfileSubtypePropertyManager Properties
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Uri PublicOrganizationViewUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public abstract Uri PublicUrl { get; }

	public long RecordId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal abstract UserProfileManager UserProfileManager { get; }

	public int ViewerRights
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public abstract ProfileValueCollectionBase GetProfileValueCollection(string propName);

	public abstract void Commit();

	public abstract bool IsProfileOwner(UserProfile possibleOwner);

	protected internal abstract int GetViewerRights();

	public abstract UserProfileChangeCollection GetChanges();

	public abstract UserProfileChangeCollection GetChanges(UserProfileChangeToken changeToken);

	public abstract UserProfileChangeCollection GetChanges(ProfileBaseChangeQuery changeQuery);

	internal abstract void BulkPropertiesUpdate(long importExportId, Hashtable properties, string profileId);

	internal abstract void RemoveProfile(long importExportId);

	internal static UserProfileChangeCollection GetChanges(ProfileManagerBase profileManager, int viewerRights, ProfileBaseChangeQuery changeQuery)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static ProfileBaseChange GetOneChange(ProfileManagerBase profileManager, SqlDataReader sqlRecords, bool restrictToColleagueProperties, bool loadProfile, ProfileBase profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfileChangeCollection GetChanges(ProfileManagerBase profileManager, int viewerRights, ProfileBaseChangeQuery changeQuery, bool restrictToColleagueChanges, bool fSortDescending, ProfileBase profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public byte[] SID()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool CheckEditPermission(UserProfile profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static ProfileSubtype GetProfileSubtype(ProfileSubtypeManager profileSubtypeManager, int profileSubtypeId, ProfileType profileType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
