using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ValidationProperty("Text")]
public class InputFormTextBox : TextBox, IValidator
{
	private bool m_fIsValid = true;

	private ContentDirection m_direction;

	private bool m_bSetFocus;

	public string ErrorMessage
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!(ViewState["ErrorMessage"] is string result))
			{
				return string.Empty;
			}
			return result;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			ViewState["ErrorMessage"] = value;
		}
	}

	public string ErrorMessageLabelControl
	{
		get
		{
			if (!(ViewState["ErrorMessageLabelControl"] is string result))
			{
				return string.Empty;
			}
			return result;
		}
		set
		{
			ViewState["ErrorMessageLabelControl"] = value;
		}
	}

	public bool IsValid
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Enabled)
			{
				return m_fIsValid;
			}
			return true;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_fIsValid = value;
		}
	}

	public override string Text
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return base.Text;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			if (MaxLength > 0 && value != null && value.Length > MaxLength)
			{
				base.Text = SPHttpUtility.NoEncode(value.Substring(0, MaxLength + 1));
			}
			else
			{
				base.Text = SPHttpUtility.NoEncode(value);
			}
		}
	}

	public bool RichText
	{
		get
		{
			object obj = ViewState["RichText"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["RichText"] = value;
		}
	}

	public bool AllowHyperlink
	{
		get
		{
			object obj = ViewState["AllowHyperlink"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AllowHyperlink"] = value;
		}
	}

	public SPRichTextMode RichTextMode
	{
		get
		{
			object obj = ViewState["RichTextMode"];
			if (obj == null)
			{
				return SPRichTextMode.Compatible;
			}
			return (SPRichTextMode)obj;
		}
		set
		{
			ViewState["RichTextMode"] = value;
		}
	}

	public ContentDirection Direction
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_direction;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_direction = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (TextMode == TextBoxMode.MultiLine && RichText)
		{
			m_bSetFocus = true;
		}
		else
		{
			base.Focus();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Validate()
	{
		m_fIsValid = true;
		Label label = null;
		if (ErrorMessageLabelControl.Length > 0)
		{
			label = FindControl(ErrorMessageLabelControl) as Label;
		}
		if (Enabled && MaxLength > 0 && Text != null && Text.Length > MaxLength)
		{
			ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("InputLengthGreaterThanMaxLength", MaxLength));
			m_fIsValid = false;
		}
		if (label != null)
		{
			if (m_fIsValid)
			{
				label.Text = string.Empty;
			}
			else
			{
				label.Text = SPHttpUtility.HtmlEncode(ErrorMessage);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		Page.Validators.Add(this);
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (TextMode == TextBoxMode.MultiLine && RichText)
		{
			ScriptLink.Register(this, Page, "form.js", SPUtility.ContextCompatibilityLevel < 15);
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(InputFormTextBox), "MultiLineTextBoxSupportSrcipt", SPHttpUtility.NoEncode("\r\n                function GetEffectTiveTextLengthInControl(ThisControl, SelectedText)\r\n                {\r\n                    var  EffectTiveTextLengthInControl = ThisControl.innerText.length;\r\n\r\n                    if (SelectedText != null && SelectedText.parentElement() == ThisControl)\r\n                    {\r\n                        EffectTiveTextLengthInControl -= SelectedText.text.length;\r\n                    }\r\n                    return EffectTiveTextLengthInControl;\r\n                }\r\n\r\n                function MultiLineTextBoxOnKeyPress(ThisControl, MaxLength)\r\n                {\r\n                    if (ThisControl.isMultiLine && MaxLength > 0) \r\n                    {\r\n                        var  SelectedText = document.selection.createRange();\r\n                        var  EffectTiveTextLengthInControl = GetEffectTiveTextLengthInControl(ThisControl, SelectedText);\r\n\r\n                        if (EffectTiveTextLengthInControl >= MaxLength)\r\n                        {\r\n                            event.returnValue = false;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                function MultiLineTextBoxOnPaste(ThisControl, MaxLength)\r\n                {\r\n                    if (ThisControl.isMultiLine && MaxLength > 0)\r\n                    {\r\n                        var  SelectedText = document.selection.createRange();\r\n                        var  EffectTiveTextLengthInControl = GetEffectTiveTextLengthInControl(ThisControl, SelectedText);\r\n\r\n                        var  CanPasteLength = MaxLength - EffectTiveTextLengthInControl;\r\n\r\n                        if (CanPasteLength <= 0) \r\n                        {\r\n                            event.returnValue = false;\r\n                        }\r\n                        else \r\n                        {\r\n                            var TextToPaste = window.clipboardData.getData('Text');\r\n\r\n                            if (TextToPaste != null && TextToPaste.length > CanPasteLength)\r\n                            {\r\n                                TextToPaste = TextToPaste.substr(0, CanPasteLength);\r\n                                SelectedText.text = TextToPaste;\r\n                                event.returnValue = false;\r\n                            }\r\n                        }\r\n                    }\r\n                }\r\n"));
		if (RichText)
		{
			CssRegistration.Register(this, "forms.css");
		}
		if (Visible && TextMode == TextBoxMode.MultiLine && RichText)
		{
			SPUtility.RegisterRichTextOnSubmitClientScript(Page, ClientID);
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		base.Attributes.Add("alwaysenablesilent", "true");
		if (TextMode == TextBoxMode.MultiLine && MaxLength > 0)
		{
			base.Attributes.Add("onkeypress", "MultiLineTextBoxOnKeyPress(this, " + SPHttpUtility.NoEncode(MaxLength) + ")");
			base.Attributes.Add("onpaste", "MultiLineTextBoxOnPaste(this, " + SPHttpUtility.NoEncode(MaxLength) + ")");
		}
		if (Direction == ContentDirection.NotSet)
		{
			base.Render(output);
		}
		else
		{
			output.Write("<span dir=\"");
			output.Write((Direction == ContentDirection.LeftToRight) ? "ltr" : "rtl");
			output.Write("\">");
			base.Render(output);
			output.Write("</span>");
		}
		if (!IsValid)
		{
			Label label = null;
			if (ErrorMessageLabelControl.Length > 0)
			{
				label = FindControl(ErrorMessageLabelControl) as Label;
			}
			if (label == null)
			{
				output.Write("<br/>");
				output.Write("<span class='ms-error'>");
				SPHttpUtility.HtmlEncode(ErrorMessage, output);
				output.Write("</span>");
			}
		}
		if (TextMode == TextBoxMode.MultiLine && RichText)
		{
			string script = SPUtility.TextAreaToRichTextClientScript(output, ClientID, restrictedMode: true, AllowHyperlink, null, (uint)CultureInfo.CurrentUICulture.LCID, RichTextMode, m_bSetFocus, SPContext.Current.Web.ServerRelativeUrl, Enabled && !ReadOnly);
			SPPageContentManager.RegisterStartupScript((Control)Page, typeof(InputFormTextBox), "inputFormScript" + Guid.NewGuid(), script);
			output.Write("<input type='hidden' id='{0}' name='{1}'/>", SPHttpUtility.NoEncode(ClientID + "_spSave"), SPHttpUtility.NoEncode(UniqueID + "_spSave"));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		bool result = base.LoadPostData(postDataKey, postCollection);
		if (TextMode == TextBoxMode.MultiLine && RichText)
		{
			string text = postCollection[UniqueID + "_spSave"];
			if (!string.IsNullOrEmpty(text))
			{
				Text = text;
			}
		}
		return result;
	}
}
