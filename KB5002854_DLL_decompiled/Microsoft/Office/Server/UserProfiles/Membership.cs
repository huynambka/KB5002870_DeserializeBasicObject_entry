using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles.Cache;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class Membership : PrivacyItem
{
	public MembershipGroupType GroupType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public MemberGroup MembershipGroup
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override PrivacyPolicyItem Policy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected internal override Type ValidGroupEnumType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Membership(UserProfile ownerProfile, MemberGroup memberGroup, MembershipGroupType groupType, string groupName, Privacy privacyLevel)
	{
	}

	internal Membership(UserProfile ownerProfile, SqlDataReader reader)
	{
	}

	internal Membership(UserProfile ownerProfile, MemberGroup memberGroup, Microsoft.Office.Server.UserProfiles.Cache.UserMembershipData membershipData)
	{
	}

	protected override void SetPropertyValues(SqlDataReader dataReader)
	{
	}

	public override void Commit()
	{
	}

	public override void Delete()
	{
	}

	protected internal override void AddCustomCommitFields(SqlCommand cmd)
	{
	}
}
