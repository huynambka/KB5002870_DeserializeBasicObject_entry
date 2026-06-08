using System;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.SocialData;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DeletedSocialTag : DeletedSocialData
{
	public Guid TermID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal DeletedSocialTag(UserProfile owner, Uri url, DateTime deletedTime, Guid termID)
	{
	}
}
