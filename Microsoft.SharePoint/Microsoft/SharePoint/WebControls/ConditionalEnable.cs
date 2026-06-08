using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023E2 RID: 9186
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ConditionalEnable : Control
	{
		// Token: 0x17006C32 RID: 27698
		// (get) Token: 0x06016913 RID: 92435 RVA: 0x008A1394 File Offset: 0x0089F594
		// (set) Token: 0x06016912 RID: 92434 RVA: 0x008A138B File Offset: 0x0089F58B
		public string ControlToEvaluate
		{
			get
			{
				return this.m_controlToEvaluate;
			}
			set
			{
				this.m_controlToEvaluate = value;
			}
		}

		// Token: 0x17006C33 RID: 27699
		// (get) Token: 0x06016914 RID: 92436 RVA: 0x008A139C File Offset: 0x0089F59C
		// (set) Token: 0x06016915 RID: 92437 RVA: 0x008A13A4 File Offset: 0x0089F5A4
		public string Control1
		{
			get
			{
				return this.m_controlId1;
			}
			set
			{
				this.m_controlId1 = value;
			}
		}

		// Token: 0x17006C34 RID: 27700
		// (get) Token: 0x06016916 RID: 92438 RVA: 0x008A13AD File Offset: 0x0089F5AD
		// (set) Token: 0x06016917 RID: 92439 RVA: 0x008A13B5 File Offset: 0x0089F5B5
		public string Control2
		{
			get
			{
				return this.m_controlId2;
			}
			set
			{
				this.m_controlId2 = value;
			}
		}

		// Token: 0x17006C35 RID: 27701
		// (get) Token: 0x06016918 RID: 92440 RVA: 0x008A13BE File Offset: 0x0089F5BE
		// (set) Token: 0x06016919 RID: 92441 RVA: 0x008A13C6 File Offset: 0x0089F5C6
		public string Control3
		{
			get
			{
				return this.m_controlId3;
			}
			set
			{
				this.m_controlId3 = value;
			}
		}

		// Token: 0x0601691A RID: 92442 RVA: 0x008A13D0 File Offset: 0x0089F5D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("new Array(\"");
			stringBuilder.Append(this.FindControl(this.ControlToEvaluate).ClientID);
			stringBuilder.Append("\"");
			if (!string.IsNullOrEmpty(this.m_controlId1))
			{
				stringBuilder.Append(",");
				stringBuilder.Append("\"");
				stringBuilder.Append(this.FindControl(this.m_controlId1).ClientID);
				stringBuilder.Append("\"");
			}
			if (!string.IsNullOrEmpty(this.m_controlId2))
			{
				stringBuilder.Append(",");
				stringBuilder.Append("\"");
				stringBuilder.Append(this.FindControl(this.m_controlId2).ClientID);
				stringBuilder.Append("\"");
			}
			if (!string.IsNullOrEmpty(this.m_controlId3))
			{
				stringBuilder.Append(",");
				stringBuilder.Append("\"");
				stringBuilder.Append(this.FindControl(this.m_controlId3).ClientID);
				stringBuilder.Append("\"");
			}
			stringBuilder.Append(")");
			SPPageContentManager.RegisterArrayDeclaration(this.Page, "g_conditionalEnable", stringBuilder.ToString());
			ScriptLink.Register(this, this.Page, "groupeditempicker.js", false);
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(ConditionalEnable), "startup", "ProcessConditions();");
		}

		// Token: 0x0400E6C2 RID: 59074
		private string m_controlToEvaluate;

		// Token: 0x0400E6C3 RID: 59075
		private string m_controlId1;

		// Token: 0x0400E6C4 RID: 59076
		private string m_controlId2;

		// Token: 0x0400E6C5 RID: 59077
		private string m_controlId3;
	}
}
