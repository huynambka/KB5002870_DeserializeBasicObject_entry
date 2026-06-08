using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal class UserUIDataSource
{
	public string UserIdentity { get; private set; }

	public string UserKey { get; private set; }

	public string UserFullName { get; private set; }

	public string Email { get; private set; }

	public string Sip { get; private set; }

	public string UserRemovalDescriptiveTextForUser => SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "RemoveUserLinkDescriptiveText", new object[0]), new object[1] { UserFullName }));

	public string ManagerRemovalDescriptiveTextForUser => SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "RemoveManagerLinkDescriptiveText", new object[0]), new object[1] { UserFullName }));

	public UserUIDataSource(string userIdentity, string userKey, string userFullName, string email, string sip)
	{
		UserIdentity = userIdentity;
		UserKey = userKey;
		UserFullName = userFullName;
		Email = email;
		Sip = sip;
		if (Email == null)
		{
			Email = "";
		}
		if (Sip == null)
		{
			Sip = "";
		}
	}
}
