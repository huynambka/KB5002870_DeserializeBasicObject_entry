using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal sealed class KeywordManagementUtility
{
	internal UserProfile m_userProfile;

	internal UserProfile CurrentUser
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal KeywordManagementUtility(UserProfile userProfile)
	{
	}

	internal string[] GetKeywordSuggestions(bool fRemoveExistingResponsibility, bool fRemoveExistingInterests)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string[] GetKeywordSuggestions(bool fRemoveExistingResponsibility, bool fRemoveExistingInterests, int numSuggestions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
