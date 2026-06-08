using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019D4 RID: 6612
	internal class SPSiteSizeDiagnosticProvider : SPContentDatabaseDiagnosticProvider
	{
		// Token: 0x06010A92 RID: 68242 RVA: 0x0066432D File Offset: 0x0066252D
		public SPSiteSizeDiagnosticProvider()
		{
		}

		// Token: 0x06010A93 RID: 68243 RVA: 0x00664338 File Offset: 0x00662538
		public SPSiteSizeDiagnosticProvider(SPService service)
			: base(SPResource.GetString("SPSiteSizeDiagnosticProviderDescription", new object[0]), SPSiteSizeDiagnosticProvider.s_Name, new SPDailySchedule
			{
				BeginHour = 22,
				EndHour = 23
			}.ToString(), service)
		{
			base.Title = SPResource.GetString("SPSiteSizeDiagnosticProviderTitle", new object[0]);
		}

		// Token: 0x170052A5 RID: 21157
		// (get) Token: 0x06010A94 RID: 68244 RVA: 0x00664393 File Offset: 0x00662593
		public override string TableName
		{
			get
			{
				return "SiteSize";
			}
		}

		// Token: 0x170052A6 RID: 21158
		// (get) Token: 0x06010A95 RID: 68245 RVA: 0x0066439C File Offset: 0x0066259C
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return new List<SPColumnDefinition>
				{
					new SPColumnDefinition("DiskUsed", SqlDbType.BigInt),
					new SPColumnDefinition("FullUrl", SqlDbType.NVarChar, 260),
					new SPColumnDefinition("Id", SqlDbType.UniqueIdentifier),
					new SPColumnDefinition("SubscriptionId", SqlDbType.VarBinary, 16),
					new SPColumnDefinition("WebTemplate", SqlDbType.Int)
				};
			}
		}

		// Token: 0x170052A7 RID: 21159
		// (get) Token: 0x06010A96 RID: 68246 RVA: 0x0066440F File Offset: 0x0066260F
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSiteSizeDiagnosticProviderDescription", new object[0]);
			}
		}

		// Token: 0x170052A8 RID: 21160
		// (get) Token: 0x06010A97 RID: 68247 RVA: 0x00664421 File Offset: 0x00662621
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPSiteSizeDiagnosticProviderTitle", new object[0]);
			}
		}

		// Token: 0x170052A9 RID: 21161
		// (get) Token: 0x06010A98 RID: 68248 RVA: 0x00664433 File Offset: 0x00662633
		protected override string Query
		{
			get
			{
				return "SELECT S.DiskUsed, S.FullUrl, S.Id, S.SubscriptionId, W.WebTemplate FROM sites S\r\n                            INNER JOIN Webs W\r\n                                ON S.Id = W.SiteId\r\n                                AND W.Id = S.RootWebId";
			}
		}

		// Token: 0x0400AA7C RID: 43644
		internal static string s_Name = "job-diagnostics-site-size-provider";
	}
}
