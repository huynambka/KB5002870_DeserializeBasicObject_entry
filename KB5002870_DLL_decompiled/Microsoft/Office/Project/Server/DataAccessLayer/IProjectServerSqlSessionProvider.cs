using System;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

public interface IProjectServerSqlSessionProvider
{
	void RunInNonTransactionedSession(Action<IProjectServerSqlSession> actionHandler);
}
