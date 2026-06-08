using System;
using System.Web.UI;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200224F RID: 8783
	public class CTFieldRefsContainer : SPControl, INamingContainer
	{
		// Token: 0x0601583B RID: 88123 RVA: 0x0084353B File Offset: 0x0084173B
		public CTFieldRefsContainer(CTFieldRefs parent)
		{
			this.m_parent = parent;
		}

		// Token: 0x0400DE9B RID: 56987
		private CTFieldRefs m_parent;
	}
}
