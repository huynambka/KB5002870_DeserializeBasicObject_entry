using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UpdatingPwaProjectEventArgs : PreEventArgs
{
	private Guid _projectUid;

	private SWPUpdateDataSet _projectDataSet;

	public Guid ProjectUid => _projectUid;

	public SWPUpdateDataSet DataSet => _projectDataSet;

	protected UpdatingPwaProjectEventArgs()
	{
	}

	public UpdatingPwaProjectEventArgs(Guid projectUid, SWPUpdateDataSet projectDataSet)
	{
		_projectUid = projectUid;
		_projectDataSet = projectDataSet;
	}
}
