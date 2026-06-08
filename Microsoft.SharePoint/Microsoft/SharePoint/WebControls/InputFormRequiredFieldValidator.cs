using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D4A RID: 3402
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class InputFormRequiredFieldValidator : RequiredFieldValidator
	{
		// Token: 0x0600920F RID: 37391 RVA: 0x003EF432 File Offset: 0x003ED632
		public InputFormRequiredFieldValidator()
		{
			InitializeWSSValidator.InitializeValidator(this);
		}

		// Token: 0x06009210 RID: 37392 RVA: 0x003EF440 File Offset: 0x003ED640
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			base.Display = ValidatorDisplay.Dynamic;
			base.SetFocusOnError = true;
		}

		// Token: 0x06009211 RID: 37393 RVA: 0x003EF458 File Offset: 0x003ED658
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Page.IsPostBack && !string.IsNullOrEmpty(this.OriginalErrorMessage))
			{
				base.ErrorMessage = SPHttpUtility.NoEncode(this.OriginalErrorMessage);
				this.OriginalErrorMessage = null;
			}
			if (string.IsNullOrEmpty(base.ErrorMessage))
			{
				if (string.IsNullOrEmpty(this.FriendlyNameOfControlToValidate))
				{
					base.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("MissingRequiredField", new object[0]));
					return;
				}
				base.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("MissingRequiredFieldWithName", new object[] { this.FriendlyNameOfControlToValidate }));
			}
		}

		// Token: 0x17002BC6 RID: 11206
		// (get) Token: 0x06009212 RID: 37394 RVA: 0x003EF4FC File Offset: 0x003ED6FC
		// (set) Token: 0x06009213 RID: 37395 RVA: 0x003EF529 File Offset: 0x003ED729
		public string FriendlyNameOfControlToValidate
		{
			get
			{
				string text = (string)this.ViewState["FriendlyNameOfControlToValidate"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["FriendlyNameOfControlToValidate"] = value;
			}
		}

		// Token: 0x17002BC7 RID: 11207
		// (get) Token: 0x06009214 RID: 37396 RVA: 0x003EF53C File Offset: 0x003ED73C
		// (set) Token: 0x06009215 RID: 37397 RVA: 0x003EF569 File Offset: 0x003ED769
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

		// Token: 0x17002BC8 RID: 11208
		// (get) Token: 0x06009216 RID: 37398 RVA: 0x003EF57C File Offset: 0x003ED77C
		// (set) Token: 0x06009217 RID: 37399 RVA: 0x003EF5A5 File Offset: 0x003ED7A5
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

		// Token: 0x17002BC9 RID: 11209
		// (get) Token: 0x06009218 RID: 37400 RVA: 0x003EF5C0 File Offset: 0x003ED7C0
		// (set) Token: 0x06009219 RID: 37401 RVA: 0x003EF5E9 File Offset: 0x003ED7E9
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

		// Token: 0x17002BCA RID: 11210
		// (get) Token: 0x0600921A RID: 37402 RVA: 0x003EF601 File Offset: 0x003ED801
		// (set) Token: 0x0600921B RID: 37403 RVA: 0x003EF630 File Offset: 0x003ED830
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

		// Token: 0x17002BCB RID: 11211
		// (get) Token: 0x0600921C RID: 37404 RVA: 0x003EF640 File Offset: 0x003ED840
		// (set) Token: 0x0600921D RID: 37405 RVA: 0x003EF664 File Offset: 0x003ED864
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

		// Token: 0x0600921E RID: 37406 RVA: 0x003EF677 File Offset: 0x003ED877
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.OriginalErrorMessage = base.ErrorMessage;
			base.ErrorMessage = SPHttpUtility.HtmlEncode(base.ErrorMessage);
			base.OnPreRender(e);
		}
	}
}
