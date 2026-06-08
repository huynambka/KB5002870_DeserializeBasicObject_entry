using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02000191 RID: 401
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class FCCResultValue
	{
		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001788 RID: 6024 RVA: 0x00199444 File Offset: 0x00197644
		public Utility.TriState Status
		{
			get
			{
				return this.m_fccStatus;
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001789 RID: 6025 RVA: 0x0019944C File Offset: 0x0019764C
		public FCCAction Action
		{
			get
			{
				return this.m_fccAction;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x0600178A RID: 6026 RVA: 0x00199454 File Offset: 0x00197654
		public string RediretUrl
		{
			get
			{
				if (this.m_fccAction != FCCAction.RedirectDirectly)
				{
					throw new InvalidOperationException();
				}
				return this.m_fccResultContent;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x0600178B RID: 6027 RVA: 0x0019946B File Offset: 0x0019766B
		public string HeadHtml
		{
			get
			{
				if (this.m_fccAction != FCCAction.PushFCCJavaScript)
				{
					throw new InvalidOperationException();
				}
				return this.m_fccResultContent;
			}
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x00199482 File Offset: 0x00197682
		public FCCResultValue(Utility.TriState status, FCCAction action, string content)
		{
			if (!action.FValidate())
			{
				throw new ArgumentException("Status parameter is not a valid FCCStatus type.");
			}
			this.m_fccStatus = status;
			this.m_fccAction = action;
			this.m_fccResultContent = content ?? string.Empty;
		}

		// Token: 0x04000AF8 RID: 2808
		private Utility.TriState m_fccStatus;

		// Token: 0x04000AF9 RID: 2809
		private FCCAction m_fccAction;

		// Token: 0x04000AFA RID: 2810
		private string m_fccResultContent;
	}
}
