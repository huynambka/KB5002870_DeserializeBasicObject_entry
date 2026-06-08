using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public abstract class AdminPostEventArgs : PostEventArgs
{
	private Guid[] _effectedItems;

	public Guid[] EffectedItems => _effectedItems;

	protected AdminPostEventArgs()
	{
	}

	public AdminPostEventArgs(Guid[] effectedItems)
	{
		_effectedItems = effectedItems;
	}
}
