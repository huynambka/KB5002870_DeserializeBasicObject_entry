using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AF2 RID: 2802
	internal sealed class SPRequestManagementCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
	{
		// Token: 0x1700231F RID: 8991
		// (get) Token: 0x060078A0 RID: 30880 RVA: 0x0037E60C File Offset: 0x0037C80C
		// (set) Token: 0x060078A1 RID: 30881 RVA: 0x0037E614 File Offset: 0x0037C814
		public long? RequestManagementUploadDuration
		{
			get
			{
				return this.m_RequestManagementUploadDuration;
			}
			set
			{
				this.m_RequestManagementUploadDuration = value;
			}
		}

		// Token: 0x17002320 RID: 8992
		// (get) Token: 0x060078A2 RID: 30882 RVA: 0x0037E61D File Offset: 0x0037C81D
		// (set) Token: 0x060078A3 RID: 30883 RVA: 0x0037E625 File Offset: 0x0037C825
		public long? RequestManagementDownloadDuration
		{
			get
			{
				return this.m_RequestManagementDownloadDuration;
			}
			set
			{
				this.m_RequestManagementDownloadDuration = value;
			}
		}

		// Token: 0x17002321 RID: 8993
		// (get) Token: 0x060078A4 RID: 30884 RVA: 0x0037E62E File Offset: 0x0037C82E
		// (set) Token: 0x060078A5 RID: 30885 RVA: 0x0037E636 File Offset: 0x0037C836
		public long? RequestManagementResponseDuration
		{
			get
			{
				return this.m_RequestManagementResponseDuration;
			}
			set
			{
				this.m_RequestManagementResponseDuration = value;
			}
		}

		// Token: 0x17002322 RID: 8994
		// (get) Token: 0x060078A6 RID: 30886 RVA: 0x0037E63F File Offset: 0x0037C83F
		// (set) Token: 0x060078A7 RID: 30887 RVA: 0x0037E647 File Offset: 0x0037C847
		public string RequestManagementRoutedServerUrl
		{
			get
			{
				return this.m_RequestManagementRoutedServerUrl;
			}
			set
			{
				this.m_RequestManagementRoutedServerUrl = value;
			}
		}

		// Token: 0x17002323 RID: 8995
		// (get) Token: 0x060078A8 RID: 30888 RVA: 0x0037E650 File Offset: 0x0037C850
		// (set) Token: 0x060078A9 RID: 30889 RVA: 0x0037E658 File Offset: 0x0037C858
		public bool RequestManagementThrottled
		{
			get
			{
				return this.m_RequestManagementThrottled;
			}
			set
			{
				this.m_RequestManagementThrottled = value;
			}
		}

		// Token: 0x060078AA RID: 30890 RVA: 0x0037E661 File Offset: 0x0037C861
		void IDisposable.Dispose()
		{
		}

		// Token: 0x17002324 RID: 8996
		// (get) Token: 0x060078AB RID: 30891 RVA: 0x0037E663 File Offset: 0x0037C863
		string ISPPerformanceMonitor.Name
		{
			get
			{
				return "Request Management";
			}
		}

		// Token: 0x17002325 RID: 8997
		// (get) Token: 0x060078AC RID: 30892 RVA: 0x0037E66A File Offset: 0x0037C86A
		string ISPPerformanceMonitor.Description
		{
			get
			{
				return "Request Management Counters";
			}
		}

		// Token: 0x17002326 RID: 8998
		// (get) Token: 0x060078AD RID: 30893 RVA: 0x0037E671 File Offset: 0x0037C871
		object ISPPerformanceMonitor.Value
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17002327 RID: 8999
		// (get) Token: 0x060078AE RID: 30894 RVA: 0x0037E674 File Offset: 0x0037C874
		bool ISPPerformanceMonitor.ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060078AF RID: 30895 RVA: 0x0037E677 File Offset: 0x0037C877
		string ISPPerformanceMonitor.RenderValueForWeb()
		{
			return "";
		}

		// Token: 0x0400448D RID: 17549
		private long? m_RequestManagementUploadDuration = null;

		// Token: 0x0400448E RID: 17550
		private long? m_RequestManagementDownloadDuration = null;

		// Token: 0x0400448F RID: 17551
		private long? m_RequestManagementResponseDuration = null;

		// Token: 0x04004490 RID: 17552
		private string m_RequestManagementRoutedServerUrl;

		// Token: 0x04004491 RID: 17553
		private bool m_RequestManagementThrottled;
	}
}
