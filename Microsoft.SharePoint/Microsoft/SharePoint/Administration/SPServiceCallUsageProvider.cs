using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B6E RID: 2926
	[Guid("788BF20F-03F0-4d59-BE51-F6707DD69188")]
	internal sealed class SPServiceCallUsageProvider : SPUsageProvider
	{
		// Token: 0x06007C9F RID: 31903 RVA: 0x00392D08 File Offset: 0x00390F08
		public SPServiceCallUsageProvider()
		{
		}

		// Token: 0x06007CA0 RID: 31904 RVA: 0x00392D10 File Offset: 0x00390F10
		public SPServiceCallUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002435 RID: 9269
		// (get) Token: 0x06007CA1 RID: 31905 RVA: 0x00392D19 File Offset: 0x00390F19
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return SPServiceCallUsageFields.BuildColumnDefinitionList();
			}
		}

		// Token: 0x17002436 RID: 9270
		// (get) Token: 0x06007CA2 RID: 31906 RVA: 0x00392D20 File Offset: 0x00390F20
		public override string TableName
		{
			get
			{
				return "ServiceCalls";
			}
		}

		// Token: 0x17002437 RID: 9271
		// (get) Token: 0x06007CA3 RID: 31907 RVA: 0x00392D27 File Offset: 0x00390F27
		public override bool ProvisionSchema
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002438 RID: 9272
		// (get) Token: 0x06007CA4 RID: 31908 RVA: 0x00392D2A File Offset: 0x00390F2A
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPServiceCallUsageEntry);
			}
		}

		// Token: 0x17002439 RID: 9273
		// (get) Token: 0x06007CA5 RID: 31909 RVA: 0x00392D36 File Offset: 0x00390F36
		public override bool Hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700243A RID: 9274
		// (get) Token: 0x06007CA6 RID: 31910 RVA: 0x00392D39 File Offset: 0x00390F39
		public override string Description
		{
			get
			{
				return "Definition of usage fields for service calls";
			}
		}

		// Token: 0x06007CA7 RID: 31911 RVA: 0x00392D40 File Offset: 0x00390F40
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPServiceCallUsageEntry(value);
		}

		// Token: 0x06007CA8 RID: 31912 RVA: 0x00392D48 File Offset: 0x00390F48
		public static void RegisterUsageProvider()
		{
			SPServiceCallUsageProvider local = SPUsageDefinition.GetLocal<SPServiceCallUsageProvider>();
			if (null != local)
			{
				local.Enabled = true;
				local.Update();
			}
		}

		// Token: 0x0400462B RID: 17963
		internal const string s_TableName = "ServiceCalls";
	}
}
