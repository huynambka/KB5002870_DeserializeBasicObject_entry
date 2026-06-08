using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022B0 RID: 8880
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class UrlField : BaseFieldControl
	{
		// Token: 0x170067B8 RID: 26552
		// (get) Token: 0x06015CD8 RID: 89304 RVA: 0x0085A99C File Offset: 0x00858B9C
		// (set) Token: 0x06015CD9 RID: 89305 RVA: 0x0085A9F3 File Offset: 0x00858BF3
		public virtual string Text
		{
			get
			{
				this.EnsureChildControls();
				if (base.ControlMode != SPControlMode.Display)
				{
					return this.textBox.Text;
				}
				object itemFieldValue = this.ItemFieldValue;
				if (itemFieldValue == null)
				{
					return string.Empty;
				}
				if (itemFieldValue is SPFieldUrlValue)
				{
					return ((SPFieldUrlValue)this.ItemFieldValue).Description;
				}
				return itemFieldValue.ToString();
			}
			set
			{
				this.EnsureChildControls();
				this.textBox.Text = value;
			}
		}

		// Token: 0x170067B9 RID: 26553
		// (get) Token: 0x06015CDA RID: 89306 RVA: 0x0085AA08 File Offset: 0x00858C08
		// (set) Token: 0x06015CDB RID: 89307 RVA: 0x0085AA5F File Offset: 0x00858C5F
		public virtual string Url
		{
			get
			{
				this.EnsureChildControls();
				if (base.ControlMode != SPControlMode.Display)
				{
					return this.urlBox.Text;
				}
				object itemFieldValue = this.ItemFieldValue;
				if (itemFieldValue == null)
				{
					return string.Empty;
				}
				if (itemFieldValue is SPFieldUrlValue)
				{
					return ((SPFieldUrlValue)this.ItemFieldValue).Url;
				}
				return itemFieldValue.ToString();
			}
			set
			{
				this.EnsureChildControls();
				this.urlBox.Text = value;
			}
		}

		// Token: 0x170067BA RID: 26554
		// (get) Token: 0x06015CDC RID: 89308 RVA: 0x0085AA73 File Offset: 0x00858C73
		// (set) Token: 0x06015CDD RID: 89309 RVA: 0x0085AAAC File Offset: 0x00858CAC
		public override string CssClass
		{
			get
			{
				if (this.m_cssClass == null)
				{
					if (this.DisplaySize > 0 || base.IsInInlineEditMode)
					{
						this.m_cssClass = "ms-input";
					}
					else
					{
						this.m_cssClass = "ms-long";
					}
				}
				return this.m_cssClass;
			}
			set
			{
				this.m_cssClass = value;
			}
		}

		// Token: 0x170067BB RID: 26555
		// (get) Token: 0x06015CDE RID: 89310 RVA: 0x0085AAB5 File Offset: 0x00858CB5
		protected override string DefaultTemplateName
		{
			get
			{
				return "UrlField";
			}
		}

		// Token: 0x170067BC RID: 26556
		// (get) Token: 0x06015CDF RID: 89311 RVA: 0x0085AABC File Offset: 0x00858CBC
		// (set) Token: 0x06015CE0 RID: 89312 RVA: 0x0085AB18 File Offset: 0x00858D18
		public override object Value
		{
			get
			{
				string text = this.Url.Trim();
				if (string.IsNullOrEmpty(text) || text == "http://")
				{
					return null;
				}
				return new SPFieldUrlValue
				{
					Url = this.Url.Trim(),
					Description = this.Text.Trim()
				};
			}
			set
			{
				if (value != null)
				{
					SPFieldUrlValue spfieldUrlValue;
					if (value is SPFieldUrlValue)
					{
						spfieldUrlValue = (SPFieldUrlValue)value;
					}
					else
					{
						if (!(value is string))
						{
							throw new ArgumentException();
						}
						spfieldUrlValue = new SPFieldUrlValue((string)value);
					}
					this.Url = spfieldUrlValue.Url;
					this.Text = spfieldUrlValue.Description;
				}
			}
		}

		// Token: 0x06015CE1 RID: 89313 RVA: 0x0085AB70 File Offset: 0x00858D70
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Field == null)
			{
				return;
			}
			if (!this.Page.IsPostBack && base.ControlMode != SPControlMode.Display && (this.ItemFieldValue == null || (this.ItemFieldValue is string && ((string)this.ItemFieldValue).Length == 0)))
			{
				this.Url = "http://";
			}
		}

		// Token: 0x06015CE2 RID: 89314 RVA: 0x0085ABD5 File Offset: 0x00858DD5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (this.urlBox != null)
			{
				this.urlBox.Focus();
			}
		}

		// Token: 0x06015CE3 RID: 89315 RVA: 0x0085ABFC File Offset: 0x00858DFC
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.urlBox != null && this.testHyperLinkControl != null)
			{
				this.testHyperLinkControl.NavigateUrl = "javascript:TestURL('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.urlBox.ClientID) + "')";
			}
		}

		// Token: 0x06015CE4 RID: 89316 RVA: 0x0085AC4C File Offset: 0x00858E4C
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			if ((SPFieldUrl)this.Field == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			this.urlBox = (TextBox)this.TemplateContainer.FindControl("UrlFieldUrl");
			this.textBox = (TextBox)this.TemplateContainer.FindControl("UrlFieldDescription");
			this.testHyperLinkControl = (HyperLink)this.TemplateContainer.FindControl("UrlControlId");
			if (this.urlBox == null || this.textBox == null || this.testHyperLinkControl == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "UrlField" }));
			}
			this.urlBox.TabIndex = this.TabIndex;
			this.textBox.TabIndex = this.TabIndex;
			this.urlBox.CssClass = this.CssClass;
			this.textBox.CssClass = this.CssClass;
			if (string.IsNullOrEmpty(this.urlBox.ToolTip))
			{
				this.urlBox.ToolTip = base.FieldTitle;
			}
			if (string.IsNullOrEmpty(this.textBox.ToolTip))
			{
				this.textBox.ToolTip = SPResource.GetString("URLFieldDescriptionToolTip", new object[0]);
			}
			if (this.DisplaySize > 0)
			{
				string text = Convert.ToString(this.DisplaySize, CultureInfo.InvariantCulture);
				this.urlBox.Attributes["Size"] = text;
				this.textBox.Attributes["Size"] = text;
			}
			if (!string.IsNullOrEmpty(this.Field.IMEMode))
			{
				this.urlBox.Style.Add("ime-mode", this.Field.IMEMode);
				this.textBox.Style.Add("ime-mode", this.Field.IMEMode);
			}
			this.urlBox.Attributes["onfocus"] = "this.select();";
			this.testHyperLinkControl.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("HyperLinkClickHereToTestText", new object[0]));
			CustomValidator customValidator = new CustomValidator();
			customValidator.ForeColor = Color.Empty;
			customValidator.CssClass = "ms-formvalidation";
			customValidator.ControlToValidate = this.urlBox.ID;
			customValidator.Display = ValidatorDisplay.Dynamic;
			customValidator.Enabled = true;
			customValidator.SetFocusOnError = true;
			customValidator.EnableClientScript = false;
			customValidator.ServerValidate += this.MaxLengthUrlField_ServerValidate;
			this.TemplateContainer.Controls.Add(customValidator);
			if (this.Field.Required)
			{
				RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
				requiredFieldValidator.ControlToValidate = this.urlBox.ID;
				requiredFieldValidator.Display = ValidatorDisplay.Dynamic;
				requiredFieldValidator.ForeColor = Color.Empty;
				requiredFieldValidator.CssClass = "ms-formvalidation";
				string text2 = SPResource.GetString("MissingRequiredField", new object[0]);
				requiredFieldValidator.ErrorMessage = "<span role=\"alert\" >" + SPHttpUtility.HtmlEncode(text2) + "</span><br/>";
				requiredFieldValidator.SetFocusOnError = true;
				requiredFieldValidator.EnableClientScript = false;
				this.TemplateContainer.Controls.Add(requiredFieldValidator);
				RequiredFieldValidator requiredFieldValidator2 = new RequiredFieldValidator();
				requiredFieldValidator2.ControlToValidate = this.urlBox.ID;
				requiredFieldValidator2.Display = ValidatorDisplay.Dynamic;
				requiredFieldValidator2.InitialValue = "http://";
				requiredFieldValidator2.ForeColor = Color.Empty;
				requiredFieldValidator2.CssClass = "ms-formvalidation";
				text2 = SPResource.GetString("MissingRequiredField", new object[0]);
				requiredFieldValidator2.ErrorMessage = "<span role=\"alert\" >" + SPHttpUtility.HtmlEncode(text2) + "</span><br/>";
				requiredFieldValidator2.SetFocusOnError = true;
				requiredFieldValidator2.EnableClientScript = false;
				this.TemplateContainer.Controls.Add(requiredFieldValidator2);
			}
		}

		// Token: 0x06015CE5 RID: 89317 RVA: 0x0085B010 File Offset: 0x00859210
		protected void MaxLengthUrlField_ServerValidate(object sender, ServerValidateEventArgs args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			if (args.Value != null && (long)args.Value.Trim().Length > 255L)
			{
				base.IsValid = false;
				base.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentCulture, "MaxLengthFieldError", new object[0]), new object[] { 255L.ToString(CultureInfo.CurrentCulture) }));
			}
		}

		// Token: 0x0400E059 RID: 57433
		private const string defaultProtocol = "http://";

		// Token: 0x0400E05A RID: 57434
		protected TextBox textBox;

		// Token: 0x0400E05B RID: 57435
		protected TextBox urlBox;

		// Token: 0x0400E05C RID: 57436
		protected HyperLink testHyperLinkControl;

		// Token: 0x0400E05D RID: 57437
		private string m_cssClass;
	}
}
