using System;
using System.Collections.Generic;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class CustomPropertyEditorControlBase : WebControl, INamingContainer
{
	internal class CustomValidator : System.Web.UI.WebControls.CustomValidator
	{
		protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;
	}

	internal class RequiredFieldValidator : System.Web.UI.WebControls.RequiredFieldValidator
	{
		protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;
	}

	public const string ValidationGroupName = "ToolPaneValidators";

	private string title;

	private string description;

	private CustomEditorPart editorPart;

	private List<string> infoMessages = new List<string>();

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	protected CustomEditorPart EditorPart
	{
		get
		{
			if (editorPart == null)
			{
				Control control = this;
				do
				{
					control = control.Parent;
					editorPart = control as CustomEditorPart;
				}
				while (editorPart == null && control != null);
			}
			return editorPart;
		}
	}

	protected WebPartManager WebPartManager => WebPartManager.GetCurrentWebPartManager(Page);

	public abstract void ApplyChanges();

	public abstract void SyncChanges();

	public sealed override void RenderControl(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentException("writer");
		}
		if (string.IsNullOrEmpty(title))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			RenderContents(writer);
			writer.RenderEndTag();
		}
		else
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(title));
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			RenderContents(writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
		if (infoMessages.Count <= 0)
		{
			return;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-infobar");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		foreach (string infoMessage in infoMessages)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(infoMessage);
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
	}

	protected void AddInfoMessage(LocStringId messageId)
	{
		AddInfoMessage(messageId, htmlEncode: true);
	}

	protected void AddInfoMessage(LocStringId messageId, bool htmlEncode)
	{
		AddInfoMessage(WCUtil.Text(htmlEncode: false, messageId), htmlEncode);
	}

	protected void AddInfoMessage(string message)
	{
		AddInfoMessage(message, encode: true);
	}

	protected void AddInfoMessage(string message, bool encode)
	{
		if (encode)
		{
			message = SPHttpUtility.HtmlEncode(message);
		}
		infoMessages.Add(message);
	}

	protected void ClearInfoMessages()
	{
		infoMessages.Clear();
	}

	protected static void ConfigureValidator(BaseValidator validator)
	{
		ConfigureValidator(validator, null);
	}

	protected static void ConfigureRequiredFieldValidator(BaseValidator validator)
	{
		ConfigureRequiredFieldValidator(validator, null);
	}

	protected static void ConfigureRequiredFieldValidator(BaseValidator validator, Control controlToValidate)
	{
		ConfigureValidator(validator, controlToValidate);
		validator.ErrorMessage = WCUtil.Text(LocStringId.SlicerBaseToolpart_ValueRequired_Text);
	}

	protected static Label CreateRequiredValueMarkerLabel()
	{
		Label label = new Label();
		label.Text = SPHttpUtility.NoEncode(WCUtil.Text(LocStringId.RequiredValueMarker));
		label.CssClass = "ms-ToolPaneError";
		return label;
	}

	protected static CustomValidator CreateCustomValidator()
	{
		CustomValidator customValidator = new CustomValidator();
		ConfigureValidator(customValidator);
		return customValidator;
	}

	protected static RequiredFieldValidator CreateRequiredFieldValidator(Control controlToValidate)
	{
		RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
		ConfigureRequiredFieldValidator(requiredFieldValidator, controlToValidate);
		return requiredFieldValidator;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EditorPart.AddValidationGroup("ToolPaneValidators");
	}

	private static void ConfigureValidator(BaseValidator validator, Control controlToValidate)
	{
		validator.Display = ValidatorDisplay.Dynamic;
		validator.ForeColor = Color.Empty;
		validator.CssClass = "ms-ToolPaneError";
		validator.EnableClientScript = false;
		validator.ValidationGroup = "ToolPaneValidators";
		if (controlToValidate != null)
		{
			validator.ID = controlToValidate.ID + "_vc";
			validator.ControlToValidate = controlToValidate.ID;
		}
	}
}
