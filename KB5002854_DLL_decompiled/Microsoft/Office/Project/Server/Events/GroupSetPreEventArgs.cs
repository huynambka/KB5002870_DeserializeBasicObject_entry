using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class GroupSetPreEventArgs : PreEventArgs
{
	private SecurityGroupsDataSet _groups;

	public SecurityGroupsDataSet GroupInformation => _groups;

	protected GroupSetPreEventArgs()
	{
	}

	public GroupSetPreEventArgs(SecurityGroupsDataSet groupInfo)
	{
		_groups = groupInfo;
	}
}
