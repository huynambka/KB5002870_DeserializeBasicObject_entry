using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002055 RID: 8277
	internal static class SPFileExtensionUtil
	{
		// Token: 0x060145CF RID: 83407 RVA: 0x007E08A9 File Offset: 0x007DEAA9
		public static bool IsValidFileType(string str)
		{
			return Regex.IsMatch(str, "^[a-zA-Z0-9_~-]+$", RegexOptions.Compiled);
		}

		// Token: 0x060145D0 RID: 83408 RVA: 0x007E08B8 File Offset: 0x007DEAB8
		public static string NormalizeFileType(string str)
		{
			string text = str.TrimStart(new char[] { '.' });
			return text.ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x060145D1 RID: 83409 RVA: 0x007E08E8 File Offset: 0x007DEAE8
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public static void ValidateInputExtension(string extension)
		{
			bool flag = true;
			string text = string.Empty;
			if (extension.Length > 128)
			{
				flag = false;
				text = SPResource.GetString("BlockedTypeTooLong", new object[] { extension.Length, 128 });
			}
			if (!SPFileExtensionUtil.IsValidFileType(extension))
			{
				flag = false;
				text = SPResource.GetString("BlockedTypeInvalid", new object[0]);
			}
			if (!flag)
			{
				throw new ArgumentException(text);
			}
		}

		// Token: 0x060145D2 RID: 83410 RVA: 0x007E0960 File Offset: 0x007DEB60
		public static List<string> GetDefaultWebFileExtensionList()
		{
			return new List<string> { "aspx", "master", "xap", "swf", "jar", "asmx", "ascx", "xsf", "htc" };
		}

		// Token: 0x0400D51D RID: 54557
		public const int MaximumNumOfStoredExtensions = 1024;

		// Token: 0x0400D51E RID: 54558
		public const int MaximumExtensionLength = 128;
	}
}
