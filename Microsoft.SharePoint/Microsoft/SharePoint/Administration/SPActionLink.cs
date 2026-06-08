using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200070F RID: 1807
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPActionLink
	{
		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x0600466E RID: 18030 RVA: 0x0022D3CD File Offset: 0x0022B5CD
		public SPActionLinkType LinkType
		{
			get
			{
				return this.m_linkType;
			}
		}

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x0600466F RID: 18031 RVA: 0x0022D3D5 File Offset: 0x0022B5D5
		public string Url
		{
			get
			{
				return this.m_url;
			}
		}

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x06004670 RID: 18032 RVA: 0x0022D3DD File Offset: 0x0022B5DD
		public string PromptMessage
		{
			get
			{
				return this.m_promptMessage;
			}
		}

		// Token: 0x06004671 RID: 18033 RVA: 0x0022D3E5 File Offset: 0x0022B5E5
		public SPActionLink(SPActionLinkType linkType, string url, string promptMessage)
		{
			this.m_linkType = linkType;
			this.m_url = url;
			this.m_promptMessage = promptMessage;
		}

		// Token: 0x06004672 RID: 18034 RVA: 0x0022D402 File Offset: 0x0022B602
		public SPActionLink(string url)
		{
			this.m_linkType = SPActionLinkType.UserInterface;
			this.m_url = url;
		}

		// Token: 0x06004673 RID: 18035 RVA: 0x0022D418 File Offset: 0x0022B618
		public SPActionLink(SPActionLinkType linkType)
		{
			this.m_linkType = linkType;
		}

		// Token: 0x04002C97 RID: 11415
		private SPActionLinkType m_linkType;

		// Token: 0x04002C98 RID: 11416
		private string m_url;

		// Token: 0x04002C99 RID: 11417
		private string m_promptMessage;
	}
}
