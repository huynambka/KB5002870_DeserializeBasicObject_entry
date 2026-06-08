using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.ApplicationPages;

[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ITimeBound
{
	bool Enabled { get; set; }

	void SetBound(DateTime start, DateTime end);
}
