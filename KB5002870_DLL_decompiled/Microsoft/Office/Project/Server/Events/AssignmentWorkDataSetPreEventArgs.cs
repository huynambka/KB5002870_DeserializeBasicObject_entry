using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class AssignmentWorkDataSetPreEventArgs : PreEventArgs
{
	private string _changexml;

	public string ChangeXml => _changexml;

	protected AssignmentWorkDataSetPreEventArgs()
	{
	}

	public AssignmentWorkDataSetPreEventArgs(string changexml)
	{
		_changexml = changexml;
	}
}
