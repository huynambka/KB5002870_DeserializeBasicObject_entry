using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200231A RID: 8986
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal class SPWebPartPageComponent : SPToolbarRibbonAdapter
	{
		// Token: 0x060160FD RID: 90365 RVA: 0x0086EA3D File Offset: 0x0086CC3D
		public SPWebPartPageComponent(string id, WebPart webPart)
			: base(id)
		{
			this.m_webPart = webPart;
		}

		// Token: 0x1700693F RID: 26943
		// (get) Token: 0x060160FE RID: 90366 RVA: 0x0086EA4D File Offset: 0x0086CC4D
		internal WebPart WebPart
		{
			get
			{
				return this.m_webPart;
			}
		}

		// Token: 0x060160FF RID: 90367 RVA: 0x0086EA58 File Offset: 0x0086CC58
		protected override void RenderPageComponentScript(HtmlTextWriter output, string toolbarDataName)
		{
			output.Write("SP.Ribbon.PageManager.get_instance().addPageComponent(new SP.Ribbon.WebPartPageComponent(");
			output.Write("'");
			output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(this.Id));
			output.Write("',");
			output.Write(toolbarDataName);
			output.Write("));");
			output.Write("\n}\n");
		}

		// Token: 0x0400E225 RID: 57893
		private WebPart m_webPart;
	}
}
