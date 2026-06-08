using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C34 RID: 3124
	[Guid("3D3D6721-8FAA-4E5F-A21B-581EE02C8EB3")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPUsageSandboxRequestProvider : SPUsageProvider
	{
		// Token: 0x06008623 RID: 34339 RVA: 0x003BB0A0 File Offset: 0x003B92A0
		public SPUsageSandboxRequestProvider()
		{
		}

		// Token: 0x06008624 RID: 34340 RVA: 0x003BB0A8 File Offset: 0x003B92A8
		public SPUsageSandboxRequestProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x170027E3 RID: 10211
		// (get) Token: 0x06008625 RID: 34341 RVA: 0x003BB0B4 File Offset: 0x003B92B4
		public static SPUsageTableDefinition TableDefinition
		{
			get
			{
				if (SPUsageSandboxRequestProvider.table == null)
				{
					SPUsageTableDefinition spusageTableDefinition = new SPUsageTableDefinition("SandboxRequests");
					spusageTableDefinition.AddColumn("SiteId", SqlDbType.UniqueIdentifier);
					spusageTableDefinition.AddColumn("SolutionId", SqlDbType.UniqueIdentifier);
					spusageTableDefinition.AddColumn("SolutionHash", SqlDbType.NVarChar, 44);
					spusageTableDefinition.AddColumn("DurationInMs", SqlDbType.BigInt);
					spusageTableDefinition.AddColumn("WasRequestRetried", SqlDbType.Bit);
					spusageTableDefinition.AddColumn("SandboxRequestServer", SqlDbType.NVarChar, 256);
					spusageTableDefinition.AddColumn("SandboxWrapperType", SqlDbType.NVarChar, 256);
					spusageTableDefinition.AddColumn("DidRequestSucceed", SqlDbType.Bit);
					spusageTableDefinition.AddColumn("SiteFullUrl", SqlDbType.NVarChar, 256);
					spusageTableDefinition.AddColumn("ServerRelativeRequestUrl", SqlDbType.NVarChar, 512);
					Interlocked.CompareExchange<SPUsageTableDefinition>(ref SPUsageSandboxRequestProvider.table, spusageTableDefinition, null);
				}
				return SPUsageSandboxRequestProvider.table;
			}
		}

		// Token: 0x170027E4 RID: 10212
		// (get) Token: 0x06008626 RID: 34342 RVA: 0x003BB17D File Offset: 0x003B937D
		public override string TableName
		{
			get
			{
				return SPUsageSandboxRequestProvider.TableDefinition.Name;
			}
		}

		// Token: 0x170027E5 RID: 10213
		// (get) Token: 0x06008627 RID: 34343 RVA: 0x003BB18C File Offset: 0x003B938C
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					List<SPColumnDefinition> list = new List<SPColumnDefinition>();
					SPUsageTableDefinition tableDefinition = SPUsageSandboxRequestProvider.TableDefinition;
					foreach (object obj in tableDefinition)
					{
						SPUsageColumnDefinition spusageColumnDefinition = (SPUsageColumnDefinition)obj;
						if (-1 != spusageColumnDefinition.Length)
						{
							list.Add(new SPColumnDefinition(spusageColumnDefinition.Name, spusageColumnDefinition.Type, spusageColumnDefinition.Length));
						}
						else
						{
							list.Add(new SPColumnDefinition(spusageColumnDefinition.Name, spusageColumnDefinition.Type));
						}
					}
					this.m_Columns = list;
				}
				return this.m_Columns;
			}
		}

		// Token: 0x170027E6 RID: 10214
		// (get) Token: 0x06008628 RID: 34344 RVA: 0x003BB240 File Offset: 0x003B9440
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPUsageSandboxRequestEntry);
			}
		}

		// Token: 0x170027E7 RID: 10215
		// (get) Token: 0x06008629 RID: 34345 RVA: 0x003BB24C File Offset: 0x003B944C
		public override string Description
		{
			get
			{
				return SPResource.GetString("SandboxRequestsUsageProviderDescription", new object[0]);
			}
		}

		// Token: 0x0600862A RID: 34346 RVA: 0x003BB25E File Offset: 0x003B945E
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPUsageSandboxRequestEntry(value);
		}

		// Token: 0x04004B75 RID: 19317
		internal const string NameOfTable = "SandboxRequests";

		// Token: 0x04004B76 RID: 19318
		internal const string SiteIdColumnName = "SiteId";

		// Token: 0x04004B77 RID: 19319
		internal const string SolutionIdColumnName = "SolutionId";

		// Token: 0x04004B78 RID: 19320
		internal const string SolutionHashColumnName = "SolutionHash";

		// Token: 0x04004B79 RID: 19321
		internal const string DurationInMsColumnName = "DurationInMs";

		// Token: 0x04004B7A RID: 19322
		internal const string WasRequestRetriedColumnName = "WasRequestRetried";

		// Token: 0x04004B7B RID: 19323
		internal const string SandboxRequestServerColumnName = "SandboxRequestServer";

		// Token: 0x04004B7C RID: 19324
		internal const string SandboxWrapperTypeColumnName = "SandboxWrapperType";

		// Token: 0x04004B7D RID: 19325
		internal const string DidRequestSucceedColumnName = "DidRequestSucceed";

		// Token: 0x04004B7E RID: 19326
		internal const string SiteFullUrlColumnName = "SiteFullUrl";

		// Token: 0x04004B7F RID: 19327
		internal const string ServerRelativeRequestUrlColumnName = "ServerRelativeRequestUrl";

		// Token: 0x04004B80 RID: 19328
		internal const int MaxSolutionHashNameLength = 44;

		// Token: 0x04004B81 RID: 19329
		private const int MaxSandboxWrapperTypeLength = 256;

		// Token: 0x04004B82 RID: 19330
		private List<SPColumnDefinition> m_Columns;

		// Token: 0x04004B83 RID: 19331
		private static SPUsageTableDefinition table;
	}
}
