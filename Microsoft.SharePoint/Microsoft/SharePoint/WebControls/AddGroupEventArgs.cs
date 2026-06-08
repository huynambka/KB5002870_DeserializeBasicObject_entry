using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002292 RID: 8850
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class AddGroupEventArgs : EventArgs
	{
		// Token: 0x06015BA3 RID: 88995 RVA: 0x0085300D File Offset: 0x0085120D
		public AddGroupEventArgs(LinkSection linkSection)
		{
			this.m_linkSection = linkSection;
		}

		// Token: 0x06015BA4 RID: 88996 RVA: 0x0085301C File Offset: 0x0085121C
		internal AddGroupEventArgs(LinkSection linkSection, SPCustomActionGroupElement element)
		{
			this.m_linkSection = linkSection;
			this.m_element = element;
		}

		// Token: 0x17006745 RID: 26437
		// (get) Token: 0x06015BA5 RID: 88997 RVA: 0x00853032 File Offset: 0x00851232
		public LinkSection LinkSection
		{
			get
			{
				return this.m_linkSection;
			}
		}

		// Token: 0x17006746 RID: 26438
		// (get) Token: 0x06015BA6 RID: 88998 RVA: 0x0085303A File Offset: 0x0085123A
		internal SPCustomActionGroupElement CustomActionGroupElement
		{
			get
			{
				return this.m_element;
			}
		}

		// Token: 0x0400DFF0 RID: 57328
		private LinkSection m_linkSection;

		// Token: 0x0400DFF1 RID: 57329
		private SPCustomActionGroupElement m_element;
	}
}
