using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02000860 RID: 2144
	[Guid("56A4BB78-1327-4bbb-AAE3-11CDE35F9C56")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPMergeLogFilesJobStatus : SPAutoSerializingObject
	{
		// Token: 0x17001887 RID: 6279
		// (get) Token: 0x060057E9 RID: 22505 RVA: 0x002A4B60 File Offset: 0x002A2D60
		// (set) Token: 0x060057EA RID: 22506 RVA: 0x002A4B68 File Offset: 0x002A2D68
		public Guid Folder
		{
			get
			{
				return this.m_folder;
			}
			set
			{
				this.m_folder = value;
			}
		}

		// Token: 0x17001888 RID: 6280
		// (get) Token: 0x060057EB RID: 22507 RVA: 0x002A4B71 File Offset: 0x002A2D71
		// (set) Token: 0x060057EC RID: 22508 RVA: 0x002A4B79 File Offset: 0x002A2D79
		public ULSLogFileProcessor.FilterDefinition Filter
		{
			get
			{
				return this.m_filter;
			}
			set
			{
				this.m_filter = value;
			}
		}

		// Token: 0x04003580 RID: 13696
		[Persisted]
		private Guid m_folder = Guid.Empty;

		// Token: 0x04003581 RID: 13697
		[Persisted]
		private ULSLogFileProcessor.FilterDefinition m_filter;
	}
}
