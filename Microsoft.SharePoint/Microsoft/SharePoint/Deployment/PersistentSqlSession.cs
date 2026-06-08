using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001777 RID: 6007
	internal sealed class PersistentSqlSession : SqlSession, IDisposable
	{
		// Token: 0x0600F8FD RID: 63741 RVA: 0x00611D64 File Offset: 0x0060FF64
		public PersistentSqlSession(string connectionString, SqlPartitionKey partitionKey)
			: base(connectionString, partitionKey)
		{
		}

		// Token: 0x0600F8FE RID: 63742 RVA: 0x00611D6E File Offset: 0x0060FF6E
		public PersistentSqlSession(string connectionString, SqlSessionIdentity identity, SqlPartitionKey partitionKey)
			: base(connectionString, identity, partitionKey)
		{
		}

		// Token: 0x0600F8FF RID: 63743 RVA: 0x00611D79 File Offset: 0x0060FF79
		public PersistentSqlSession(string connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, SqlPartitionKey partitionKey)
			: base(connectionString, identity, minCmdTimeout, bindReqGuid, partitionKey)
		{
		}

		// Token: 0x0600F900 RID: 63744 RVA: 0x00611D88 File Offset: 0x0060FF88
		public PersistentSqlSession(string connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool isSqlAzure, SqlPartitionKey partitionKey)
			: base(connectionString, identity, minCmdTimeout, bindReqGuid, new bool?(isSqlAzure), partitionKey)
		{
		}

		// Token: 0x0600F901 RID: 63745 RVA: 0x00611D9E File Offset: 0x0060FF9E
		public PersistentSqlSession(SqlSession sqlSess)
			: base(sqlSess)
		{
		}

		// Token: 0x17004CF1 RID: 19697
		// (get) Token: 0x0600F902 RID: 63746 RVA: 0x00611DA7 File Offset: 0x0060FFA7
		protected override int MaximumRetryCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600F903 RID: 63747 RVA: 0x00611DAC File Offset: 0x0060FFAC
		public void Dispose()
		{
			if (!this.m_disposed)
			{
				GC.SuppressFinalize(this);
				try
				{
					if (this.m_connection != null)
					{
						this.m_connection.Close();
					}
				}
				finally
				{
					this.m_connection = null;
				}
				this.m_disposed = true;
			}
		}

		// Token: 0x0600F904 RID: 63748 RVA: 0x00611DFC File Offset: 0x0060FFFC
		public void ChangeToOriginalDatabase()
		{
			if (this.m_databaseName != null)
			{
				this.m_connection.ChangeDatabase(this.m_databaseName);
			}
		}

		// Token: 0x0600F905 RID: 63749 RVA: 0x00611E17 File Offset: 0x00610017
		protected override SqlConnection OpenConnection()
		{
			if (this.m_connection == null)
			{
				this.m_connection = base.OpenConnection();
				if (this.m_databaseName == null)
				{
					this.m_databaseName = this.m_connection.Database;
				}
			}
			return this.m_connection;
		}

		// Token: 0x0600F906 RID: 63750 RVA: 0x00611E4C File Offset: 0x0061004C
		protected override void CloseConnection(SqlConnection sqlConnection)
		{
		}

		// Token: 0x0600F907 RID: 63751 RVA: 0x00611E4E File Offset: 0x0061004E
		protected override void OnExecuteReader(ref CommandBehavior behavior)
		{
			base.OnExecuteReader(ref behavior);
			behavior &= ~CommandBehavior.CloseConnection;
		}

		// Token: 0x0600F908 RID: 63752 RVA: 0x00611E60 File Offset: 0x00610060
		protected override void LogException(Exception exception, SqlConnection sqlConnection)
		{
			SqlException ex = exception as SqlException;
			if (ex != null && ex.Number == 266)
			{
				return;
			}
			base.LogException(exception, sqlConnection);
		}

		// Token: 0x0600F909 RID: 63753 RVA: 0x00611E90 File Offset: 0x00610090
		protected override void LogException(Exception exception, SqlCommand sqlCommand)
		{
			SqlException ex = exception as SqlException;
			if (ex != null && ex.Number == 266)
			{
				return;
			}
			base.LogException(exception, sqlCommand);
		}

		// Token: 0x04009A77 RID: 39543
		private SqlConnection m_connection;

		// Token: 0x04009A78 RID: 39544
		private string m_databaseName;

		// Token: 0x04009A79 RID: 39545
		private bool m_disposed;
	}
}
