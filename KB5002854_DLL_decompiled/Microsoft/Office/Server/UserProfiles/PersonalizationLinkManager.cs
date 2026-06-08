using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalizationLinkManager : PrivacyItemManagerBase<PersonalizationLink>
{
	public override PrivacyPolicyItem DefaultPolicy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public PersonalizationLinkManager(UserProfile userProfile)
	{
	}

	internal override PersonalizationLink[] GetItemsFromPrivacyItemLoader(Microsoft.Office.Server.UserProfiles.PrivacyItemLoader privacyItemLoader, Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public PersonalizationLink Create(string strTitle, Uri uri)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
