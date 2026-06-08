using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030DE RID: 12510
	public abstract class SPContentDatabaseExtensionUpgradeAction : SPDatabaseAction
	{
		// Token: 0x17009B8E RID: 39822
		// (get) Token: 0x0601E444 RID: 123972 RVA: 0x00A78581 File Offset: 0x00A76781
		protected internal override ISqlSession SqlSession
		{
			get
			{
				return this.m_session;
			}
		}

		// Token: 0x0601E445 RID: 123973 RVA: 0x00A7858C File Offset: 0x00A7678C
		public override void Initialize(object upgradableObject, SPSequence sequence)
		{
			if (upgradableObject == null)
			{
				throw new ArgumentNullException("upgradableObject");
			}
			if (sequence == null)
			{
				throw new ArgumentNullException("sequence");
			}
			SPContentDatabase spcontentDatabase = upgradableObject as SPContentDatabase;
			if (spcontentDatabase == null)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "UpgradableObjectNotContentDatabase", new object[0]);
				base.Log.ErrorTag(3731532U, @string);
				throw new ArgumentException(@string);
			}
			this.m_session = TransactionalSqlSession.GetSession(spcontentDatabase.DatabaseConnectionString);
			base.Initialize(upgradableObject, sequence);
		}

		// Token: 0x0601E446 RID: 123974 RVA: 0x00A7860C File Offset: 0x00A7680C
		protected void RunCommand(string sqlCommandText)
		{
			if (this.m_session == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ActionNotInitialized", new object[0]));
			}
			using (SqlCommand sqlCommand = new SqlCommand(sqlCommandText))
			{
				try
				{
					sqlCommand.CommandType = CommandType.Text;
					this.SqlSession.ExecuteNonQuery(sqlCommand);
				}
				catch (Exception ex)
				{
					base.Log.ErrorTag(3731533U, "Exception running command for extension {0}.\nException: {1}\nSql Command: {2}", new object[]
					{
						base.GetType().FullName,
						ex.ToString(),
						sqlCommandText
					});
					throw;
				}
			}
		}

		// Token: 0x040192FE RID: 103166
		private ISqlSession m_session;
	}
}
