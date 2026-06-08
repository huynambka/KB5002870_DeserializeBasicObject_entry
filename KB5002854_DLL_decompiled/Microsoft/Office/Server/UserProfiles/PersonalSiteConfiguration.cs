using System;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal class PersonalSiteConfiguration
{
	internal bool IsPersonalSiteMultipleLanguage
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SiteNameFormat PersonalSiteFormat
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string PersonalSiteInclusion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string PersonalSiteReaders
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal PersonalSiteConfiguration(Microsoft.Office.Server.Administration.UserProfileApplication application, Guid partitionID)
	{
	}

	internal void CommitPersonalSiteSettings(string strCanonicalMySitePortalUrl, string strInclusion, SiteNameFormat nameFormat, string strReaders, bool langOption)
	{
	}

	internal static Microsoft.Office.Server.UserProfiles.PersonalSiteConfiguration GetInstanceForProxy(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool MySiteSecondaryAdminFlightOn()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
