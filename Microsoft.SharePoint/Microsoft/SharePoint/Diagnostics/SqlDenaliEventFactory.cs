using System;
using Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BD6 RID: 11222
	internal sealed class SqlDenaliEventFactory : SqlEventFactory
	{
		// Token: 0x0601B219 RID: 111129 RVA: 0x0095626C File Offset: 0x0095446C
		public override SqlExtendedEvent CreateEvent(string name, string package)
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
			if (name == "sql_batch_completed" && package == "sqlserver")
			{
				return new SqlBatchCompleted();
			}
			if (name == "sp_statement_completed" && package == "sqlserver")
			{
				return new SpStatementCompleted();
			}
			return null;
		}
	}
}
