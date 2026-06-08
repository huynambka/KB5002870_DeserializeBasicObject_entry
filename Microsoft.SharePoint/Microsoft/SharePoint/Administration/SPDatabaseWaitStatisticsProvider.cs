using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BB7 RID: 2999
	[Guid("e772900b-4b76-4fa6-a38d-91ef61bfde12")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPDatabaseWaitStatisticsProvider : SPUsageProvider
	{
		// Token: 0x06007EDF RID: 32479 RVA: 0x0039C9D0 File Offset: 0x0039ABD0
		public SPDatabaseWaitStatisticsProvider()
		{
		}

		// Token: 0x06007EE0 RID: 32480 RVA: 0x0039CA98 File Offset: 0x0039AC98
		public SPDatabaseWaitStatisticsProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x170024F5 RID: 9461
		// (get) Token: 0x06007EE1 RID: 32481 RVA: 0x0039CAC9 File Offset: 0x0039ACC9
		public override string TableName
		{
			get
			{
				return "DatabaseWaitStatistics";
			}
		}

		// Token: 0x170024F6 RID: 9462
		// (get) Token: 0x06007EE2 RID: 32482 RVA: 0x0039CAD0 File Offset: 0x0039ACD0
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return this.columns.Value;
			}
		}

		// Token: 0x170024F7 RID: 9463
		// (get) Token: 0x06007EE3 RID: 32483 RVA: 0x0039CADD File Offset: 0x0039ACDD
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPDatabaseWaitStatisticsEntry);
			}
		}

		// Token: 0x170024F8 RID: 9464
		// (get) Token: 0x06007EE4 RID: 32484 RVA: 0x0039CAE9 File Offset: 0x0039ACE9
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPDatabaseWaitStatisticsProviderDescription", new object[0]);
			}
		}

		// Token: 0x06007EE5 RID: 32485 RVA: 0x0039CAFB File Offset: 0x0039ACFB
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPDatabaseWaitStatisticsEntry(value);
		}

		// Token: 0x06007EE6 RID: 32486 RVA: 0x0039CB04 File Offset: 0x0039AD04
		internal static void LogWaitStatistic(string waitType, long waits, long waitMs, long maximumWaitMs, long signalWaitMs, long dataPeriodMs, string databaseServer)
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				SPDatabaseWaitStatisticsEntry spdatabaseWaitStatisticsEntry = new SPDatabaseWaitStatisticsEntry
				{
					WaitType = waitType,
					Waits = waits,
					WaitMilliseconds = waitMs,
					MaximumWaitMilliseconds = maximumWaitMs,
					SignalWaitMilliseconds = signalWaitMs,
					DataPeriodMilliseconds = dataPeriodMs,
					DatabaseServer = databaseServer
				};
				local.LogUsage(spdatabaseWaitStatisticsEntry);
			}
		}

		// Token: 0x040047C8 RID: 18376
		private const string name = "DatabaseWaitStatistics";

		// Token: 0x040047C9 RID: 18377
		private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
		{
			new SPColumnDefinition("WaitType", SqlDbType.NVarChar, 150),
			new SPColumnDefinition("Waits", SqlDbType.BigInt),
			new SPColumnDefinition("WaitMs", SqlDbType.BigInt),
			new SPColumnDefinition("MaximumWaitMs", SqlDbType.BigInt),
			new SPColumnDefinition("SignalWaitMs", SqlDbType.BigInt),
			new SPColumnDefinition("DataPeriodMs", SqlDbType.BigInt),
			new SPColumnDefinition("DatabaseServer", SqlDbType.NVarChar, 128)
		});
	}
}
