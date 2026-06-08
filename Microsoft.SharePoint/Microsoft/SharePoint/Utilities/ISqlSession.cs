using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026F5 RID: 9973
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISqlSession : IDisposable
	{
		// Token: 0x06018024 RID: 98340
		int ExecuteNonQuery(SqlCommand command);

		// Token: 0x06018025 RID: 98341
		SqlDataReader ExecuteReader(SqlCommand command);

		// Token: 0x06018026 RID: 98342
		SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior);

		// Token: 0x06018027 RID: 98343
		void ExecuteScript(string path);

		// Token: 0x06018028 RID: 98344
		void ExecuteScript(string path, int commandTimeout);

		// Token: 0x06018029 RID: 98345
		void ExecuteScript(TextReader textReader, int commandTimeout);

		// Token: 0x0601802A RID: 98346
		void Commit();

		// Token: 0x0601802B RID: 98347
		void Rollback();

		// Token: 0x0601802C RID: 98348
		void ChangeToOriginalDatabase();
	}
}
