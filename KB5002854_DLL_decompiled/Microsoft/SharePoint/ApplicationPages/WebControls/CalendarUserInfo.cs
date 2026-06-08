using System;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.WebControls;

internal static class CalendarUserInfo
{
	private const string PEOPLE_USER_INFO = "{{id:'{0}',loginName:'{1}',displayName:'{2}',email:'{3}'}}";

	internal static string GetUserObjectJSON(SPPrincipal principal)
	{
		SPUser sPUser = principal as SPUser;
		return string.Format(CultureInfo.InvariantCulture, "{{id:'{0}',loginName:'{1}',displayName:'{2}',email:'{3}'}}", principal.ID, SPHttpUtility.EcmaScriptStringLiteralEncode(principal.LoginName), SPHttpUtility.EcmaScriptStringLiteralEncode(principal.Name), (sPUser != null) ? SPHttpUtility.EcmaScriptStringLiteralEncode(sPUser.Email) : string.Empty);
	}

	internal static string GenerateJSON(bool postBack)
	{
		StringBuilder stringBuilder = new StringBuilder("{");
		SPWeb web = SPContext.Current.Web;
		if (!postBack && web != null)
		{
			try
			{
				int? value = SPRequestParameterUtility.GetValue<int?>(HttpContext.Current.Request, "AccountId");
				if (value.HasValue)
				{
					SPUser byIDNoThrow = web.AllUsers.GetByIDNoThrow(value.Value);
					if (byIDNoThrow != null)
					{
						stringBuilder.Append("selected:");
						stringBuilder.Append(GetUserObjectJSON(byIDNoThrow));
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
			stringBuilder.Append(GetUserObjectJSON(currentUser));
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}
}
