using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D4B RID: 3403
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class InputFormCompareValidator : CompareValidator
	{
		// Token: 0x0600921F RID: 37407 RVA: 0x003EF69D File Offset: 0x003ED89D
		public InputFormCompareValidator()
		{
			InitializeWSSValidator.InitializeValidator(this);
		}

		// Token: 0x06009220 RID: 37408 RVA: 0x003EF6AB File Offset: 0x003ED8AB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			base.Display = ValidatorDisplay.Dynamic;
			base.SetFocusOnError = true;
		}

		// Token: 0x06009221 RID: 37409 RVA: 0x003EF6C2 File Offset: 0x003ED8C2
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

		// Token: 0x17002BCC RID: 11212
		// (get) Token: 0x06009222 RID: 37410 RVA: 0x003EF700 File Offset: 0x003ED900
		// (set) Token: 0x06009223 RID: 37411 RVA: 0x003EF72D File Offset: 0x003ED92D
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

		// Token: 0x17002BCD RID: 11213
		// (get) Token: 0x06009224 RID: 37412 RVA: 0x003EF740 File Offset: 0x003ED940
		// (set) Token: 0x06009225 RID: 37413 RVA: 0x003EF769 File Offset: 0x003ED969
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

		// Token: 0x17002BCE RID: 11214
		// (get) Token: 0x06009226 RID: 37414 RVA: 0x003EF784 File Offset: 0x003ED984
		// (set) Token: 0x06009227 RID: 37415 RVA: 0x003EF7AD File Offset: 0x003ED9AD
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

		// Token: 0x17002BCF RID: 11215
		// (get) Token: 0x06009228 RID: 37416 RVA: 0x003EF7C5 File Offset: 0x003ED9C5
		// (set) Token: 0x06009229 RID: 37417 RVA: 0x003EF7F4 File Offset: 0x003ED9F4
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

		// Token: 0x17002BD0 RID: 11216
		// (get) Token: 0x0600922A RID: 37418 RVA: 0x003EF804 File Offset: 0x003EDA04
		// (set) Token: 0x0600922B RID: 37419 RVA: 0x003EF828 File Offset: 0x003EDA28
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

		// Token: 0x0600922C RID: 37420 RVA: 0x003EF83B File Offset: 0x003EDA3B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.OriginalErrorMessage = base.ErrorMessage;
			base.ErrorMessage = SPHttpUtility.HtmlEncode(base.ErrorMessage);
			base.OnPreRender(e);
		}
	}
}
