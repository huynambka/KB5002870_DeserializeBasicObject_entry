using System;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.WebControls
{
	// Token: 0x02000D71 RID: 3441
	internal static class CalendarUserInfo
	{
		// Token: 0x0600946E RID: 37998 RVA: 0x003FB298 File Offset: 0x003F9498
		internal static string GetUserObjectJSON(SPPrincipal principal)
		{
			SPUser spuser = principal as SPUser;
			return string.Format(CultureInfo.InvariantCulture, "{{id:'{0}',loginName:'{1}',displayName:'{2}',email:'{3}'}}", new object[]
			{
				principal.ID,
				SPHttpUtility.EcmaScriptStringLiteralEncode(principal.LoginName),
				SPHttpUtility.EcmaScriptStringLiteralEncode(principal.Name),
				(spuser != null) ? SPHttpUtility.EcmaScriptStringLiteralEncode(spuser.Email) : string.Empty
			});
		}

		// Token: 0x0600946F RID: 37999 RVA: 0x003FB308 File Offset: 0x003F9508
		internal static string GenerateJSON(bool postBack)
		{
			StringBuilder stringBuilder = new StringBuilder("{");
			SPWeb web = SPContext.Current.Web;
			if (!postBack && web != null)
			{
				try
				{
					int? value = SPRequestParameterUtility.GetValue<int?>(HttpContext.Current.Request, "AccountId");
					if (value != null)
					{
						SPUser byIDNoThrow = web.AllUsers.GetByIDNoThrow(value.Value);
						if (byIDNoThrow != null)
						{
							stringBuilder.Append("selected:");
							stringBuilder.Append(CalendarUserInfo.GetUserObjectJSON(byIDNoThrow));
						}
					}
				}
				catch (FormatException)
				{
				}
			}
			SPUser currentUser = web.CurrentUser;
			if (currentUser != null)
			{
				if (stringBuilder.Length > 1)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("current:");
				stringBuilder.Append(CalendarUserInfo.GetUserObjectJSON(currentUser));
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x04005280 RID: 21120
		private const string PEOPLE_USER_INFO = "{{id:'{0}',loginName:'{1}',displayName:'{2}',email:'{3}'}}";
	}
}
