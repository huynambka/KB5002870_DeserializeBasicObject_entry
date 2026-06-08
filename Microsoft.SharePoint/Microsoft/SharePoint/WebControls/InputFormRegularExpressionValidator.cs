using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D4D RID: 3405
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class InputFormRegularExpressionValidator : RegularExpressionValidator
	{
		// Token: 0x0600923B RID: 37435 RVA: 0x003EFA25 File Offset: 0x003EDC25
		public InputFormRegularExpressionValidator()
		{
			InitializeWSSValidator.InitializeValidator(this);
		}

		// Token: 0x0600923C RID: 37436 RVA: 0x003EFA33 File Offset: 0x003EDC33
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			base.Display = ValidatorDisplay.Dynamic;
			base.SetFocusOnError = true;
		}

		// Token: 0x0600923D RID: 37437 RVA: 0x003EFA4A File Offset: 0x003EDC4A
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

		// Token: 0x0600923E RID: 37438 RVA: 0x003EFA85 File Offset: 0x003EDC85
		protected override bool EvaluateIsValid()
		{
			return true;
		}

		// Token: 0x17002BD6 RID: 11222
		// (get) Token: 0x0600923F RID: 37439 RVA: 0x003EFA88 File Offset: 0x003EDC88
		// (set) Token: 0x06009240 RID: 37440 RVA: 0x003EFAB5 File Offset: 0x003EDCB5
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

		// Token: 0x17002BD7 RID: 11223
		// (get) Token: 0x06009241 RID: 37441 RVA: 0x003EFAC8 File Offset: 0x003EDCC8
		// (set) Token: 0x06009242 RID: 37442 RVA: 0x003EFAF1 File Offset: 0x003EDCF1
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

		// Token: 0x17002BD8 RID: 11224
		// (get) Token: 0x06009243 RID: 37443 RVA: 0x003EFB0C File Offset: 0x003EDD0C
		// (set) Token: 0x06009244 RID: 37444 RVA: 0x003EFB35 File Offset: 0x003EDD35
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

		// Token: 0x17002BD9 RID: 11225
		// (get) Token: 0x06009245 RID: 37445 RVA: 0x003EFB4D File Offset: 0x003EDD4D
		// (set) Token: 0x06009246 RID: 37446 RVA: 0x003EFB7C File Offset: 0x003EDD7C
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

		// Token: 0x17002BDA RID: 11226
		// (get) Token: 0x06009247 RID: 37447 RVA: 0x003EFB8C File Offset: 0x003EDD8C
		// (set) Token: 0x06009248 RID: 37448 RVA: 0x003EFBB0 File Offset: 0x003EDDB0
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

		// Token: 0x06009249 RID: 37449 RVA: 0x003EFBC3 File Offset: 0x003EDDC3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.OriginalErrorMessage = base.ErrorMessage;
			base.ErrorMessage = SPHttpUtility.HtmlEncode(base.ErrorMessage);
			base.OnPreRender(e);
		}
	}
}
