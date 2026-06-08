using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019D3 RID: 6611
	internal abstract class SPContentDatabaseDiagnosticProvider : SPDiagnosticsProvider
	{
		// Token: 0x170052A4 RID: 21156
		// (get) Token: 0x06010A8B RID: 68235
		protected abstract string Query { get; }

		// Token: 0x06010A8C RID: 68236 RVA: 0x0066414C File Offset: 0x0066234C
		protected SPContentDatabaseDiagnosticProvider()
		{
		}

		// Token: 0x06010A8D RID: 68237 RVA: 0x00664154 File Offset: 0x00662354
		protected SPContentDatabaseDiagnosticProvider(string displayTitle, string name, string schedule, SPService service)
			: base(displayTitle, name, schedule, service, SPJobLockType.Job)
		{
		}

		// Token: 0x06010A8E RID: 68238 RVA: 0x00664164 File Offset: 0x00662364
		public override void Sync()
		{
			SPWebService contentService = SPWebService.ContentService;
			DateTime utcNow = DateTime.UtcNow;
			if (contentService != null)
			{
				foreach (SPWebApplication spwebApplication in contentService.WebApplications)
				{
					foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
					{
						this.CollectData(spcontentDatabase, utcNow);
					}
				}
			}
		}

		// Token: 0x06010A8F RID: 68239 RVA: 0x00664208 File Offset: 0x00662408
		private void CollectData(SPContentDatabase database, DateTime lastExecutionTime)
		{
			using (SqlConnection sqlConnection = new SqlConnection(database.DatabaseConnectionString))
			{
				using (SqlCommand sqlCommand = new SqlCommand(this.Query, sqlConnection))
				{
					string text = SPContentDatabaseDiagnosticProvider.GenerateDatabaseName(database);
					sqlCommand.Parameters.AddWithValue("@LastExecutionTimeUTC", base.GetLastSyncUtc(text));
					sqlConnection.Open();
					using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.HasRows)
						{
							object[] array = new object[this.Columns.Count];
							while (sqlDataReader.Read())
							{
								for (int i = 0; i < sqlDataReader.FieldCount; i++)
								{
									array[i] = sqlDataReader.GetValue(i);
								}
								base.WriteDataRowToServer(lastExecutionTime, text, array);
							}
						}
					}
				}
			}
		}

		// Token: 0x06010A90 RID: 68240 RVA: 0x00664300 File Offset: 0x00662500
		public override void Unprovision()
		{
			this.OnUnprovisioning();
		}

		// Token: 0x06010A91 RID: 68241 RVA: 0x00664308 File Offset: 0x00662508
		private static string GenerateDatabaseName(SPContentDatabase database)
		{
			return string.Format("{0} - {1}", database.NormalizedDataSource, database.Name);
		}
	}
}
