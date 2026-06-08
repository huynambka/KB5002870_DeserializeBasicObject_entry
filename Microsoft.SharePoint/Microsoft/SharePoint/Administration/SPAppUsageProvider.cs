using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000744 RID: 1860
	[Guid("C51BDA47-9471-44D4-9BF7-E3513C0BB6B3")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPAppUsageProvider : SPUsageProvider
	{
		// Token: 0x0600487D RID: 18557 RVA: 0x00239264 File Offset: 0x00237464
		public SPAppUsageProvider()
		{
		}

		// Token: 0x0600487E RID: 18558 RVA: 0x0023926C File Offset: 0x0023746C
		public SPAppUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x0600487F RID: 18559 RVA: 0x00239275 File Offset: 0x00237475
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPAppUsageProviderDescription", new object[0]);
			}
		}

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x06004880 RID: 18560 RVA: 0x00239287 File Offset: 0x00237487
		public override string TableName
		{
			get
			{
				return "AppUsage";
			}
		}

		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x06004881 RID: 18561 RVA: 0x00239290 File Offset: 0x00237490
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this._columns == null)
				{
					this._columns = new List<SPColumnDefinition>();
					this._columns.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
					this._columns.Add(new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier));
					this._columns.Add(new SPColumnDefinition("EventId", SqlDbType.Int));
					this._columns.Add(new SPColumnDefinition("Value", SqlDbType.NVarChar, 2048));
					this._columns.Add(new SPColumnDefinition("AppId", SqlDbType.UniqueIdentifier));
					this._columns.Add(new SPColumnDefinition("AppInstanceId", SqlDbType.UniqueIdentifier));
					this._columns.Add(new SPColumnDefinition("InstallLocation", SqlDbType.NVarChar, 2048));
				}
				return this._columns;
			}
		}

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x06004882 RID: 18562 RVA: 0x00239363 File Offset: 0x00237563
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPAppUsageEntry);
			}
		}

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x06004883 RID: 18563 RVA: 0x0023936F File Offset: 0x0023756F
		public static SPAppUsageProvider Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPAppUsageProvider>();
			}
		}

		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x06004884 RID: 18564 RVA: 0x00239376 File Offset: 0x00237576
		private SqlSession SqlSession
		{
			get
			{
				if (base.UsageApplication != null && base.UsageApplication.UsageDatabase != null)
				{
					return base.UsageApplication.UsageDatabase.SqlSession;
				}
				return null;
			}
		}

		// Token: 0x06004885 RID: 18565 RVA: 0x002393AB File Offset: 0x002375AB
		public override SPUsageEntry ParseLogFileEntry(object[] objArray)
		{
			return new SPAppUsageEntry(objArray);
		}

		// Token: 0x06004886 RID: 18566 RVA: 0x002393B3 File Offset: 0x002375B3
		public override void OnProvisioning()
		{
			base.OnProvisioning();
			this.CreateSQLObjects();
		}

		// Token: 0x06004887 RID: 18567 RVA: 0x002393C4 File Offset: 0x002375C4
		private void CreateSQLObjects()
		{
			base.CreateIndex("IX_AppUsage_AppId", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("AppId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, false)
			});
			base.CreateIndex("IX_AppUsage_AppInstanceId", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("AppInstanceId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, false)
			});
			this.CreateTVF("AppInstanceId", "@AppInstanceId uniqueidentifier, @BeginTime DateTime,@EndTime DateTime", "IX_AppUsage_AppInstanceId", "AppInstanceId = @AppInstanceId AND (LogTime Between @BeginTime and @EndTime)");
			this.CreateTVF("AppId", "@AppId uniqueidentifier, @TenantId uniqueidentifier, @BeginTime DateTime,@EndTime DateTime", "IX_AppUsage_AppId", "AppId = @AppId AND SiteSubscriptionId  = @TenantId AND (LogTime Between @BeginTime and @EndTime)");
		}

		// Token: 0x06004888 RID: 18568 RVA: 0x00239488 File Offset: 0x00237688
		private void CreateTVF(string column, string parameters, string indexName, string indexFilter)
		{
			SqlSession sqlSession = this.SqlSession;
			if (sqlSession == null)
			{
				ULS.SendTraceTag(1353688U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create TVF for AppUsage failed because SqlSession was null.");
				return;
			}
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.prc_AppUsageCreateTVFHelper";
				sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = this.TableName;
				sqlCommand.Parameters.Add(new SqlParameter("@Column", SqlDbType.NVarChar)).Value = column;
				sqlCommand.Parameters.Add(new SqlParameter("@InputParameters", SqlDbType.NVarChar)).Value = parameters;
				sqlCommand.Parameters.Add(new SqlParameter("@IndexName", SqlDbType.NVarChar)).Value = indexName;
				sqlCommand.Parameters.Add(new SqlParameter("@IndexFilter", SqlDbType.NVarChar)).Value = indexFilter;
				try
				{
					sqlSession.ExecuteNonQuery(sqlCommand);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1353689U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create tvf for {0} failed with {1}.", new object[] { this.TableName, ex.Message });
				}
			}
		}

		// Token: 0x04002D5C RID: 11612
		private IList<SPColumnDefinition> _columns;
	}
}
