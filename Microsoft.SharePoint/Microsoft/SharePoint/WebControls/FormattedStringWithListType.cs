using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023D4 RID: 9172
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class FormattedStringWithListType : Control
	{
		// Token: 0x17006C0D RID: 27661
		// (get) Token: 0x0601689F RID: 92319 RVA: 0x0089F5D9 File Offset: 0x0089D7D9
		// (set) Token: 0x060168A0 RID: 92320 RVA: 0x0089F5E1 File Offset: 0x0089D7E1
		public string String
		{
			get
			{
				return this.m_str;
			}
			set
			{
				this.m_str = value;
			}
		}

		// Token: 0x17006C0E RID: 27662
		// (get) Token: 0x060168A1 RID: 92321 RVA: 0x0089F5EC File Offset: 0x0089D7EC
		// (set) Token: 0x060168A2 RID: 92322 RVA: 0x0089F615 File Offset: 0x0089D815
		public bool LowerCase
		{
			get
			{
				object obj = this.ViewState["LowerCase"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["LowerCase"] = value;
			}
		}

		// Token: 0x17006C0F RID: 27663
		// (get) Token: 0x060168A3 RID: 92323 RVA: 0x0089F630 File Offset: 0x0089D830
		// (set) Token: 0x060168A4 RID: 92324 RVA: 0x0089F659 File Offset: 0x0089D859
		public bool AllowSimpleTextFormatting
		{
			get
			{
				object obj = this.ViewState["AllowSimpleTextFormatting"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AllowSimpleTextFormatting"] = value;
			}
		}

		// Token: 0x17006C10 RID: 27664
		// (get) Token: 0x060168A5 RID: 92325 RVA: 0x0089F674 File Offset: 0x0089D874
		private SPList List
		{
			get
			{
				return SPControl.GetContextWeb(this.Context).Lists[SPRequestParameterUtility.GetValue<Guid?>(this.Context.Request, "List").Value];
			}
		}

		// Token: 0x060168A6 RID: 92326 RVA: 0x0089F6B4 File Offset: 0x0089D8B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			string text = SPUtility.FormatStringWithListType(this.m_str, this.List, this.LowerCase);
			if (this.AllowSimpleTextFormatting)
			{
				SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text, output);
				return;
			}
			SPHttpUtility.HtmlEncode(text, output);
		}

		// Token: 0x0400E698 RID: 59032
		private string m_str;
	}
}
