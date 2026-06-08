using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusDeleteHistoryPreEventArgs : PreEventArgs
{
	private Guid[] _transactionIDs;

	private Guid _managerID;

	public Guid ManagerID => _managerID;

	public Guid[] TransactionIDs => _transactionIDs;

	public StatusDeleteHistoryPreEventArgs()
	{
		_transactionIDs = null;
		_managerID = Guid.Empty;
	}

	public StatusDeleteHistoryPreEventArgs(Guid[] transactionIDs, Guid managerID)
	{
		_transactionIDs = transactionIDs;
		_managerID = managerID;
	}
}
