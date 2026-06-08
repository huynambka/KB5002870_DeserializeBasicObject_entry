using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Internal.WebControls
{
	// Token: 0x0200227B RID: 8827
	[ParseChildren(ChildrenAsProperties = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ClientRenderBasedContent : WebControl, INamingContainer
	{
		// Token: 0x170066F0 RID: 26352
		// (get) Token: 0x06015A96 RID: 88726 RVA: 0x0084EE13 File Offset: 0x0084D013
		// (set) Token: 0x06015A97 RID: 88727 RVA: 0x0084EE1B File Offset: 0x0084D01B
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(ClientRenderBasedContent))]
		public ITemplate ClientRenderEnabledContent
		{
			get
			{
				return this.m_enabledClientRenderContent;
			}
			set
			{
				this.m_enabledClientRenderContent = value;
			}
		}

		// Token: 0x170066F1 RID: 26353
		// (get) Token: 0x06015A98 RID: 88728 RVA: 0x0084EE24 File Offset: 0x0084D024
		// (set) Token: 0x06015A99 RID: 88729 RVA: 0x0084EE2C File Offset: 0x0084D02C
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(ClientRenderBasedContent))]
		public ITemplate ClientRenderDisabledContent
		{
			get
			{
				return this.m_disabledClientRenderContent;
			}
			set
			{
				this.m_disabledClientRenderContent = value;
			}
		}

		// Token: 0x170066F2 RID: 26354
		// (get) Token: 0x06015A9A RID: 88730 RVA: 0x0084EE35 File Offset: 0x0084D035
		// (set) Token: 0x06015A9B RID: 88731 RVA: 0x0084EE3D File Offset: 0x0084D03D
		public string ExpFeature { get; set; }

		// Token: 0x170066F3 RID: 26355
		// (get) Token: 0x06015A9C RID: 88732 RVA: 0x0084EE46 File Offset: 0x0084D046
		// (set) Token: 0x06015A9D RID: 88733 RVA: 0x0084EE4E File Offset: 0x0084D04E
		public string KillSwitchId { get; set; }

		// Token: 0x170066F4 RID: 26356
		// (get) Token: 0x06015A9E RID: 88734 RVA: 0x0084EE57 File Offset: 0x0084D057
		// (set) Token: 0x06015A9F RID: 88735 RVA: 0x0084EE5F File Offset: 0x0084D05F
		public string KillSwitchLastModifiedDate { get; set; }

		// Token: 0x170066F5 RID: 26357
		// (get) Token: 0x06015AA0 RID: 88736 RVA: 0x0084EE68 File Offset: 0x0084D068
		// (set) Token: 0x06015AA1 RID: 88737 RVA: 0x0084EE70 File Offset: 0x0084D070
		public string KillSwitchLabel { get; set; }

		// Token: 0x06015AA2 RID: 88738 RVA: 0x0084EE79 File Offset: 0x0084D079
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x170066F6 RID: 26358
		// (get) Token: 0x06015AA3 RID: 88739 RVA: 0x0084EE88 File Offset: 0x0084D088
		public override ControlCollection Controls
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x06015AA4 RID: 88740 RVA: 0x0084EE98 File Offset: 0x0084D098
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.m_enabledClientRenderContent != null && this.ShouldRenderEnabledContent)
			{
				this.m_enabledClientRenderContent.InstantiateIn(this);
				ULS.SendTraceTag(19219412U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ClientRenderBasedContent: EnableContents Render");
			}
			if (this.m_disabledClientRenderContent != null && !this.ShouldRenderEnabledContent)
			{
				this.m_disabledClientRenderContent.InstantiateIn(this);
				ULS.SendTraceTag(19219413U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ClientRenderBasedContent: DisableContents Render");
			}
		}

		// Token: 0x170066F7 RID: 26359
		// (get) Token: 0x06015AA5 RID: 88741 RVA: 0x0084EF14 File Offset: 0x0084D114
		private bool ShouldRenderEnabledContent
		{
			get
			{
				if (this.m_shouldRender == null)
				{
					this.m_shouldRender = new bool?(this.CheckKillSwitchNotActivated() && this.CheckIsClientRender());
				}
				return this.m_shouldRender.Value;
			}
		}

		// Token: 0x06015AA6 RID: 88742 RVA: 0x0084EF4C File Offset: 0x0084D14C
		private bool CheckIsClientRender()
		{
			SPWOPIAction spwopiAction = SPWOPIHost.GetSPWopiAction(HttpContext.Current);
			string text = string.Empty;
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				text = HttpContext.Current.Request.Params["QUERY_STRING"];
			}
			return !string.IsNullOrEmpty(text) && SPWOPIHost.IsClientRenderEnabled(text) && (spwopiAction == SPWOPIAction.EmbedView || spwopiAction == SPWOPIAction.EmbedEdit);
		}

		// Token: 0x06015AA7 RID: 88743 RVA: 0x0084EFB4 File Offset: 0x0084D1B4
		private bool CheckKillSwitchNotActivated()
		{
			Guid empty = Guid.Empty;
			bool flag = false;
			if (!string.IsNullOrEmpty(this.KillSwitchId))
			{
				empty = new Guid(this.KillSwitchId);
			}
			if (Guid.Empty != empty)
			{
				ULS.SendTraceTag(19219414U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ClientRenderBasedContent: Last modified date provided with KillSwitchId: {0}, Label provided with KillSwitchId: {1}", new object[] { this.KillSwitchLastModifiedDate, this.KillSwitchLabel });
			}
			if (Guid.Empty == empty || !SPKillSwitch.IsActivated(empty, this.KillSwitchLastModifiedDate, this.KillSwitchLabel))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0400DFA1 RID: 57249
		private ITemplate m_enabledClientRenderContent;

		// Token: 0x0400DFA2 RID: 57250
		private ITemplate m_disabledClientRenderContent;

		// Token: 0x0400DFA3 RID: 57251
		private bool? m_shouldRender = null;
	}
}
