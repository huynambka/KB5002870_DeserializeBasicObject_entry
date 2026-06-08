using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FB3 RID: 8115
	internal static class SPWebLogoUtility
	{
		// Token: 0x06014040 RID: 81984 RVA: 0x007BF0A1 File Offset: 0x007BD2A1
		private static ULSCat GetULSCat()
		{
			return ULSCat.msoulscat_WSS_General;
		}

		// Token: 0x06014041 RID: 81985 RVA: 0x007BF0A8 File Offset: 0x007BD2A8
		internal static string CalculateSiteLogoBackgroundColor(string text)
		{
			ulong num = 3074457345618258791UL;
			if (!string.IsNullOrEmpty(text))
			{
				for (int i = 0; i < text.Length; i++)
				{
					num += (ulong)text[i];
					num *= 3074457345618258799UL;
				}
			}
			num %= (ulong)((long)SPWebLogoUtility.UnifiedColors.Length);
			return SPWebLogoUtility.UnifiedColors[(int)(checked((IntPtr)num))];
		}

		// Token: 0x06014042 RID: 81986 RVA: 0x007BF104 File Offset: 0x007BD304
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
			Guid guid;
			if (web.Site.GroupId != Guid.Empty)
			{
				guid = web.Site.GroupId;
			}
			else
			{
				guid = web.ID;
			}
			string text2 = null;
			if (guid != Guid.Empty)
			{
				text2 = guid.ToString("D");
			}
			return SPWebLogoUtility.CalculateSiteLogoBackgroundColor(text2);
		}

		// Token: 0x0400D1A8 RID: 53672
		private static readonly string[] UnifiedColors = new string[] { "#ee0410", "#da3b01", "#23874b", "#188387", "#0273eb", "#8151fd", "#d40ac7", "#e3068b", "#eb0e3e", "#757575" };

		// Token: 0x0400D1A9 RID: 53673
		private static readonly string DefaultAcronymString = string.Empty;
	}
}
