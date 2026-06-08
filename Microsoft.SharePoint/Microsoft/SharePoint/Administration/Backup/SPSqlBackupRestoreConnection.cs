using System;
using System.Data.SqlClient;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CCE RID: 3278
	internal class SPSqlBackupRestoreConnection : IDisposable
	{
		// Token: 0x06008CEF RID: 36079 RVA: 0x003DE2E8 File Offset: 0x003DC4E8
		internal SPSqlBackupRestoreConnection(SafeSqlConnectionStringBuilder connectionStr)
		{
			this.m_ConnectionString = connectionStr;
			this.m_Connection = new SqlConnection();
		}

		// Token: 0x06008CF0 RID: 36080 RVA: 0x003DE304 File Offset: 0x003DC504
		internal SPSqlBackupRestoreConnection(string server, string database, string userid, string password)
		{
			this.m_ConnectionString = new SafeSqlConnectionStringBuilder();
			this.m_ConnectionString.DataSource = server;
			this.m_ConnectionString.InitialCatalog = database;
			if (userid == null || string.IsNullOrEmpty(userid))
			{
				this.m_ConnectionString.IntegratedSecurity = true;
			}
			else
			{
				this.m_ConnectionString.UserID = userid;
				this.m_ConnectionString.Password = password;
			}
			this.m_Connection = new SqlConnection();
		}

		// Token: 0x17002A42 RID: 10818
		// (get) Token: 0x06008CF1 RID: 36081 RVA: 0x003DE377 File Offset: 0x003DC577
		internal string ConnectionString
		{
			get
			{
				return this.m_ConnectionString.ToString();
			}
		}

		// Token: 0x06008CF2 RID: 36082 RVA: 0x003DE384 File Offset: 0x003DC584
		internal void LogConnectionString(SPBackupRestoreInformation info)
		{
			string text = this.m_ConnectionString.ToString();
			if (!string.IsNullOrEmpty(this.m_ConnectionString.Password))
			{
				text = text.Replace(this.m_ConnectionString.Password, "********");
			}
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlConnection", new object[] { text }));
		}

		// Token: 0x17002A43 RID: 10819
		// (get) Token: 0x06008CF3 RID: 36083 RVA: 0x003DE3E4 File Offset: 0x003DC5E4
		internal string MasterConnectionString
		{
			get
			{
				string text = this.m_ConnectionString.ToString();
				return new SafeSqlConnectionStringBuilder(text)
				{
					InitialCatalog = "master"
				}.ToString();
			}
		}

		// Token: 0x17002A44 RID: 10820
		// (get) Token: 0x06008CF4 RID: 36084 RVA: 0x003DE415 File Offset: 0x003DC615
		internal SqlConnection Connection
		{
			get
			{
				return this.m_Connection;
			}
		}

		// Token: 0x06008CF5 RID: 36085 RVA: 0x003DE41D File Offset: 0x003DC61D
		internal void AddHandler(SqlInfoMessageEventHandler handler)
		{
			this.m_Connection.InfoMessage += handler;
		}

		// Token: 0x06008CF6 RID: 36086 RVA: 0x003DE42C File Offset: 0x003DC62C
		internal void ConnectDatabase()
		{
			this.m_Connection.ConnectionString = this.ConnectionString;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					this.m_Connection.Open();
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06008CF7 RID: 36087 RVA: 0x003DE488 File Offset: 0x003DC688
		internal void Connect()
		{
			this.ConnectMaster();
		}

		// Token: 0x06008CF8 RID: 36088 RVA: 0x003DE490 File Offset: 0x003DC690
		internal void ConnectMaster()
		{
			this.m_Connection.ConnectionString = this.MasterConnectionString;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					this.m_Connection.Open();
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06008CF9 RID: 36089 RVA: 0x003DE4EC File Offset: 0x003DC6EC
		internal void Close()
		{
			if (this.m_Connection != null)
			{
				this.m_Connection.Close();
			}
		}

		// Token: 0x06008CFA RID: 36090 RVA: 0x003DE504 File Offset: 0x003DC704
		internal static string SqlCommandToString(SqlCommand cmd)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPResource.GetString("SqlCommand", new object[] { cmd.CommandText }));
			if (cmd.Parameters.Count > 0)
			{
				stringBuilder.Append(Environment.NewLine + "\t");
			}
			int num = cmd.Parameters.Count - 1;
			for (int i = 0; i < cmd.Parameters.Count; i++)
			{
				stringBuilder.AppendFormat("{0}={1}", cmd.Parameters[i], cmd.Parameters[i].Value);
				if (i != num)
				{
					stringBuilder.Append(", ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06008CFB RID: 36091 RVA: 0x003DE5C0 File Offset: 0x003DC7C0
		public void Dispose()
		{
			this.Close();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04004EC4 RID: 20164
		private SafeSqlConnectionStringBuilder m_ConnectionString;

		// Token: 0x04004EC5 RID: 20165
		private SqlConnection m_Connection;
	}
}
