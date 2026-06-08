using System;
using System.Collections;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MemberGroupManager : ProfileManagerBase, IEnumerable
{
	public override long Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public MemberGroup this[long id]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal MemberGroupManager(UserProfileManager profileManager)
	{
	}

	internal MemberGroupManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal MemberGroupManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, bool ignorePrivacy, bool isWithinProfileSync)
	{
	}

	public MemberGroup CreateMemberGroup(Guid source, string displayName, string mailNickname, string description, string url, string sourceReference)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MemberGroup CreateMemberGroup(Guid source, long groupType, string displayName, string mailNickname, string description, string url, string sourceReference, string dataSource, byte[] sid, bool userCreated)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public MemberGroup GetMemberGroupBySourceAndSourceReference(Guid source, string sourceReference)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override IEnumerator GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method will be removed in future relases. Use the default IEnumerable implementation of GetEnumerator which now returns all groups.")]
	public IEnumerator GetEnumerator(bool includeAll, bool deltaImport)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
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

	internal override ProfileBase CreateProfileWithBulkProperties(long importExportId, string sourceReference, Hashtable properties)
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
