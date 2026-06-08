using System;

namespace Microsoft.Office.Access.Services.Database;

[Serializable]
internal class SqlScriptBatchingException : Exception
{
	private Exception[] m_batchExceptions;

	public override string Message => "One or more errors occurred executing batches of a T-SQL script.";

	public Exception[] BatchExceptions => m_batchExceptions;

	public SqlScriptBatchingException(Exception[] batchExceptions)
	{
		m_batchExceptions = batchExceptions;
	}
}
