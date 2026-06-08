using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D4C RID: 3404
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class InputFormRangeValidator : RangeValidator
	{
		// Token: 0x0600922D RID: 37421 RVA: 0x003EF861 File Offset: 0x003EDA61
		public InputFormRangeValidator()
		{
			InitializeWSSValidator.InitializeValidator(this);
		}

		// Token: 0x0600922E RID: 37422 RVA: 0x003EF86F File Offset: 0x003EDA6F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			base.Display = ValidatorDisplay.Dynamic;
			base.SetFocusOnError = true;
		}

		// Token: 0x0600922F RID: 37423 RVA: 0x003EF886 File Offset: 0x003EDA86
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

		// Token: 0x17002BD1 RID: 11217
		// (get) Token: 0x06009230 RID: 37424 RVA: 0x003EF8C4 File Offset: 0x003EDAC4
		// (set) Token: 0x06009231 RID: 37425 RVA: 0x003EF8F1 File Offset: 0x003EDAF1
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

		// Token: 0x17002BD2 RID: 11218
		// (get) Token: 0x06009232 RID: 37426 RVA: 0x003EF904 File Offset: 0x003EDB04
		// (set) Token: 0x06009233 RID: 37427 RVA: 0x003EF92D File Offset: 0x003EDB2D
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

		// Token: 0x17002BD3 RID: 11219
		// (get) Token: 0x06009234 RID: 37428 RVA: 0x003EF948 File Offset: 0x003EDB48
		// (set) Token: 0x06009235 RID: 37429 RVA: 0x003EF971 File Offset: 0x003EDB71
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

		// Token: 0x17002BD4 RID: 11220
		// (get) Token: 0x06009236 RID: 37430 RVA: 0x003EF989 File Offset: 0x003EDB89
		// (set) Token: 0x06009237 RID: 37431 RVA: 0x003EF9B8 File Offset: 0x003EDBB8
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

		// Token: 0x17002BD5 RID: 11221
		// (get) Token: 0x06009238 RID: 37432 RVA: 0x003EF9C8 File Offset: 0x003EDBC8
		// (set) Token: 0x06009239 RID: 37433 RVA: 0x003EF9EC File Offset: 0x003EDBEC
		internal string OriginalErrorMessage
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

		// Token: 0x0600923A RID: 37434 RVA: 0x003EF9FF File Offset: 0x003EDBFF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.OriginalErrorMessage = base.ErrorMessage;
			base.ErrorMessage = SPHttpUtility.HtmlEncode(base.ErrorMessage);
			base.OnPreRender(e);
		}
	}
}
