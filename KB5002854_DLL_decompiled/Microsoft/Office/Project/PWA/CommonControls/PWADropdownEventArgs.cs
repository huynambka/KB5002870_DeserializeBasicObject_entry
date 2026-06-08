using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PWADropdownEventArgs : EventArgs
{
	private PWADropdownItem _item;

	private object _dataitem;

	public PWADropdownItem Item => _item;

	public object DataItem => _dataitem;

	public PWADropdownEventArgs()
	{
		_item = null;
		_dataitem = null;
	}

	public PWADropdownEventArgs(PWADropdownItem item, object dataitem)
		: this()
	{
		_item = item;
		_dataitem = dataitem;
	}
}
