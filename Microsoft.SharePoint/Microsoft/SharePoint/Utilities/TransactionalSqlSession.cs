using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200270D RID: 9997
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class TransactionalSqlSession : SqlSession, ISqlSession, IDisposable
	{
		// Token: 0x060181BB RID: 98747 RVA: 0x0091B360 File Offset: 0x00919560
		public TransactionalSqlSession(string connectionString, SqlPartitionKey partKey)
			: base(connectionString, SqlSessionIdentity.Process, partKey)
		{
		}

		// Token: 0x060181BC RID: 98748 RVA: 0x0091B388 File Offset: 0x00919588
		public TransactionalSqlSession(string connectionString, SPFeatureId qosFeatureId, bool? isSqlAzure = null)
			: base(connectionString, qosFeatureId, isSqlAzure)
		{
		}

		// Token: 0x060181BD RID: 98749 RVA: 0x0091B3B0 File Offset: 0x009195B0
		private TransactionalSqlSession(string connectionString, bool allowCommit, string transactionName, IsolationLevel isolationLevel, SqlSessionIdentity identity, SqlPartitionKey partKey = null, bool? isSqlAzure = null, SPFeatureId qosFeatureId = SPFeatureId.SPDatabase_Unknown)
			: base(connectionString, identity, 0, true, isSqlAzure, qosFeatureId, partKey)
		{
			this.m_allowCommit = allowCommit;
			if (!string.IsNullOrWhiteSpace(transactionName))
			{
				this.m_transactionName = transactionName;
			}
			this.m_isolationLevel = isolationLevel;
		}

		// Token: 0x060181BE RID: 98750 RVA: 0x0091B40C File Offset: 0x0091960C
		public new static TransactionalSqlSession GetSession(string connectionString)
		{
			return TransactionalSqlSession.GetSession(connectionString, true, null, IsolationLevel.ReadCommitted, SqlSessionIdentity.Process, null, SPFeatureId.SPDatabase_Unknown);
		}

		// Token: 0x060181BF RID: 98751 RVA: 0x0091B434 File Offset: 0x00919634
		public new static TransactionalSqlSession GetSession(string connectionString, SqlSessionIdentity identity)
		{
			return TransactionalSqlSession.GetSession(connectionString, true, null, IsolationLevel.ReadCommitted, identity, null, SPFeatureId.SPDatabase_Unknown);
		}

		// Token: 0x060181C0 RID: 98752 RVA: 0x0091B45C File Offset: 0x0091965C
		public static TransactionalSqlSession GetSession(string connectionString, bool allowCommit, SPFeatureId qosFeatureId = SPFeatureId.SPDatabase_Unknown)
		{
			return TransactionalSqlSession.GetSession(connectionString, allowCommit, null, IsolationLevel.ReadCommitted, SqlSessionIdentity.Process, null, qosFeatureId);
		}

		// Token: 0x060181C1 RID: 98753 RVA: 0x0091B484 File Offset: 0x00919684
		public static TransactionalSqlSession GetSession(string connectionString, bool allowCommit, string transactionName, IsolationLevel isolationLevel)
		{
			return TransactionalSqlSession.GetSession(connectionString, allowCommit, transactionName, isolationLevel, SqlSessionIdentity.Process, null, SPFeatureId.SPDatabase_Unknown);
		}

		// Token: 0x060181C2 RID: 98754 RVA: 0x0091B4A6 File Offset: 0x009196A6
		public static TransactionalSqlSession GetSession(SqlSession session, bool allowCommit, string transactionName, IsolationLevel isolationLevel)
		{
			return TransactionalSqlSession.GetSession(session.ConnectionString, allowCommit, transactionName, isolationLevel, SqlSessionIdentity.Process, new bool?(session.IsSqlAzure), SPFeatureId.SPDatabase_Unknown);
		}

		// Token: 0x060181C3 RID: 98755 RVA: 0x0091B4C4 File Offset: 0x009196C4
		private static TransactionalSqlSession GetSession(string connectionString, bool allowCommit, string transactionName, IsolationLevel isolationLevel, SqlSessionIdentity identity, bool? isSqlAzure = null, SPFeatureId qosFeatureId = SPFeatureId.SPDatabase_Unknown)
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
			string text = sqlConnectionStringBuilder.ApplicationName;
			if (text.Length + "+TSS".Length > 128)
			{
				text = text.Substring(0, 0);
			}
			sqlConnectionStringBuilder.ApplicationName = text + "+TSS";
			return new TransactionalSqlSession(sqlConnectionStringBuilder.ToString(), allowCommit, transactionName, isolationLevel, identity, null, isSqlAzure, qosFeatureId);
		}

		// Token: 0x060181C4 RID: 98756 RVA: 0x0091B528 File Offset: 0x00919728
		public void Commit()
		{
			if (this.m_allowCommit)
			{
				try
				{
					if (this.m_transaction != null)
					{
						this.m_transaction.Commit();
						this.m_transaction.Dispose();
						this.m_transaction = null;
						this._CloseConnection();
						this.m_connection = null;
					}
				}
				catch (Exception ex)
				{
					this.LogException(ex, this.m_connection);
					throw;
				}
			}
		}

		// Token: 0x060181C5 RID: 98757 RVA: 0x0091B594 File Offset: 0x00919794
		public void Rollback()
		{
			try
			{
				if (this.m_transaction != null)
				{
					if (this.m_transaction.Connection != null)
					{
						this.m_transaction.Rollback(this.m_transactionName);
					}
					else
					{
						try
						{
							if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High))
							{
								ULS.SendTraceTag(927711U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Skipping rollback for '{0}'! Transaction object has null Connection property (which usually means the transaction was rolledback by SQL Server). ConnectionString: '{1}'\r\n ConnectionState: {2} ConnectionTimeout: {3}", new object[]
								{
									this.m_transactionName,
									SqlSession.GetConnectionStringForLogging(this.m_connection.ConnectionString),
									this.m_connection.State,
									this.m_connection.ConnectionTimeout
								}) });
							}
						}
						catch
						{
						}
					}
				}
			}
			finally
			{
				try
				{
					if (this.m_transaction != null)
					{
						this.m_transaction.Dispose();
					}
				}
				finally
				{
					this.m_transaction = null;
				}
				try
				{
					this._CloseConnection();
				}
				finally
				{
					this.m_connection = null;
				}
			}
		}

		// Token: 0x060181C6 RID: 98758 RVA: 0x0091B6C0 File Offset: 0x009198C0
		public void Dispose()
		{
			if (!this.m_IsDisposed)
			{
				this.m_IsDisposed = true;
				GC.SuppressFinalize(this);
				try
				{
					if (this.m_transaction != null)
					{
						this.m_transaction.Dispose();
					}
				}
				finally
				{
					this.m_transaction = null;
				}
				try
				{
					this._CloseConnection();
				}
				finally
				{
					this.m_connection = null;
				}
			}
		}

		// Token: 0x060181C7 RID: 98759 RVA: 0x0091B72C File Offset: 0x0091992C
		public void ChangeToOriginalDatabase()
		{
			if (this.m_databaseName != null)
			{
				this.m_connection.ChangeDatabase(this.m_databaseName);
			}
		}

		// Token: 0x060181C8 RID: 98760 RVA: 0x0091B747 File Offset: 0x00919947
		internal void ChangeToDatabase(string dbName)
		{
			this.m_connection.ChangeDatabase(dbName);
		}

		// Token: 0x060181C9 RID: 98761 RVA: 0x0091B778 File Offset: 0x00919978
		protected override SqlConnection OpenConnection()
		{
			if (this.m_connection == null)
			{
				if (this.m_transaction != null)
				{
					this.m_transaction.Dispose();
					this.m_transaction = null;
				}
				this.RetrySqlConnectionInitialization(delegate(SqlConnection connection)
				{
					this.m_transaction = connection.BeginTransaction(this.m_isolationLevel, this.m_transactionName);
					this.m_connection = connection;
				});
				if (this.m_databaseName == null)
				{
					this.m_databaseName = this.m_connection.Database;
				}
			}
			if (this.m_transaction == null)
			{
				throw new InvalidOperationException("The transaction must have been opened by the connection.");
			}
			return this.m_connection;
		}

		// Token: 0x060181CA RID: 98762 RVA: 0x0091B7F4 File Offset: 0x009199F4
		private void RetrySqlConnectionInitialization(Action<SqlConnection> initializer)
		{
			int num = 0;
			for (;;)
			{
				SqlConnection sqlConnection = base.OpenConnection();
				try
				{
					initializer(sqlConnection);
					break;
				}
				catch (Exception ex)
				{
					this.LogException(ex, sqlConnection);
					sqlConnection.Close();
					if (num >= this.MaximumRetryCount || !this.IsTransientSqlException(ex))
					{
						throw;
					}
				}
				num++;
			}
		}

		// Token: 0x060181CB RID: 98763 RVA: 0x0091B850 File Offset: 0x00919A50
		private bool IsTransientSqlException(Exception exception)
		{
			SqlException ex = exception as SqlException;
			return ex != null && (ex.Number == 233 || this.ShouldRetryForException(ex));
		}

		// Token: 0x060181CC RID: 98764 RVA: 0x0091B87F File Offset: 0x00919A7F
		private void _CloseConnection()
		{
			if (this.m_connection != null)
			{
				this.m_connection.Close();
				this.m_connection = null;
			}
		}

		// Token: 0x060181CD RID: 98765 RVA: 0x0091B89B File Offset: 0x00919A9B
		protected override void CloseConnection(SqlConnection sqlConnection)
		{
		}

		// Token: 0x060181CE RID: 98766 RVA: 0x0091B89D File Offset: 0x00919A9D
		protected override void OnExecuteReader(ref CommandBehavior behavior)
		{
			if ((behavior & CommandBehavior.CloseConnection) != CommandBehavior.Default)
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x060181CF RID: 98767 RVA: 0x0091B8AC File Offset: 0x00919AAC
		protected override void OnPreExecuteCommand(SqlCommand command)
		{
			if (this.m_connection == null)
			{
				throw new InvalidOperationException("The connection must be opened before OnPreExecuteCommand is called.");
			}
			command.Transaction = this.m_transaction;
			base.OnPreExecuteCommand(command);
		}

		// Token: 0x060181D0 RID: 98768 RVA: 0x0091B8D4 File Offset: 0x00919AD4
		protected override SqlBulkCopy CreateSqlBulkCopy(SqlConnection sqlConnection, SqlBulkCopyOptions bulkCopyOptions)
		{
			return new SqlBulkCopy(sqlConnection, bulkCopyOptions, this.m_transaction);
		}

		// Token: 0x0400F54B RID: 62795
		private SqlTransaction m_transaction;

		// Token: 0x0400F54C RID: 62796
		private string m_transactionName = "DefaultTransactionName";

		// Token: 0x0400F54D RID: 62797
		private IsolationLevel m_isolationLevel = IsolationLevel.ReadCommitted;

		// Token: 0x0400F54E RID: 62798
		private bool m_allowCommit = true;

		// Token: 0x0400F54F RID: 62799
		private SqlConnection m_connection;

		// Token: 0x0400F550 RID: 62800
		private string m_databaseName;

		// Token: 0x0400F551 RID: 62801
		private bool m_IsDisposed;
	}
}
