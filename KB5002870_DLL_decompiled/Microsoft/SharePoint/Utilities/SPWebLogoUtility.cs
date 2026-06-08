using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class SPWebLogoUtility
{
	private static readonly string[] UnifiedColors = new string[10] { "#ee0410", "#da3b01", "#23874b", "#188387", "#0273eb", "#8151fd", "#d40ac7", "#e3068b", "#eb0e3e", "#757575" };

	private static readonly string DefaultAcronymString = string.Empty;

	private static ULSCat GetULSCat()
	{
		return ULSCat.msoulscat_WSS_General;
	}

	internal static string CalculateSiteLogoBackgroundColor(string text)
	{
		ulong num = 3074457345618258791uL;
		if (!string.IsNullOrEmpty(text))
		{
			for (int i = 0; i < text.Length; i++)
			{
				num += text[i];
				num *= 3074457345618258799L;
			}
		}
		num %= (ulong)UnifiedColors.Length;
		return UnifiedColors[num];
	}

	internal static string CalculateSiteLogoBackgroundColor(SPWeb web)
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			string text = (string)web.AllProperties["ThemePrimary"];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		Guid guid = ((!(web.Site.GroupId != Guid.Empty)) ? web.ID : web.Site.GroupId);
		string text2 = null;
		if (guid != Guid.Empty)
		{
			text2 = guid.ToString("D");
		}
		return CalculateSiteLogoBackgroundColor(text2);
	}
}
