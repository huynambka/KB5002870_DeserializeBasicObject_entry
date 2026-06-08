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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FileField : BaseFieldControl
{
	private HtmlInputFile fileControl;

	private TextBox textBox;

	private string m_cssClass;

	public virtual string Text
	{
		get
		{
			if (base.ControlMode == SPControlMode.Display)
			{
				return (string)ItemFieldValue;
			}
			EnsureChildControls();
			if (base.ControlMode == SPControlMode.New && !base.ItemContext.FormContext.IsFolder)
			{
				return fileControl.Value;
			}
			if (textBox == null)
			{
				return string.Empty;
			}
			return textBox.Text.Trim();
		}
		set
		{
			EnsureChildControls();
			if ((base.ControlMode != SPControlMode.New || base.ItemContext.FormContext.IsFolder) && !string.IsNullOrEmpty(value))
			{
				textBox.Text = value.Trim();
			}
		}
	}

	public override object Value
	{
		get
		{
			string text = null;
			string text2 = (string)ItemFieldValue;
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
				return Text;
			}
			return Text + text;
		}
		set
		{
			string text = (string)value;
			if (!base.ItemContext.FormContext.IsFolder && !string.IsNullOrEmpty(text))
			{
				int num = text.LastIndexOf('.');
				if (num > 0)
				{
					Text = text.Substring(0, num);
				}
				else
				{
					Text = text;
				}
			}
			else
			{
				Text = text;
			}
		}
	}

	public override string CssClass
	{
		get
		{
			if (m_cssClass == null)
			{
				if (base.ItemContext.FormContext.IsFolder && !base.IsInInlineEditMode)
				{
					m_cssClass = "ms-long";
				}
				else
				{
					m_cssClass = "ms-input";
				}
			}
			return m_cssClass;
		}
		set
		{
			m_cssClass = value;
		}
	}

	protected override string DefaultTemplateName => "FileFieldNew";

	protected override string DefaultAlternateTemplateName => "FileFieldEdit";

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!base.ItemContext.FormContext.IsFolder && base.List != null && base.List.BaseType != SPBaseType.DocumentLibrary)
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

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

	public override void UpdateFieldValueInItem()
	{
		if (base.ControlMode == SPControlMode.Edit)
		{
			Validate();
			if (base.IsValid)
			{
				base.UpdateFieldValueInItem();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode == SPControlMode.Display || !base.IsValid || !Visible)
		{
			return;
		}
		base.Validate();
		if ((base.ControlMode != SPControlMode.New || base.ItemContext.FormContext.IsFolder) && !string.IsNullOrEmpty(Text))
		{
			if (!SPUrlUtility.IsLegalFileNameForContextWeb(Text))
			{
				base.ErrorMessage = SPResource.GetString("InvalidFileOrFolderName", Text);
				base.IsValid = false;
			}
			else if (SPUtility.EndsWithAspNetSuffix(Text))
			{
				base.ErrorMessage = SPResource.GetString("NoAspNetSuffix", Text);
				base.IsValid = false;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (base.InDesign)
		{
			return;
		}
		EnsureChildControls();
		if (base.ControlMode == SPControlMode.New && !base.ItemContext.FormContext.IsFolder)
		{
			if (fileControl != null)
			{
				fileControl.Focus();
			}
		}
		else if (textBox != null)
		{
			textBox.Focus();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
		}
		else
		{
			if (!base.ItemContext.FormContext.IsFolder && base.List != null && base.List.BaseType != SPBaseType.DocumentLibrary)
			{
				return;
			}
			SPFieldFile sPFieldFile = (SPFieldFile)Field;
			if (sPFieldFile == null)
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
				fileControl = (HtmlInputFile)TemplateContainer.FindControl("onetidIOFile");
				if (fileControl == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "FileFieldNew"));
				}
				fileControl.Attributes["Title"] = SPHttpUtility.HtmlEncode(sPFieldFile.Title);
				string urlToEncode = Web.Url + "/_vti_bin/shtml.dll/" + base.List.Forms[PAGETYPE.PAGE_NEWFORM].Url;
				Literal literal = (Literal)TemplateContainer.FindControl("PostURL");
				if (literal == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "FileFieldNew"));
				}
				literal.Text = SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true)));
				Literal literal2 = (Literal)TemplateContainer.FindControl("ConfirmationURL");
				if (literal2 == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "FileFieldNew"));
				}
				literal2.Text = SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncodeEx(base.RedirectUrl, allowHashParameter: true));
				Literal literal3 = (Literal)TemplateContainer.FindControl("destination");
				if (literal2 == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "FileFieldNew"));
				}
				string text = SPRequestParameterUtility.GetValue<string>(Context.Request, "RootFolder");
				if (string.IsNullOrEmpty(text))
				{
					text = SPResourcePath.GetDecodedUrlOrDefault(base.List.RootFolder.ServerRelativePath);
				}
				literal3.Text = SPHttpUtility.HtmlEncode(text);
			}
			else
			{
				textBox = (TextBox)TemplateContainer.FindControl("FileFieldEdit");
				if (textBox == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "FileFieldEdit"));
				}
				textBox.ID = "onetidIOFile";
				textBox.TabIndex = TabIndex;
				textBox.CssClass = CssClass;
				if (string.IsNullOrEmpty(textBox.ToolTip))
				{
					textBox.ToolTip = base.FieldTitle;
				}
				textBox.MaxLength = SPGlobal.iMaxLengthOfFileNameNoSuffix;
				textBox.Attributes["Size"] = "35";
				if (DisplaySize > 0)
				{
					textBox.Attributes["Size"] = Convert.ToString(DisplaySize, CultureInfo.InvariantCulture);
				}
				if (!base.ItemContext.FormContext.IsFolder)
				{
					string text2 = null;
					string text3 = (string)ItemFieldValue;
					if (!string.IsNullOrEmpty(text3))
					{
						int num = text3.LastIndexOf('.');
						if (num > 0)
						{
							text2 = text3.Substring(num);
							Literal literal4 = (Literal)TemplateContainer.FindControl("FileExtension");
							if (literal4 != null)
							{
								literal4.Text = SPHttpUtility.HtmlEncode(text2);
							}
						}
					}
				}
			}
			if (Field.Required && (base.ControlMode == SPControlMode.Edit || base.ItemContext.FormContext.IsFolder))
			{
				RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
				requiredFieldValidator.ControlToValidate = textBox.ID;
				requiredFieldValidator.Display = ValidatorDisplay.Dynamic;
				requiredFieldValidator.ForeColor = Color.Empty;
				requiredFieldValidator.CssClass = "ms-formvalidation";
				string valueToEncode = SPResource.GetString("MissingRequiredField");
				requiredFieldValidator.ErrorMessage = "<span role=\"alert\" >" + SPHttpUtility.HtmlEncode(valueToEncode) + "</span><br/>";
				requiredFieldValidator.SetFocusOnError = true;
				requiredFieldValidator.EnableClientScript = false;
				TemplateContainer.Controls.Add(requiredFieldValidator);
			}
		}
	}
}
