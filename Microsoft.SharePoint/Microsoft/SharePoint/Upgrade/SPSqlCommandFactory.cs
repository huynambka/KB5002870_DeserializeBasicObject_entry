using System;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030A0 RID: 12448
	internal static class SPSqlCommandFactory
	{
		// Token: 0x17009AD5 RID: 39637
		// (get) Token: 0x0601E210 RID: 123408 RVA: 0x00A6A768 File Offset: 0x00A68968
		internal static SPLog Log
		{
			get
			{
				return SPLog.GetInstance(typeof(SPSqlCommandFactory));
			}
		}

		// Token: 0x0601E211 RID: 123409 RVA: 0x00A6A77C File Offset: 0x00A6897C
		internal static SqlCommand Make(string sqlstrCmd)
		{
			SqlCommand sqlCommand = new SqlCommand(sqlstrCmd);
			SPSqlCommandFactory.SetTimeout(sqlCommand, 0);
			return sqlCommand;
		}

		// Token: 0x0601E212 RID: 123410 RVA: 0x00A6A798 File Offset: 0x00A68998
		private static void SetTimeout(SqlCommand sqlCommand, int nTimeout)
		{
			SPSqlCommandFactory.Log.VerboseTag(2459159U, string.Format(CultureInfo.InvariantCulture, "SqlCommand.CommandTimeout = {0}", new object[] { nTimeout }));
			sqlCommand.CommandTimeout = nTimeout;
		}
	}
}
