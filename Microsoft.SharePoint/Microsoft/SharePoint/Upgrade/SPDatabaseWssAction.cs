using System;
using System.IO;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030B6 RID: 12470
	internal abstract class SPDatabaseWssAction : SPDatabaseAction, ISchemaUpgradeAction
	{
		// Token: 0x17009B5F RID: 39775
		// (get) Token: 0x0601E3BD RID: 123837 RVA: 0x00A77914 File Offset: 0x00A75B14
		protected string ConnectionString
		{
			get
			{
				return this.DatabaseWssSequence.ConnectionString;
			}
		}

		// Token: 0x17009B60 RID: 39776
		// (get) Token: 0x0601E3BE RID: 123838 RVA: 0x00A77924 File Offset: 0x00A75B24
		protected internal override ISqlSession SqlSession
		{
			get
			{
				if (this.m_sqlSession == null)
				{
					TransactionalSqlSession transactionalSqlSession = this.DatabaseWssSequence.CreateTransactionalSession();
					transactionalSqlSession.ConnectionTimeout = 60;
					this.m_sqlSession = transactionalSqlSession;
				}
				return this.m_sqlSession;
			}
		}

		// Token: 0x17009B61 RID: 39777
		// (get) Token: 0x0601E3BF RID: 123839 RVA: 0x00A7795A File Offset: 0x00A75B5A
		protected SPDatabaseWssSequence DatabaseWssSequence
		{
			get
			{
				if (this.m_sequence == null)
				{
					this.m_sequence = base.SPSequence as SPDatabaseWssSequence;
				}
				return this.m_sequence;
			}
		}

		// Token: 0x0601E3C0 RID: 123840 RVA: 0x00A7797B File Offset: 0x00A75B7B
		internal void ExecuteDataDefinitionMethod(SqlSession sqlSession, string sqlscript)
		{
			SPDatabaseSequence.ExecuteDataDefinitionMethodCore(sqlSession, null, sqlscript, this.DatabaseWssSequence.Log);
		}

		// Token: 0x0601E3C1 RID: 123841 RVA: 0x00A77990 File Offset: 0x00A75B90
		internal void ExecuteDataDefinitionMethod(ISqlSession isqlSession, string sqlscript)
		{
			SPDatabaseSequence.ExecuteDataDefinitionMethodCore(null, isqlSession, sqlscript, this.DatabaseWssSequence.Log);
		}

		// Token: 0x0601E3C2 RID: 123842 RVA: 0x00A779A8 File Offset: 0x00A75BA8
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			ISchemaUpgradeAction schemaUpgradeActionDelegate = this.SchemaUpgradeActionDelegate;
			if (schemaUpgradeActionDelegate != null)
			{
				schemaUpgradeActionDelegate.UpdateSchema(schema, tw);
			}
		}

		// Token: 0x040192D5 RID: 103125
		private SPDatabaseWssSequence m_sequence;

		// Token: 0x040192D6 RID: 103126
		protected ISqlSession m_sqlSession;
	}
}
