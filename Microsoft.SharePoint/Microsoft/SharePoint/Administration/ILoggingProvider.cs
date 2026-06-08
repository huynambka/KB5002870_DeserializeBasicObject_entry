using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200068D RID: 1677
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface ILoggingProvider
	{
		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x06004218 RID: 16920
		string TableName { get; }

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06004219 RID: 16921
		// (set) Token: 0x0600421A RID: 16922
		byte RetentionPeriod { get; set; }

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x0600421B RID: 16923
		IList<SPColumnDefinition> Columns { get; }

		// Token: 0x0600421C RID: 16924
		void OnProvisioning();

		// Token: 0x0600421D RID: 16925
		void OnUnprovisioning();

		// Token: 0x0600421E RID: 16926
		int ExecuteNonQuery(SqlCommand command);

		// Token: 0x0600421F RID: 16927
		SqlDataReader ExecuteReader(SqlCommand command);

		// Token: 0x06004220 RID: 16928
		void CreateTable(string tableName, IList<SPColumnDefinition> columnDefs);

		// Token: 0x06004221 RID: 16929
		void WriteDataRowToServer(string tableName, IList<SPColumnDefinition> columns, DateTime logTime, string machineName, params object[] row);
	}
}
