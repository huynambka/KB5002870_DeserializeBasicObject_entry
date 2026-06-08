using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000901 RID: 2305
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPHealthReportFactory
	{
		// Token: 0x17001ACB RID: 6859
		// (get) Token: 0x06005FB3 RID: 24499 RVA: 0x002D8587 File Offset: 0x002D6787
		// (set) Token: 0x06005FB4 RID: 24500 RVA: 0x002D8594 File Offset: 0x002D6794
		public DateTime StartTime
		{
			get
			{
				return this.m_StartTime.ToUniversalTime();
			}
			set
			{
				this.m_StartTime = value;
			}
		}

		// Token: 0x17001ACC RID: 6860
		// (get) Token: 0x06005FB5 RID: 24501 RVA: 0x002D859D File Offset: 0x002D679D
		// (set) Token: 0x06005FB6 RID: 24502 RVA: 0x002D85AA File Offset: 0x002D67AA
		public DateTime EndTime
		{
			get
			{
				return this.m_EndTime.ToUniversalTime();
			}
			set
			{
				this.m_EndTime = value;
			}
		}

		// Token: 0x17001ACD RID: 6861
		// (get) Token: 0x06005FB7 RID: 24503 RVA: 0x002D85B3 File Offset: 0x002D67B3
		// (set) Token: 0x06005FB8 RID: 24504 RVA: 0x002D85BB File Offset: 0x002D67BB
		public Guid ScopeId
		{
			get
			{
				return this.m_ScopeId;
			}
			set
			{
				this.m_ScopeId = value;
			}
		}

		// Token: 0x17001ACE RID: 6862
		// (get) Token: 0x06005FB9 RID: 24505 RVA: 0x002D85C4 File Offset: 0x002D67C4
		// (set) Token: 0x06005FBA RID: 24506 RVA: 0x002D85CC File Offset: 0x002D67CC
		public SPHealthReportScope Scope
		{
			get
			{
				return this.m_Scope;
			}
			set
			{
				this.m_Scope = value;
			}
		}

		// Token: 0x17001ACF RID: 6863
		// (get) Token: 0x06005FBB RID: 24507 RVA: 0x002D85D5 File Offset: 0x002D67D5
		// (set) Token: 0x06005FBC RID: 24508 RVA: 0x002D85DD File Offset: 0x002D67DD
		public string ServerName
		{
			get
			{
				return this.m_ServerName;
			}
			set
			{
				this.m_ServerName = value;
			}
		}

		// Token: 0x17001AD0 RID: 6864
		// (get) Token: 0x06005FBD RID: 24509 RVA: 0x002D85E6 File Offset: 0x002D67E6
		// (set) Token: 0x06005FBE RID: 24510 RVA: 0x002D85EE File Offset: 0x002D67EE
		public long MaxReturnItems
		{
			get
			{
				return this.m_MaxReturnItems;
			}
			set
			{
				this.m_MaxReturnItems = value;
			}
		}

		// Token: 0x17001AD1 RID: 6865
		// (get) Token: 0x06005FBF RID: 24511 RVA: 0x002D85F7 File Offset: 0x002D67F7
		public SPUsageDatabase Database
		{
			get
			{
				if (this.m_UsageDataBase != null)
				{
					return this.m_UsageDataBase;
				}
				if (SPUsageApplication.DefaultApplication != null)
				{
					this.m_UsageDataBase = SPUsageApplication.DefaultApplication.UsageDatabase;
				}
				return this.m_UsageDataBase;
			}
		}

		// Token: 0x17001AD2 RID: 6866
		// (get) Token: 0x06005FC0 RID: 24512 RVA: 0x002D8634 File Offset: 0x002D6834
		public static SPHealthReportStore ReportCreationData
		{
			get
			{
				SPHealthReportStore sphealthReportStore = null;
				if (SPFarm.Local != null)
				{
					sphealthReportStore = SPFarm.Local.GetChild<SPHealthReportStore>("HealthReportSQL");
				}
				return sphealthReportStore;
			}
		}

		// Token: 0x17001AD3 RID: 6867
		// (get) Token: 0x06005FC1 RID: 24513 RVA: 0x002D8661 File Offset: 0x002D6861
		// (set) Token: 0x06005FC2 RID: 24514 RVA: 0x002D8669 File Offset: 0x002D6869
		public bool PerformUrlTrimming
		{
			get
			{
				return this.m_PerformUrlTrimming;
			}
			set
			{
				this.m_PerformUrlTrimming = value;
			}
		}

		// Token: 0x17001AD4 RID: 6868
		// (get) Token: 0x06005FC3 RID: 24515 RVA: 0x002D8672 File Offset: 0x002D6872
		// (set) Token: 0x06005FC4 RID: 24516 RVA: 0x002D867A File Offset: 0x002D687A
		public string[] UrlFields
		{
			get
			{
				return this.m_UrlFields;
			}
			set
			{
				this.m_UrlFields = value;
			}
		}

		// Token: 0x06005FC5 RID: 24517 RVA: 0x002D8684 File Offset: 0x002D6884
		public SPHealthReportFactory()
		{
			this.m_Scope = SPHealthReportScope.Farm;
		}

		// Token: 0x06005FC6 RID: 24518 RVA: 0x002D86D8 File Offset: 0x002D68D8
		public SPHealthReportFactory(SPWebApplication application)
		{
			if (application == null)
			{
				throw new ArgumentNullException("application");
			}
			this.m_ScopeId = application.Id;
			this.m_Scope = SPHealthReportScope.WebApplication;
		}

		// Token: 0x06005FC7 RID: 24519 RVA: 0x002D874C File Offset: 0x002D694C
		public SPHealthReportFactory(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.m_ScopeId = site.ID;
			this.m_Scope = SPHealthReportScope.SiteCollection;
		}

		// Token: 0x06005FC8 RID: 24520 RVA: 0x002D87B8 File Offset: 0x002D69B8
		public SPHealthReportFactory(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.m_ScopeId = web.ID;
			this.m_Scope = SPHealthReportScope.Site;
		}

		// Token: 0x06005FC9 RID: 24521 RVA: 0x002D8824 File Offset: 0x002D6A24
		public DataTable GetReportData(string reportName)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			int num = 100;
			using (SPSqlCommand spsqlCommand = this.CreateCommand(reportName, ref num))
			{
				using (SqlDataReader sqlDataReader = this.Database.SqlSession.ExecuteReader(spsqlCommand))
				{
					SPHealthReportFactory.LoadAdapter loadAdapter = new SPHealthReportFactory.LoadAdapter();
					loadAdapter.FillFromReader(new DataTable[] { dataTable }, sqlDataReader, 0, num);
				}
			}
			if (dataTable == null)
			{
				dataTable = new DataTable(reportName);
				dataTable.Locale = CultureInfo.InvariantCulture;
			}
			if (this.PerformUrlTrimming)
			{
				this.CreateTrimUrlField(dataTable);
			}
			SPHealthReportFactory.LocalizeTime(dataTable);
			return dataTable;
		}

		// Token: 0x06005FCA RID: 24522 RVA: 0x002D88E8 File Offset: 0x002D6AE8
		internal SPSqlCommand CreateCommand(string name, ref int maxRows)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			SPHealthReportStore reportCreationData = SPHealthReportFactory.ReportCreationData;
			if (reportCreationData != null && reportCreationData.Contains(name))
			{
				SPHealthReportCreationData reportCreationData2 = reportCreationData.GetReportCreationData(name);
				maxRows = reportCreationData2.RowLimit;
				if (reportCreationData2.IsStoreProcedure)
				{
					spsqlCommand.SetStoredProcedure(reportCreationData2.Query);
				}
				else
				{
					spsqlCommand.SetQuery(reportCreationData2.Query);
				}
				this.BindParameters(reportCreationData2, spsqlCommand);
			}
			return spsqlCommand;
		}

		// Token: 0x06005FCB RID: 24523 RVA: 0x002D8950 File Offset: 0x002D6B50
		internal void BindParameters(SPHealthReportCreationData creationData, SPSqlCommand command)
		{
			if (creationData.SupportLogTime)
			{
				command.Parameters.Add(new SqlParameter("@StartTime", SqlDbType.DateTime)).Value = this.StartTime;
				command.Parameters.Add(new SqlParameter("@EndTime", SqlDbType.DateTime)).Value = this.EndTime;
			}
			if (creationData.SupportSelectWebApplication && this.Scope == SPHealthReportScope.WebApplication)
			{
				if (this.ScopeId.Equals(Guid.Empty))
				{
					command.Parameters.Add(new SqlParameter("@WebApplicationId", SqlDbType.UniqueIdentifier)).Value = DBNull.Value;
				}
				else
				{
					command.Parameters.Add(new SqlParameter("@WebApplicationId", SqlDbType.UniqueIdentifier)).Value = this.ScopeId;
				}
			}
			if (creationData.SupportMachineName)
			{
				if (this.ServerName == null)
				{
					command.Parameters.Add(new SqlParameter("@MachineName", SqlDbType.NChar)).Value = DBNull.Value;
				}
				else
				{
					command.Parameters.Add(new SqlParameter("@MachineName", SqlDbType.NChar)).Value = this.ServerName;
				}
			}
			if (creationData.SupportMaxRows)
			{
				command.Parameters.Add(new SqlParameter("@MaxRows", SqlDbType.BigInt)).Value = ((this.MaxReturnItems < 0L) ? long.MaxValue : this.MaxReturnItems);
			}
		}

		// Token: 0x06005FCC RID: 24524 RVA: 0x002D8ABC File Offset: 0x002D6CBC
		internal void CreateTrimUrlField(DataTable table)
		{
			if (this.m_UrlFields != null)
			{
				foreach (string text in this.UrlFields)
				{
					DataColumn dataColumn = table.Columns.Add(text + "_TrimmedUrl", typeof(string));
					foreach (object obj in table.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow[dataColumn] = SPHealthReportFactory.TrimUrl((string)dataRow[table.Columns[text]]);
					}
				}
			}
		}

		// Token: 0x06005FCD RID: 24525 RVA: 0x002D8B88 File Offset: 0x002D6D88
		private static string TrimUrl(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return url;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (url.Length > 80 && url.IndexOf("//", StringComparison.OrdinalIgnoreCase) != -1)
			{
				int num = url.IndexOf("?", StringComparison.OrdinalIgnoreCase);
				if (num > 0)
				{
					stringBuilder.Append(url.Substring(0, num + 1));
					stringBuilder.Append("...");
				}
				else
				{
					stringBuilder.Append(url);
				}
			}
			else
			{
				stringBuilder.Append(url);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005FCE RID: 24526 RVA: 0x002D8C08 File Offset: 0x002D6E08
		internal static void LocalizeTime(DataTable table)
		{
			if (table != null)
			{
				foreach (object obj in table.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (dataColumn.DataType.Equals(typeof(DateTime)))
					{
						dataColumn.ReadOnly = false;
						foreach (object obj2 in table.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							dataRow[dataColumn] = ((DateTime)dataRow[dataColumn]).ToLocalTime();
						}
						dataColumn.ReadOnly = true;
					}
				}
			}
		}

		// Token: 0x04003979 RID: 14713
		private DateTime m_StartTime = DateTime.Now.AddDays(-1.0);

		// Token: 0x0400397A RID: 14714
		private DateTime m_EndTime = DateTime.Now;

		// Token: 0x0400397B RID: 14715
		private Guid m_ScopeId;

		// Token: 0x0400397C RID: 14716
		private SPHealthReportScope m_Scope = SPHealthReportScope.WebApplication;

		// Token: 0x0400397D RID: 14717
		private string m_ServerName;

		// Token: 0x0400397E RID: 14718
		private long m_MaxReturnItems = 100L;

		// Token: 0x0400397F RID: 14719
		private SPUsageDatabase m_UsageDataBase;

		// Token: 0x04003980 RID: 14720
		private string[] m_UrlFields;

		// Token: 0x04003981 RID: 14721
		private bool m_PerformUrlTrimming;

		// Token: 0x02000902 RID: 2306
		internal sealed class LoadAdapter : DataAdapter
		{
			// Token: 0x06005FCF RID: 24527 RVA: 0x002D8CF4 File Offset: 0x002D6EF4
			internal LoadAdapter()
			{
			}

			// Token: 0x06005FD0 RID: 24528 RVA: 0x002D8CFC File Offset: 0x002D6EFC
			internal int FillFromReader(DataTable[] dataTables, IDataReader dataReader, int startRecord, int maxRecords)
			{
				return this.Fill(dataTables, dataReader, startRecord, maxRecords);
			}
		}
	}
}
