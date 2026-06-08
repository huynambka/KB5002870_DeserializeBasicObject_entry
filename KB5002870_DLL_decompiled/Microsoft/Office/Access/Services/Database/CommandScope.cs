using System;
using System.Data.SqlClient;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal abstract class CommandScope : MandatoryDisposeObject
{
	protected delegate void ExecuteReaderDelegate(SqlDataReader reader);

	protected int CommandTimeout = ApplicationHost.SessionHost.Settings.QueryTimeout;

	protected ElevatedConnectionScope m_connectionScope;

	private bool m_disposed;

	internal CommandScope(ElevatedConnectionScope connectionScope)
	{
		if ((m_connectionScope = connectionScope) == null)
		{
			throw new ArgumentNullException("connectionScope", "The connection scope cannot be null when opening a command scope.");
		}
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing && !m_disposed)
		{
			Revert();
		}
	}

	protected void RevertCallBack(IAsyncResult result)
	{
		SecureSqlCommand secureSqlCommand = (SecureSqlCommand)result.AsyncState;
		if (secureSqlCommand == null)
		{
			return;
		}
		try
		{
			secureSqlCommand.EndExecuteNonQuery(result);
		}
		catch (Exception ex)
		{
			m_connectionScope.ClearConnectionPool();
			ULS.SendExceptionTag(1861763u, ULSCat.msoulscat_ACCSRV_Database, ex, "An error occurred attempting to revert a command scope security context. The connection pool has been cleared.");
		}
		finally
		{
			m_connectionScope.Dispose();
			m_disposed = true;
		}
	}

	protected abstract void ExecuteReader(string script, ExecuteReaderDelegate readerDelegate);

	protected abstract void Revert();
}
