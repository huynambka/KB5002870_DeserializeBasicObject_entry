using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F1B RID: 12059
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProxyWebPartManager : ProxyWebPartManager
	{
		// Token: 0x170096AF RID: 38575
		// (get) Token: 0x0601D293 RID: 119443 RVA: 0x009F9F3B File Offset: 0x009F813B
		[MergableProperty(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[DefaultValue(null)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public SPWebPartConnectionCollection SPWebPartConnections
		{
			get
			{
				if (this.m_spWebPartConnections == null)
				{
					this.m_spWebPartConnections = new SPWebPartConnectionCollection();
				}
				return this.m_spWebPartConnections;
			}
		}

		// Token: 0x0601D294 RID: 119444 RVA: 0x009F9F58 File Offset: 0x009F8158
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			Page page = this.Page;
			if (page != null && !base.DesignMode)
			{
				SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
				if (spwebPartManager == null)
				{
					throw new InvalidOperationException(WebPartPageResource.GetString("SPProxyWebPartManager_WebPartManagerRequired"));
				}
				this.SPWebPartConnections.SetWebPartManager(spwebPartManager);
			}
		}

		// Token: 0x040187D0 RID: 100304
		private SPWebPartConnectionCollection m_spWebPartConnections;
	}
}
