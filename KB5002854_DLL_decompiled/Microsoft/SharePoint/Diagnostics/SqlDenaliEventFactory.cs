using Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SqlDenaliEventFactory : SqlEventFactory
{
	public override SqlExtendedEvent CreateEvent(string name, string package)
	{
		if (name == "module_end" && package == "sqlserver")
		{
			return new Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.ModuleEnd();
		}
		if (name == "sql_statement_completed" && package == "sqlserver")
		{
			return new Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.SqlStatementCompleted();
		}
		if (name == "rpc_completed" && package == "sqlserver")
		{
			return new Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.RpcCompleted();
		}
		if (name == "sql_batch_completed" && package == "sqlserver")
		{
			return new SqlBatchCompleted();
		}
		if (name == "sp_statement_completed" && package == "sqlserver")
		{
			return new Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.SpStatementCompleted();
		}
		return null;
	}
}
