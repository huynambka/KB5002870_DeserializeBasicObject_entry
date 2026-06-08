using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public static class ServerResources
{
	public static string GetString(ResourceFileType fileType, string shortResourceName, CultureInfo culture)
	{
		CommonUtilities.ConfirmNotNull(culture, "culture");
		string text = null;
		return checked(fileType switch
		{
			ResourceFileType.CentralAdmin => SPUtility.GetLocalizedString("$Resources:cms," + shortResourceName + ";", (string)null, (uint)culture.LCID), 
			ResourceFileType.SiteAdmin => SPUtility.GetLocalizedString("$Resources:cmsadmin," + shortResourceName + ";", (string)null, (uint)culture.LCID), 
			ResourceFileType.Satellite => Resources.GetStringEx(shortResourceName, culture), 
			ResourceFileType.Templates => SPUtility.GetLocalizedString("$Resources:cmscore," + shortResourceName + ";", (string)null, (uint)culture.LCID), 
			ResourceFileType.STSTemplate => SPUtility.GetLocalizedString("$Resources:core," + shortResourceName + ";", (string)null, (uint)culture.LCID), 
			ResourceFileType.SearchAdmin => SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search," + shortResourceName + ";", (string)null, (uint)culture.LCID), 
			_ => throw new ArgumentOutOfRangeException("fileType"), 
		});
	}

	public static string GetBrandString(ResourceFileType fileType, string shortResourceName, CultureInfo culture)
	{
		CommonUtilities.ConfirmNotNull(culture, "culture");
		string text = null;
		if (fileType == ResourceFileType.Satellite)
		{
			return Resources.GetBrandStringEx(shortResourceName, culture);
		}
		throw new ArgumentOutOfRangeException("fileType");
	}
}
