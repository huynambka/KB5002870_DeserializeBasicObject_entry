namespace Microsoft.SharePoint.Diagnostics;

internal class SqlEventFactory
{
	public virtual SqlExtendedEvent CreateEvent(string name, string package)
	{
		if (name == "module_end" && package == "sqlserver")
		{
			return new ModuleEnd();
		}
		if (name == "sql_statement_completed" && package == "sqlserver")
		{
			return new SqlStatementCompleted();
		}
		if (name == "rpc_completed" && package == "sqlserver")
		{
			return new RpcCompleted();
		}
		if (name == "sp_statement_completed" && package == "sqlserver")
		{
			return new SpStatementCompleted();
		}
		return null;
	}
}
