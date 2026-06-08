using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D4E RID: 3406
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class InputFormCustomValidator : CustomValidator
	{
		// Token: 0x0600924A RID: 37450 RVA: 0x003EFBE9 File Offset: 0x003EDDE9
		public InputFormCustomValidator()
		{
			InitializeWSSValidator.InitializeValidator(this);
		}

		// Token: 0x0600924B RID: 37451 RVA: 0x003EFBF7 File Offset: 0x003EDDF7
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			base.Display = ValidatorDisplay.Dynamic;
			base.SetFocusOnError = true;
		}

		// Token: 0x0600924C RID: 37452 RVA: 0x003EFC0E File Offset: 0x003EDE0E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Page.IsPostBack && !string.IsNullOrEmpty(this.OriginalErrorMessage))
			{
				base.ErrorMessage = SPHttpUtility.NoEncode(this.OriginalErrorMessage);
				this.OriginalErrorMessage = null;
			}
		}

		// Token: 0x17002BDB RID: 11227
		// (get) Token: 0x0600924D RID: 37453 RVA: 0x003EFC4C File Offset: 0x003EDE4C
		// (set) Token: 0x0600924E RID: 37454 RVA: 0x003EFC79 File Offset: 0x003EDE79
		public string ErrorImageUrl
		{
			get
			{
				string text = (string)this.ViewState["ErrorImageUrl"];
				if (text != null)
				{
					return text;
				}
				return "";
			}
			set
			{
				this.ViewState["ErrorImageUrl"] = value;
			}
		}

		// Token: 0x17002BDC RID: 11228
		// (get) Token: 0x0600924F RID: 37455 RVA: 0x003EFC8C File Offset: 0x003EDE8C
		// (set) Token: 0x06009250 RID: 37456 RVA: 0x003EFCB5 File Offset: 0x003EDEB5
		public bool BreakBefore
		{
			get
			{
				object obj = this.ViewState["BreakBefore"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["BreakBefore"] = value;
			}
		}

		// Token: 0x17002BDD RID: 11229
		// (get) Token: 0x06009251 RID: 37457 RVA: 0x003EFCD0 File Offset: 0x003EDED0
		// (set) Token: 0x06009252 RID: 37458 RVA: 0x003EFCF9 File Offset: 0x003EDEF9
		public bool BreakAfter
		{
			get
			{
				object obj = this.ViewState["BreakAfter"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["BreakAfter"] = value;
			}
		}

		// Token: 0x17002BDE RID: 11230
		// (get) Token: 0x06009253 RID: 37459 RVA: 0x003EFD11 File Offset: 0x003EDF11
		// (set) Token: 0x06009254 RID: 37460 RVA: 0x003EFD40 File Offset: 0x003EDF40
		public override string Text
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return WebControlUtility.GetValidatorText(this.ErrorImageUrl, (this.OriginalErrorMessage == null) ? base.ErrorMessage : this.OriginalErrorMessage, this.BreakBefore, this.BreakAfter);
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Text = SPHttpUtility.HtmlEncode(value);
			}
		}

		// Token: 0x17002BDF RID: 11231
		// (get) Token: 0x06009255 RID: 37461 RVA: 0x003EFD50 File Offset: 0x003EDF50
		// (set) Token: 0x06009256 RID: 37462 RVA: 0x003EFD74 File Offset: 0x003EDF74
		private string OriginalErrorMessage
		{
			get
			{
				return this.ViewState["OriginalErrorMessage"] as string;
			}
			set
			{
				this.ViewState["OriginalErrorMessage"] = value;
			}
		}

		// Token: 0x06009257 RID: 37463 RVA: 0x003EFD87 File Offset: 0x003EDF87
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.OriginalErrorMessage = base.ErrorMessage;
			base.ErrorMessage = SPHttpUtility.HtmlEncode(base.ErrorMessage);
			base.OnPreRender(e);
		}
	}
}
