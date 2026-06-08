using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IApplyAbleFilter
{
	bool FilterConfigured { get; }

	bool FilterConnected { get; }

	void SaveCurrentChoicesAsPersonalized();
}
