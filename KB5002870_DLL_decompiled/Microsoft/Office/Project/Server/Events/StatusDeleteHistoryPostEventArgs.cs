using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusDeleteHistoryPostEventArgs : PostEventArgs
{
	private Guid[] _transactionIDs;

	private Guid _managerID;

	public Guid ManagerID => _managerID;

	public Guid[] TransactionIDs => _transactionIDs;

	public StatusDeleteHistoryPostEventArgs()
	{
		_transactionIDs = null;
		_managerID = Guid.Empty;
	}

	public StatusDeleteHistoryPostEventArgs(Guid[] transactionIDs, Guid managerID)
	{
		_transactionIDs = transactionIDs;
		_managerID = managerID;
	}
}
