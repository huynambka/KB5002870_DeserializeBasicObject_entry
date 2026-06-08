using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001127 RID: 4391
	internal interface ISPFileStreamWriter : ISPFileStreamWriterInterop
	{
		// Token: 0x0600B046 RID: 45126
		void BindSqlCommand(SqlCommand cmd, SqlSession session);
	}
}
