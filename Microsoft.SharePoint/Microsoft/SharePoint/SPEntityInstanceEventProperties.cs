using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200136A RID: 4970
	internal sealed class SPEntityInstanceEventProperties : SPEventPropertiesBase, IDisposable
	{
		// Token: 0x0600C686 RID: 50822 RVA: 0x004FE188 File Offset: 0x004FC388
		internal SPEntityInstanceEventProperties(SPEventReceiverType type, bool marshalOnDemand)
			: base(marshalOnDemand)
		{
			base.EventType = type;
		}

		// Token: 0x17003C04 RID: 15364
		// (get) Token: 0x0600C687 RID: 50823 RVA: 0x004FE198 File Offset: 0x004FC398
		// (set) Token: 0x0600C688 RID: 50824 RVA: 0x004FE1A0 File Offset: 0x004FC3A0
		internal ReadOnlyCollection<byte> NotificationMessage { get; set; }

		// Token: 0x17003C05 RID: 15365
		// (get) Token: 0x0600C689 RID: 50825 RVA: 0x004FE1A9 File Offset: 0x004FC3A9
		// (set) Token: 0x0600C68A RID: 50826 RVA: 0x004FE1B1 File Offset: 0x004FC3B1
		internal string LobSystemInstanceName { get; set; }

		// Token: 0x17003C06 RID: 15366
		// (get) Token: 0x0600C68B RID: 50827 RVA: 0x004FE1BA File Offset: 0x004FC3BA
		// (set) Token: 0x0600C68C RID: 50828 RVA: 0x004FE1C2 File Offset: 0x004FC3C2
		internal string NotificationContext { get; set; }

		// Token: 0x17003C07 RID: 15367
		// (get) Token: 0x0600C68D RID: 50829 RVA: 0x004FE1CB File Offset: 0x004FC3CB
		// (set) Token: 0x0600C68E RID: 50830 RVA: 0x004FE1D3 File Offset: 0x004FC3D3
		internal string EntityNamespace { get; set; }

		// Token: 0x17003C08 RID: 15368
		// (get) Token: 0x0600C68F RID: 50831 RVA: 0x004FE1DC File Offset: 0x004FC3DC
		// (set) Token: 0x0600C690 RID: 50832 RVA: 0x004FE1E4 File Offset: 0x004FC3E4
		internal string EntityName { get; set; }

		// Token: 0x17003C09 RID: 15369
		// (get) Token: 0x0600C691 RID: 50833 RVA: 0x004FE1ED File Offset: 0x004FC3ED
		// (set) Token: 0x0600C692 RID: 50834 RVA: 0x004FE1F5 File Offset: 0x004FC3F5
		internal Guid WebId { get; set; }

		// Token: 0x0600C693 RID: 50835 RVA: 0x004FE1FE File Offset: 0x004FC3FE
		internal override void MarshalData()
		{
		}

		// Token: 0x17003C0A RID: 15370
		// (get) Token: 0x0600C694 RID: 50836 RVA: 0x004FE200 File Offset: 0x004FC400
		public SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = this.OpenWeb();
				}
				return this.m_web;
			}
		}

		// Token: 0x0600C695 RID: 50837 RVA: 0x004FE21C File Offset: 0x004FC41C
		private SPWeb OpenWeb()
		{
			if (this.m_site == null)
			{
				this.m_site = new SPSite(base.SiteId);
			}
			if (this.m_site != null && this.WebId != Guid.Empty)
			{
				return this.m_site.OpenWeb(this.WebId);
			}
			return null;
		}

		// Token: 0x0600C696 RID: 50838 RVA: 0x004FE270 File Offset: 0x004FC470
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			try
			{
				if (this.m_web != null)
				{
					this.m_web.Dispose();
					this.m_web = null;
				}
				if (this.m_site != null)
				{
					this.m_site.Dispose();
					this.m_site = null;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2470678U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
			}
		}

		// Token: 0x0400807A RID: 32890
		private SPSite m_site;

		// Token: 0x0400807B RID: 32891
		private SPWeb m_web;
	}
}
