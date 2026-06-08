using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IExternalSecurityWeb
{
	void Init(SPSite spSite, SPWeb spWeb);

	string GetPermission();

	DateTime GetLastModified();

	bool GetAnonymousState();

	ExternalSecurityWebProperty[] GetProperties();
}
