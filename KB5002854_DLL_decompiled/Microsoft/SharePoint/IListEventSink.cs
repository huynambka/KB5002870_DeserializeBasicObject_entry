using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Obsolete("Use V3 style events")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IListEventSink
{
	void OnEvent(SPListEvent listEvent);
}
