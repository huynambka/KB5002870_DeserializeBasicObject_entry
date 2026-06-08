using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class Colleague : PrivacyItem
{
	public ColleagueGroupType GroupType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsAssistant
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsInWorkGroup
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int MySiteHostCompatibilityVersion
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

	public UserProfile Profile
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

	internal Colleague(UserProfile ownerProfile, UserProfile colleague, ColleagueGroupType groupType, string strGroup, bool isInWorkGroup, Privacy privacyLevel)
	{
	}

	internal Colleague(UserProfile ownerProfile, UserProfile colleague, long linkId, ColleagueGroupType groupType, string strGroup, bool isInWorkGroup, Privacy privacyLevel)
	{
	}

	public override void Delete()
	{
	}

	protected override void SetPropertyValues(SqlDataReader dataReader)
	{
	}

	internal static PrivacyPolicyItem GetPolicy(UserProfile ownerProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal override void AddCustomCommitFields(SqlCommand cmd)
	{
	}
}
