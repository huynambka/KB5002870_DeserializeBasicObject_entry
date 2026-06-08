using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F1C RID: 12060
	[ParseChildren(true)]
	[PersistChildren(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebPartsConnectionBuilder : Control
	{
		// Token: 0x0601D296 RID: 119446 RVA: 0x009F9FB1 File Offset: 0x009F81B1
		public SPWebPartsConnectionBuilder()
		{
		}

		// Token: 0x0601D297 RID: 119447 RVA: 0x009F9FB9 File Offset: 0x009F81B9
		public SPWebPartsConnectionBuilder(SPWebPartConnectionCollection connectionCollection)
		{
			this.m_spConnections = connectionCollection;
		}

		// Token: 0x170096B0 RID: 38576
		// (get) Token: 0x0601D298 RID: 119448 RVA: 0x009F9FC8 File Offset: 0x009F81C8
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		[DefaultValue(null)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public SPWebPartConnectionCollection SPWebPartConnections
		{
			get
			{
				if (this.m_spConnections == null)
				{
					this.m_spConnections = new SPWebPartConnectionCollection();
				}
				return this.m_spConnections;
			}
		}

		// Token: 0x040187D1 RID: 100305
		private SPWebPartConnectionCollection m_spConnections;
	}
}
