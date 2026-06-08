using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

public interface IProjectServerTransactionedSqlSession : IProjectServerSqlSession, IDisposable
{
	string TransactionName { get; }

	ISqlSession ISqlSession { get; }

	void CommitTransaction();
}
