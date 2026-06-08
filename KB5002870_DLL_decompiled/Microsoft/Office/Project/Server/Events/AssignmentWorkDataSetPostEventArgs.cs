using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class AssignmentWorkDataSetPostEventArgs : PostEventArgs
{
	private string _changexml;

	public string ChangeXml => _changexml;

	protected AssignmentWorkDataSetPostEventArgs()
	{
	}

	public AssignmentWorkDataSetPostEventArgs(string changexml)
	{
		_changexml = changexml;
	}
}
