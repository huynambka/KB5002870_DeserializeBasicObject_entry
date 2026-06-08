using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PropertyGridCallbackEventArgs : EventArgs
{
	private string propertyId;

	private string newValue;

	private string oldValue;

	public string PropertyId => propertyId;

	public string OldValue => oldValue;

	public string NewValue => newValue;

	public PropertyGridCallbackEventArgs(string propertyId, string newValue, string oldValue)
	{
		this.propertyId = propertyId;
		this.newValue = newValue;
		this.oldValue = oldValue;
	}
}
