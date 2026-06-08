using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BBE RID: 3006
	[Guid("42360dc1-44c8-4d4d-a439-8f0249044894")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFeatureUsageDefinition : SPUsageProvider
	{
		// Token: 0x06007F50 RID: 32592 RVA: 0x0039E3AA File Offset: 0x0039C5AA
		public SPFeatureUsageDefinition()
		{
		}

		// Token: 0x06007F51 RID: 32593 RVA: 0x0039E3B2 File Offset: 0x0039C5B2
		public SPFeatureUsageDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002525 RID: 9509
		// (get) Token: 0x06007F52 RID: 32594 RVA: 0x0039E3BB File Offset: 0x0039C5BB
		public override string TableName
		{
			get
			{
				return "FeatureUsage";
			}
		}

		// Token: 0x17002526 RID: 9510
		// (get) Token: 0x06007F53 RID: 32595 RVA: 0x0039E3C4 File Offset: 0x0039C5C4
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("FeatureId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("SiteUrl", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("FeatureName", SqlDbType.NVarChar, 300)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x17002527 RID: 9511
		// (get) Token: 0x06007F54 RID: 32596 RVA: 0x0039E42C File Offset: 0x0039C62C
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPFeatureUsageEntry);
			}
		}

		// Token: 0x17002528 RID: 9512
		// (get) Token: 0x06007F55 RID: 32597 RVA: 0x0039E438 File Offset: 0x0039C638
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPFeatureUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17002529 RID: 9513
		// (get) Token: 0x06007F56 RID: 32598 RVA: 0x0039E44A File Offset: 0x0039C64A
		public static SPFeatureUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPFeatureUsageDefinition>();
			}
		}

		// Token: 0x06007F57 RID: 32599 RVA: 0x0039E451 File Offset: 0x0039C651
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPFeatureUsageEntry(value);
		}

		// Token: 0x040047F5 RID: 18421
		private const string ProviderName = "FeatureUsage";

		// Token: 0x040047F6 RID: 18422
		private List<SPColumnDefinition> m_Columns;
	}
}
