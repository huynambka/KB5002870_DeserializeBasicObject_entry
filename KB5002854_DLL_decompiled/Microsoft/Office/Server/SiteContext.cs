using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server;

internal class SiteContext
{
	public const string SharedImagePathRelativeToSite = "_layouts/images/";

	public static Microsoft.Office.Server.SiteContext Current
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal CultureInfo SiteCulture
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal CultureInfo SiteUICulture
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SiteContext(SPServiceContext serviceContext)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal SiteContext(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy)
	{
	}

	internal static bool IsMySiteUrl(string currentSiteUrl, string mySitePortalUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
