using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class GroupCreatePreEventArgs : PreEventArgs
{
	private SecurityGroupsDataSet _groups;

	public SecurityGroupsDataSet GroupInformation => _groups;

	protected GroupCreatePreEventArgs()
	{
	}

	public GroupCreatePreEventArgs(SecurityGroupsDataSet groupInfo)
	{
		_groups = groupInfo;
	}
}
