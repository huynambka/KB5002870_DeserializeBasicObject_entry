using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IPrivacyPolicyItem
{
	bool AllowPolicyOverride { get; }

	Privacy DefaultPrivacy { get; set; }

	string DisplayName { get; }

	PrivacyPolicy PrivacyPolicy { get; set; }

	bool UserOverridePrivacy { get; set; }

	void Commit();
}
