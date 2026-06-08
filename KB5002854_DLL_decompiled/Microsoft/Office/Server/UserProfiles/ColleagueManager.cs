using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ColleagueManager : PrivacyItemManagerBase<Colleague>
{
	internal const string FollowPersonQuery = "FollowPerson";

	public override PrivacyPolicyItem DefaultPolicy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Colleague this[UserProfile userProfile]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int MySiteHostCompatibilityVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ColleagueManager(UserProfile userProfile)
	{
	}

	internal override Colleague[] GetItemsFromPrivacyItemLoader(Microsoft.Office.Server.UserProfiles.PrivacyItemLoader privacyItemLoader, Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override StringCollection GetGroupList()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal override void ModifyDataTable(DataTable dataTable)
	{
	}

	protected internal override void ModifyDataRow(DataRow dataRow, Colleague privacyItem)
	{
	}

	protected internal override object RepresentedObjectUniqueIdentifier(Colleague item)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal override bool RepresentedObjectEquals(Colleague item1, Colleague item2)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetUserProfileForColleague(Colleague colleague)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Colleague Create(UserProfile colleague, ColleagueGroupType colleagueGroupType, string strGroup, bool isInWorkgroup, Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Colleague CreateWithoutEmailNotification(UserProfile colleague, ColleagueGroupType colleagueGroupType, string strGroup, bool isInWorkgroup, Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsColleague(Guid userId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsColleague(long recordID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Hashtable GetSuggestionsFromEmail(List<string> emails)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Hashtable GetSuggestionsFromMemberships()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile[] GetColleaguesOfColleagues()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile[] GetCommonColleagues()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile[] GetCommonColleagues(int? mySiteHostCompatibilityVersion = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
