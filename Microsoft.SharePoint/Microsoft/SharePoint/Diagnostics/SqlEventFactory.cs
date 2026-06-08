using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BD5 RID: 11221
	internal class SqlEventFactory
	{
		// Token: 0x0601B217 RID: 111127 RVA: 0x009561D4 File Offset: 0x009543D4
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
}
