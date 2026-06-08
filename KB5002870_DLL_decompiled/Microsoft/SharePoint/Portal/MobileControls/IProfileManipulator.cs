using System;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal interface IProfileManipulator
{
	ProfilePropertyLoader ProfilePropertyLoader { get; }

	UserProfile ProfileLoaded { get; }

	UserProfile ProfileCurrentUser { get; }

	bool IsProfileOwner { get; }

	string GetProfileValue(string key);

	string GetProfileValue(UserProfile profile, string key);

	void SetProfileValue(string key, string value);

	void SetProfileValue(UserProfile profile, string key, string value);
}
