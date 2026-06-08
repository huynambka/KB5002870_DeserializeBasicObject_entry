using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidGridInputValue : Exception
{
	private string _BadValue;

	public string BadValue => _BadValue;

	public InvalidGridInputValue(string badval, string msg)
		: base(msg)
	{
		_BadValue = badval;
	}
}
