using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002229 RID: 8745
	[ParseChildren(ChildrenAsProperties = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class UIVersionedContent : SPControl, INamingContainer
	{
		// Token: 0x17006602 RID: 26114
		// (get) Token: 0x0601576C RID: 87916 RVA: 0x008401F0 File Offset: 0x0083E3F0
		// (set) Token: 0x0601576D RID: 87917 RVA: 0x008401F8 File Offset: 0x0083E3F8
		public string UIVersion
		{
			get
			{
				return this.m_verUI;
			}
			set
			{
				this.m_verUI = value;
			}
		}

		// Token: 0x17006603 RID: 26115
		// (get) Token: 0x0601576E RID: 87918 RVA: 0x00840201 File Offset: 0x0083E401
		// (set) Token: 0x0601576F RID: 87919 RVA: 0x00840209 File Offset: 0x0083E409
		[TemplateContainer(typeof(UIVersionedContent))]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate ContentTemplate
		{
			get
			{
				return this.m_template;
			}
			set
			{
				this.m_template = value;
			}
		}

		// Token: 0x06015770 RID: 87920 RVA: 0x00840214 File Offset: 0x0083E414
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (this.m_template != null && contextWeb != null && SPUtility.UIVersionsAreCompatible(contextWeb.UIVersion, this.UIVersion))
			{
				this.m_template.InstantiateIn(this);
			}
		}

		// Token: 0x17006604 RID: 26116
		// (get) Token: 0x06015771 RID: 87921 RVA: 0x00840262 File Offset: 0x0083E462
		public override ControlCollection Controls
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x06015772 RID: 87922 RVA: 0x00840270 File Offset: 0x0083E470
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x0400DE61 RID: 56929
		private string m_verUI = "3";

		// Token: 0x0400DE62 RID: 56930
		private ITemplate m_template;
	}
}
