using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C4B RID: 3147
	[Obsolete("Use SPUsageSandboxRequestProvider instead.")]
	[Guid("0FABA053-4E38-45c5-9BA0-05C6A8AEDC67")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageUserCodeRequests : SPUsageProvider
	{
		// Token: 0x06008790 RID: 34704 RVA: 0x003C13C2 File Offset: 0x003BF5C2
		public SPUsageUserCodeRequests()
		{
		}

		// Token: 0x06008791 RID: 34705 RVA: 0x003C13CA File Offset: 0x003BF5CA
		public SPUsageUserCodeRequests(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002873 RID: 10355
		// (get) Token: 0x06008792 RID: 34706 RVA: 0x003C13D3 File Offset: 0x003BF5D3
		public override string TableName
		{
			get
			{
				return "SandboxedRequests";
			}
		}

		// Token: 0x17002874 RID: 10356
		// (get) Token: 0x06008793 RID: 34707 RVA: 0x003C13DC File Offset: 0x003BF5DC
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("UsagePID", SqlDbType.Int),
						new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("SolutionId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("SolutionHash", SqlDbType.NVarChar, 44),
						new SPColumnDefinition("RequestId", SqlDbType.Int),
						new SPColumnDefinition("Tier", SqlDbType.NVarChar, 30),
						new SPColumnDefinition("WorkerPID", SqlDbType.Int),
						new SPColumnDefinition("ProxyPID", SqlDbType.Int)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x17002875 RID: 10357
		// (get) Token: 0x06008794 RID: 34708 RVA: 0x003C1497 File Offset: 0x003BF697
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPUsageUserCodeRequestsEntry);
			}
		}

		// Token: 0x17002876 RID: 10358
		// (get) Token: 0x06008795 RID: 34709 RVA: 0x003C14A3 File Offset: 0x003BF6A3
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPUsageUserCodeRequestsDescription", new object[0]);
			}
		}

		// Token: 0x06008796 RID: 34710 RVA: 0x003C14B5 File Offset: 0x003BF6B5
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPUsageUserCodeRequestsEntry(value);
		}

		// Token: 0x04004C19 RID: 19481
		private List<SPColumnDefinition> m_Columns;
	}
}
