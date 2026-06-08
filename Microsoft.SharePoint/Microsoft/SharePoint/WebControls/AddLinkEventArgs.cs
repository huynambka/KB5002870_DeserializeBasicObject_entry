using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002291 RID: 8849
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AddLinkEventArgs : EventArgs
	{
		// Token: 0x06015B9F RID: 88991 RVA: 0x00852FD8 File Offset: 0x008511D8
		public AddLinkEventArgs(HyperLink link)
		{
			this.link = link;
		}

		// Token: 0x06015BA0 RID: 88992 RVA: 0x00852FE7 File Offset: 0x008511E7
		internal AddLinkEventArgs(HyperLink link, SPCustomActionElement element)
		{
			this.link = link;
			this.element = element;
		}

		// Token: 0x17006743 RID: 26435
		// (get) Token: 0x06015BA1 RID: 88993 RVA: 0x00852FFD File Offset: 0x008511FD
		public HyperLink Link
		{
			get
			{
				return this.link;
			}
		}

		// Token: 0x17006744 RID: 26436
		// (get) Token: 0x06015BA2 RID: 88994 RVA: 0x00853005 File Offset: 0x00851205
		internal SPCustomActionElement CustomActionElement
		{
			get
			{
				return this.element;
			}
		}

		// Token: 0x0400DFEE RID: 57326
		private HyperLink link;

		// Token: 0x0400DFEF RID: 57327
		private SPCustomActionElement element;
	}
}
