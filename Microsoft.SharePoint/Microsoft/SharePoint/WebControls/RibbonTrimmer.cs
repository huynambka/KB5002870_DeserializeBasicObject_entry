using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200241E RID: 9246
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class RibbonTrimmer
	{
		// Token: 0x17006CFB RID: 27899
		// (get) Token: 0x06016B6C RID: 93036 RVA: 0x008ACA00 File Offset: 0x008AAC00
		public SPRibbon Ribbon
		{
			get
			{
				return this.ribbon;
			}
		}

		// Token: 0x17006CFC RID: 27900
		// (get) Token: 0x06016B6D RID: 93037 RVA: 0x008ACA08 File Offset: 0x008AAC08
		public SPList CurrentList
		{
			get
			{
				return this.currentList;
			}
		}

		// Token: 0x06016B6E RID: 93038 RVA: 0x008ACA10 File Offset: 0x008AAC10
		public RibbonTrimmer(SPRibbon ribbon)
		{
			if (ribbon == null)
			{
				throw new ArgumentNullException("ribbon");
			}
			this.ribbon = ribbon;
			this.currentList = SPContext.Current.List;
			this.ribbon.EnableVisibilityContext("PublishTabTrimmingVisibilityContext");
		}

		// Token: 0x06016B6F RID: 93039 RVA: 0x008ACA4D File Offset: 0x008AAC4D
		public void Trim()
		{
			if (this.ribbon != null && this.currentList != null)
			{
				this.TrimPublishTab();
				this.TrimPageTab();
				this.TrimFormatTextTab();
			}
		}

		// Token: 0x06016B70 RID: 93040 RVA: 0x008ACA74 File Offset: 0x008AAC74
		protected virtual void TrimPublishTab()
		{
			bool flag = true;
			flag &= this.TrimPublishingGroup();
			flag &= this.TrimWorkflowGroup();
			if (flag)
			{
				this.ribbon.TrimById("Ribbon.PublishTab", "PublishTabTrimmingVisibilityContext");
			}
		}

		// Token: 0x06016B71 RID: 93041 RVA: 0x008ACAB0 File Offset: 0x008AACB0
		protected virtual bool TrimPublishingGroup()
		{
			bool flag = true;
			if (this.currentList.EnableMinorVersions)
			{
				flag = false;
			}
			else
			{
				this.ribbon.TrimById("Ribbon.PublishTab.Publishing.Publish", "WSSPageStateVisibilityContext");
			}
			if (this.currentList.EnableModeration)
			{
				flag = false;
			}
			else
			{
				this.ribbon.TrimById("Ribbon.PublishTab.Publishing.Approve", "WSSPageStateVisibilityContext");
				this.ribbon.TrimById("Ribbon.PublishTab.Publishing.Reject", "WSSPageStateVisibilityContext");
			}
			return flag;
		}

		// Token: 0x06016B72 RID: 93042 RVA: 0x008ACB24 File Offset: 0x008AAD24
		protected virtual bool TrimWorkflowGroup()
		{
			bool flag = true;
			if (this.currentList.WorkflowsAssociated)
			{
				flag = false;
			}
			else
			{
				this.ribbon.TrimById("Ribbon.PublishTab.Workflow", "WSSPageStateVisibilityContext");
			}
			return flag;
		}

		// Token: 0x06016B73 RID: 93043 RVA: 0x008ACB5A File Offset: 0x008AAD5A
		protected virtual void TrimPageTab()
		{
			if (!this.currentList.EnableMinorVersions)
			{
				this.ribbon.TrimById("Ribbon.WikiPageTab.EditAndCheckout.SaveAndPublish");
			}
		}

		// Token: 0x06016B74 RID: 93044 RVA: 0x008ACB79 File Offset: 0x008AAD79
		protected virtual void TrimFormatTextTab()
		{
			if (!this.currentList.EnableMinorVersions)
			{
				this.ribbon.TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout.SaveAndPublish");
			}
		}

		// Token: 0x0400E861 RID: 59489
		public const string PublishTabTrimmingVisibilityContext = "PublishTabTrimmingVisibilityContext";

		// Token: 0x0400E862 RID: 59490
		private SPRibbon ribbon;

		// Token: 0x0400E863 RID: 59491
		private SPList currentList;
	}
}
