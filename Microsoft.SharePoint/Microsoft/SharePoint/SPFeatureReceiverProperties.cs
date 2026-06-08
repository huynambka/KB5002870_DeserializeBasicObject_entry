using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013E3 RID: 5091
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFeatureReceiverProperties : IDisposable
	{
		// Token: 0x17003D6A RID: 15722
		// (get) Token: 0x0600CB69 RID: 52073 RVA: 0x00517D0B File Offset: 0x00515F0B
		public SPFeature Feature
		{
			get
			{
				return this.m_feat;
			}
		}

		// Token: 0x0600CB6A RID: 52074 RVA: 0x00517D13 File Offset: 0x00515F13
		internal void SetFeature(SPFeature feature)
		{
			this.m_feat = feature;
			this.m_featdef = feature.Definition;
		}

		// Token: 0x17003D6B RID: 15723
		// (get) Token: 0x0600CB6B RID: 52075 RVA: 0x00517D28 File Offset: 0x00515F28
		// (set) Token: 0x0600CB6C RID: 52076 RVA: 0x00517D30 File Offset: 0x00515F30
		public SPFeatureDefinition Definition
		{
			get
			{
				return this.m_featdef;
			}
			internal set
			{
				this.m_featdef = value;
			}
		}

		// Token: 0x17003D6C RID: 15724
		// (get) Token: 0x0600CB6D RID: 52077 RVA: 0x00517D39 File Offset: 0x00515F39
		public SPSite UserCodeSite
		{
			get
			{
				if (this.m_site == null && this.m_siteId != null)
				{
					this.m_site = new SPSite(this.m_siteId.Value);
				}
				return this.m_site;
			}
		}

		// Token: 0x0600CB6E RID: 52078 RVA: 0x00517D6C File Offset: 0x00515F6C
		internal void SetUserCodeSiteId(Guid siteId)
		{
			this.DisposeSite();
			this.m_siteId = new Guid?(siteId);
		}

		// Token: 0x0600CB6F RID: 52079 RVA: 0x00517D80 File Offset: 0x00515F80
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			this.DisposeSite();
		}

		// Token: 0x0600CB70 RID: 52080 RVA: 0x00517D88 File Offset: 0x00515F88
		private void DisposeSite()
		{
			if (this.m_site != null)
			{
				this.m_site.Dispose();
				this.m_site = null;
			}
		}

		// Token: 0x040082F9 RID: 33529
		private SPFeature m_feat;

		// Token: 0x040082FA RID: 33530
		private SPFeatureDefinition m_featdef;

		// Token: 0x040082FB RID: 33531
		private Guid? m_siteId;

		// Token: 0x040082FC RID: 33532
		private SPSite m_site;
	}
}
