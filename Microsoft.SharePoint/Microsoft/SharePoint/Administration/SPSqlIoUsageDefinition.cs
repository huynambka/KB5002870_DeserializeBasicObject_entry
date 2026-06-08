using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C40 RID: 3136
	[Guid("C1F69028-D4A8-43fb-9656-48261BFF5C3A")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSqlIoUsageDefinition : SPUsageProvider
	{
		// Token: 0x060086D4 RID: 34516 RVA: 0x003BF417 File Offset: 0x003BD617
		public SPSqlIoUsageDefinition()
		{
		}

		// Token: 0x060086D5 RID: 34517 RVA: 0x003BF41F File Offset: 0x003BD61F
		public SPSqlIoUsageDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x1700281F RID: 10271
		// (get) Token: 0x060086D6 RID: 34518 RVA: 0x003BF428 File Offset: 0x003BD628
		public override string TableName
		{
			get
			{
				return "SqlIoData";
			}
		}

		// Token: 0x17002820 RID: 10272
		// (get) Token: 0x060086D7 RID: 34519 RVA: 0x003BF430 File Offset: 0x003BD630
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("DatabaseName", SqlDbType.NVarChar, 100),
						new SPColumnDefinition("TableName", SqlDbType.NVarChar, 100),
						new SPColumnDefinition("Caller", SqlDbType.NVarChar, 100),
						new SPColumnDefinition("Agent", SqlDbType.NVarChar, 100),
						new SPColumnDefinition("LogicalReads", SqlDbType.BigInt),
						new SPColumnDefinition("LogicalLobReads", SqlDbType.BigInt),
						new SPColumnDefinition("PhysicalReads", SqlDbType.BigInt),
						new SPColumnDefinition("PhysicalLobReads", SqlDbType.BigInt)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x17002821 RID: 10273
		// (get) Token: 0x060086D8 RID: 34520 RVA: 0x003BF4EF File Offset: 0x003BD6EF
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPSqlIoUsageEntry);
			}
		}

		// Token: 0x17002822 RID: 10274
		// (get) Token: 0x060086D9 RID: 34521 RVA: 0x003BF4FB File Offset: 0x003BD6FB
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSqlIoUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17002823 RID: 10275
		// (get) Token: 0x060086DA RID: 34522 RVA: 0x003BF50D File Offset: 0x003BD70D
		public static SPSqlIoUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPSqlIoUsageDefinition>();
			}
		}

		// Token: 0x060086DB RID: 34523 RVA: 0x003BF514 File Offset: 0x003BD714
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPSqlIoUsageEntry(value);
		}

		// Token: 0x04004BCB RID: 19403
		private const string ProviderName = "SqlIoData";

		// Token: 0x04004BCC RID: 19404
		private List<SPColumnDefinition> m_Columns;
	}
}
