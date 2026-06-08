using System;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001AFF RID: 6911
	internal class SPJsonWebSecurityTokenHelper
	{
		// Token: 0x06011318 RID: 70424 RVA: 0x006AB31C File Offset: 0x006A951C
		public static string GetSafeForLoggingTokenString(string tokenString)
		{
			string text = string.Empty;
			if (!string.IsNullOrWhiteSpace(tokenString))
			{
				int num = tokenString.LastIndexOf('.') + 1;
				if (-1 == num)
				{
					num = tokenString.Length;
				}
				text = tokenString.Substring(0, num);
			}
			return text;
		}
	}
}
