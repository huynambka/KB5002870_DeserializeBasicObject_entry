using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200222A RID: 8746
	[ParseChildren(ChildrenAsProperties = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class LanguageSpecificContent : SPControl, INamingContainer
	{
		// Token: 0x17006605 RID: 26117
		// (get) Token: 0x06015774 RID: 87924 RVA: 0x00840292 File Offset: 0x0083E492
		// (set) Token: 0x06015775 RID: 87925 RVA: 0x0084029A File Offset: 0x0083E49A
		public string Languages { get; set; }

		// Token: 0x17006606 RID: 26118
		// (get) Token: 0x06015776 RID: 87926 RVA: 0x008402A3 File Offset: 0x0083E4A3
		// (set) Token: 0x06015777 RID: 87927 RVA: 0x008402AB File Offset: 0x0083E4AB
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(LanguageSpecificContent))]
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

		// Token: 0x06015778 RID: 87928 RVA: 0x008402B4 File Offset: 0x0083E4B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb == null)
			{
				return;
			}
			bool flag = false;
			if (!string.IsNullOrEmpty(this.Languages))
			{
				uint language = contextWeb.Language;
				string[] array = this.Languages.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					string text2 = text.Trim();
					uint num;
					if (uint.TryParse(text2, out num) && num == language)
					{
						flag = true;
						break;
					}
				}
			}
			if (this.m_template != null && flag)
			{
				this.m_template.InstantiateIn(this);
			}
		}

		// Token: 0x17006607 RID: 26119
		// (get) Token: 0x06015779 RID: 87929 RVA: 0x00840361 File Offset: 0x0083E561
		public override ControlCollection Controls
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x0601577A RID: 87930 RVA: 0x0084036F File Offset: 0x0083E56F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.EnsureChildControls();
		}

		// Token: 0x0400DE63 RID: 56931
		private ITemplate m_template;
	}
}
