using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IAlertUpdateHandler
{
	bool PreUpdate(SPAlert a, SPWeb web, bool newAlert, string properties);

	bool PostUpdate(SPAlert a, SPWeb web, bool newAlert, string properties);
}
