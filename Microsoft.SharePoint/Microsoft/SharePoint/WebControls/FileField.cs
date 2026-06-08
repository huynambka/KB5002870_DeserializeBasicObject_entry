using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022B2 RID: 8882
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FileField : BaseFieldControl
	{
		// Token: 0x170067C1 RID: 26561
		// (get) Token: 0x06015CEF RID: 89327 RVA: 0x0085B394 File Offset: 0x00859594
		// (set) Token: 0x06015CF0 RID: 89328 RVA: 0x0085B401 File Offset: 0x00859601
		public virtual string Text
		{
			get
			{
				if (base.ControlMode == SPControlMode.Display)
				{
					return (string)this.ItemFieldValue;
				}
				this.EnsureChildControls();
				if (base.ControlMode == SPControlMode.New && !base.ItemContext.FormContext.IsFolder)
				{
					return this.fileControl.Value;
				}
				if (this.textBox == null)
				{
					return string.Empty;
				}
				return this.textBox.Text.Trim();
			}
			set
			{
				this.EnsureChildControls();
				if ((base.ControlMode != SPControlMode.New || base.ItemContext.FormContext.IsFolder) && !string.IsNullOrEmpty(value))
				{
					this.textBox.Text = value.Trim();
				}
			}
		}

		// Token: 0x170067C2 RID: 26562
		// (get) Token: 0x06015CF1 RID: 89329 RVA: 0x0085B440 File Offset: 0x00859640
		// (set) Token: 0x06015CF2 RID: 89330 RVA: 0x0085B4A8 File Offset: 0x008596A8
		public override object Value
		{
			get
			{
				string text = null;
				string text2 = (string)this.ItemFieldValue;
				if (!base.ItemContext.FormContext.IsFolder && !string.IsNullOrEmpty(text2))
				{
					int num = text2.LastIndexOf('.');
					if (num > 0)
					{
						text = text2.Substring(num);
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					return this.Text;
				}
				return this.Text + text;
			}
			set
			{
				string text = (string)value;
				if (base.ItemContext.FormContext.IsFolder || string.IsNullOrEmpty(text))
				{
					this.Text = text;
					return;
				}
				int num = text.LastIndexOf('.');
				if (num > 0)
				{
					this.Text = text.Substring(0, num);
					return;
				}
				this.Text = text;
			}
		}

		// Token: 0x170067C3 RID: 26563
		// (get) Token: 0x06015CF3 RID: 89331 RVA: 0x0085B504 File Offset: 0x00859704
		// (set) Token: 0x06015CF4 RID: 89332 RVA: 0x0085B551 File Offset: 0x00859751
		public override string CssClass
		{
			get
			{
				if (this.m_cssClass == null)
				{
					if (base.ItemContext.FormContext.IsFolder && !base.IsInInlineEditMode)
					{
						this.m_cssClass = "ms-long";
					}
					else
					{
						this.m_cssClass = "ms-input";
					}
				}
				return this.m_cssClass;
			}
			set
			{
				this.m_cssClass = value;
			}
		}

		// Token: 0x170067C4 RID: 26564
		// (get) Token: 0x06015CF5 RID: 89333 RVA: 0x0085B55A File Offset: 0x0085975A
		protected override string DefaultTemplateName
		{
			get
			{
				return "FileFieldNew";
			}
		}

		// Token: 0x170067C5 RID: 26565
		// (get) Token: 0x06015CF6 RID: 89334 RVA: 0x0085B561 File Offset: 0x00859761
		protected override string DefaultAlternateTemplateName
		{
			get
			{
				return "FileFieldEdit";
			}
		}

		// Token: 0x170067C6 RID: 26566
		// (get) Token: 0x06015CF7 RID: 89335 RVA: 0x0085B568 File Offset: 0x00859768
		// (set) Token: 0x06015CF8 RID: 89336 RVA: 0x0085B59A File Offset: 0x0085979A
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return (base.ItemContext.FormContext.IsFolder || base.List == null || base.List.BaseType == SPBaseType.DocumentLibrary) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170067C7 RID: 26567
		// (get) Token: 0x06015CF9 RID: 89337 RVA: 0x0085B5A3 File Offset: 0x008597A3
		protected override ITemplate ControlTemplate
		{
			get
			{
				if (base.ControlMode == SPControlMode.New && !base.ItemContext.FormContext.IsFolder)
				{
					return base.Template;
				}
				return base.AlternateTemplate;
			}
		}

		// Token: 0x06015CFA RID: 89338 RVA: 0x0085B5CD File Offset: 0x008597CD
		public override void UpdateFieldValueInItem()
		{
			if (base.ControlMode == SPControlMode.Edit)
			{
				this.Validate();
				if (base.IsValid)
				{
					base.UpdateFieldValueInItem();
				}
			}
		}

		// Token: 0x06015CFB RID: 89339 RVA: 0x0085B5EC File Offset: 0x008597EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid || !this.Visible)
			{
				return;
			}
			base.Validate();
			if ((base.ControlMode != SPControlMode.New || base.ItemContext.FormContext.IsFolder) && !string.IsNullOrEmpty(this.Text))
			{
				if (!SPUrlUtility.IsLegalFileNameForContextWeb(this.Text))
				{
					base.ErrorMessage = SPResource.GetString("InvalidFileOrFolderName", new object[] { this.Text });
					base.IsValid = false;
					return;
				}
				if (SPUtility.EndsWithAspNetSuffix(this.Text))
				{
					base.ErrorMessage = SPResource.GetString("NoAspNetSuffix", new object[] { this.Text });
					base.IsValid = false;
				}
			}
		}

		// Token: 0x06015CFC RID: 89340 RVA: 0x0085B6AC File Offset: 0x008598AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (base.ControlMode == SPControlMode.New && !base.ItemContext.FormContext.IsFolder)
			{
				if (this.fileControl != null)
				{
					this.fileControl.Focus();
					return;
				}
			}
			else if (this.textBox != null)
			{
				this.textBox.Focus();
			}
		}

		// Token: 0x06015CFD RID: 89341 RVA: 0x0085B70C File Offset: 0x0085990C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			if (!base.ItemContext.FormContext.IsFolder && base.List != null && base.List.BaseType != SPBaseType.DocumentLibrary)
			{
				return;
			}
			SPFieldFile spfieldFile = (SPFieldFile)this.Field;
			if (spfieldFile == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			if (base.ControlMode == SPControlMode.New && !base.ItemContext.FormContext.IsFolder)
			{
				this.fileControl = (HtmlInputFile)this.TemplateContainer.FindControl("onetidIOFile");
				if (this.fileControl == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "FileFieldNew" }));
				}
				this.fileControl.Attributes["Title"] = SPHttpUtility.HtmlEncode(spfieldFile.Title);
				string text = this.Web.Url + "/_vti_bin/shtml.dll/" + base.List.Forms[PAGETYPE.PAGE_NEWFORM].Url;
				Literal literal = (Literal)this.TemplateContainer.FindControl("PostURL");
				if (literal == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "FileFieldNew" }));
				}
				literal.Text = SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(text, true)));
				Literal literal2 = (Literal)this.TemplateContainer.FindControl("ConfirmationURL");
				if (literal2 == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "FileFieldNew" }));
				}
				literal2.Text = SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncodeEx(base.RedirectUrl, true));
				Literal literal3 = (Literal)this.TemplateContainer.FindControl("destination");
				if (literal2 == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "FileFieldNew" }));
				}
				string text2 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "RootFolder");
				if (string.IsNullOrEmpty(text2))
				{
					text2 = SPResourcePath.GetDecodedUrlOrDefault(base.List.RootFolder.ServerRelativePath);
				}
				literal3.Text = SPHttpUtility.HtmlEncode(text2);
			}
			else
			{
				this.textBox = (TextBox)this.TemplateContainer.FindControl("FileFieldEdit");
				if (this.textBox == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "FileFieldEdit" }));
				}
				this.textBox.ID = "onetidIOFile";
				this.textBox.TabIndex = this.TabIndex;
				this.textBox.CssClass = this.CssClass;
				if (string.IsNullOrEmpty(this.textBox.ToolTip))
				{
					this.textBox.ToolTip = base.FieldTitle;
				}
				this.textBox.MaxLength = SPGlobal.iMaxLengthOfFileNameNoSuffix;
				this.textBox.Attributes["Size"] = "35";
				if (this.DisplaySize > 0)
				{
					this.textBox.Attributes["Size"] = Convert.ToString(this.DisplaySize, CultureInfo.InvariantCulture);
				}
				if (!base.ItemContext.FormContext.IsFolder)
				{
					string text3 = (string)this.ItemFieldValue;
					if (!string.IsNullOrEmpty(text3))
					{
						int num = text3.LastIndexOf('.');
						if (num > 0)
						{
							string text4 = text3.Substring(num);
							Literal literal4 = (Literal)this.TemplateContainer.FindControl("FileExtension");
							if (literal4 != null)
							{
								literal4.Text = SPHttpUtility.HtmlEncode(text4);
							}
						}
					}
				}
			}
			if (this.Field.Required && (base.ControlMode == SPControlMode.Edit || base.ItemContext.FormContext.IsFolder))
			{
				RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
				requiredFieldValidator.ControlToValidate = this.textBox.ID;
				requiredFieldValidator.Display = ValidatorDisplay.Dynamic;
				requiredFieldValidator.ForeColor = Color.Empty;
				requiredFieldValidator.CssClass = "ms-formvalidation";
				string @string = SPResource.GetString("MissingRequiredField", new object[0]);
				requiredFieldValidator.ErrorMessage = "<span role=\"alert\" >" + SPHttpUtility.HtmlEncode(@string) + "</span><br/>";
				requiredFieldValidator.SetFocusOnError = true;
				requiredFieldValidator.EnableClientScript = false;
				this.TemplateContainer.Controls.Add(requiredFieldValidator);
			}
		}

		// Token: 0x0400E05E RID: 57438
		private HtmlInputFile fileControl;

		// Token: 0x0400E05F RID: 57439
		private TextBox textBox;

		// Token: 0x0400E060 RID: 57440
		private string m_cssClass;
	}
}
