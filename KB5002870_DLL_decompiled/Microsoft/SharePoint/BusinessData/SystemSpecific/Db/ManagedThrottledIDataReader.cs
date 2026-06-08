using System.Data;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Throttle;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

internal class ManagedThrottledIDataReader : ThrottledIDataReader
{
	private DbConnectionManager manager;

	private IDbConnection dbConnection;

	private bool explicitlyManaged;

	private IDbCommand command;

	private bool disposed;

	private bool managerConnectionClosed;

	public ManagedThrottledIDataReader(IDataReader dataReader, ILoadController loadController, IConnectionManager connectionManager, IDbConnection connection, bool connectionExplicitlyManaged, IDbCommand dbCommand)
		: base(dataReader, loadController)
	{
		manager = connectionManager as DbConnectionManager;
		dbConnection = connection;
		explicitlyManaged = connectionExplicitlyManaged;
		command = dbCommand;
		disposed = false;
	}

	public override void Close()
	{
		if (!managerConnectionClosed && !explicitlyManaged)
		{
			manager.CloseConnection(dbConnection);
			managerConnectionClosed = true;
		}
		base.Close();
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (!disposed)
			{
				if (!managerConnectionClosed && !explicitlyManaged)
				{
					manager.DecrementConnectionCounter();
				}
				if (disposing)
				{
					command.Dispose();
					command = null;
					disposed = true;
				}
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
