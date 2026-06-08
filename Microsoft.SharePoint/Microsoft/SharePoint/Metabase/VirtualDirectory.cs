using System;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C30 RID: 11312
	internal class VirtualDirectory : MetabaseObject
	{
		// Token: 0x0601B447 RID: 111687 RVA: 0x0095EEC5 File Offset: 0x0095D0C5
		public VirtualDirectory()
		{
		}

		// Token: 0x0601B448 RID: 111688 RVA: 0x0095EECD File Offset: 0x0095D0CD
		public VirtualDirectory(Application application)
		{
			this.m_Application = application;
		}

		// Token: 0x17008A73 RID: 35443
		// (get) Token: 0x0601B449 RID: 111689 RVA: 0x0095EEDC File Offset: 0x0095D0DC
		// (set) Token: 0x0601B44A RID: 111690 RVA: 0x0095EEE4 File Offset: 0x0095D0E4
		public Application InternalApplication
		{
			get
			{
				return this.m_Application;
			}
			set
			{
				this.m_Application = value;
			}
		}

		// Token: 0x17008A74 RID: 35444
		// (get) Token: 0x0601B44B RID: 111691 RVA: 0x0095EEED File Offset: 0x0095D0ED
		public bool IsApplication
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601B44C RID: 111692 RVA: 0x0095EEF0 File Offset: 0x0095D0F0
		private string GetApplicationPath()
		{
			return this.m_Application.Path;
		}

		// Token: 0x17008A75 RID: 35445
		// (get) Token: 0x0601B44D RID: 111693 RVA: 0x0095EEFD File Offset: 0x0095D0FD
		// (set) Token: 0x0601B44E RID: 111694 RVA: 0x0095EF0A File Offset: 0x0095D10A
		public string ApplicationPoolName
		{
			get
			{
				return this.m_Application.ApplicationPoolName;
			}
			set
			{
				this.m_Application.ApplicationPoolName = value;
			}
		}

		// Token: 0x17008A76 RID: 35446
		// (get) Token: 0x0601B44F RID: 111695 RVA: 0x0095EF18 File Offset: 0x0095D118
		// (set) Token: 0x0601B450 RID: 111696 RVA: 0x0095EF30 File Offset: 0x0095D130
		public string Path
		{
			get
			{
				return this.m_Application.VirtualDirectories[0].PhysicalPath;
			}
			set
			{
				this.m_Application.VirtualDirectories[0].PhysicalPath = value;
			}
		}

		// Token: 0x04011F48 RID: 73544
		private Application m_Application;
	}
}
