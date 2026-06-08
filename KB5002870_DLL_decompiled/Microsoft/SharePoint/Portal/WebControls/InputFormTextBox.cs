using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[ValidationProperty("Text")]
public class InputFormTextBox : InputFormTextBoxUnvalidated, IValidator
{
	protected bool m_fIsValid = true;

	private string m_strColumnSpan = string.Empty;

	public string ErrorMessage
	{
		get
		{
			object obj = ViewState["ErrorMessage"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ErrorMessage"] = value;
		}
	}

	public LocStringId ErrorMessageLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["ErrorMessageLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["ErrorMessageLocId"] = value;
			ErrorMessage = StringResourceManager.GetString(value);
		}
	}

	public int ErrorMessageLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)ErrorMessageLocId;
		}
		set
		{
			ErrorMessageLocId = (LocStringId)value;
		}
	}

	public LocStringId ToolTipLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["ToolTipLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["ToolTipLocId"] = value;
			ToolTip = StringResourceManager.GetString(value);
		}
	}

	public int ToolTipLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)ToolTipLocId;
		}
		set
		{
			ToolTipLocId = (LocStringId)value;
		}
	}

	public bool IsValid
	{
		get
		{
			if (Enabled)
			{
				return m_fIsValid;
			}
			return true;
		}
		set
		{
			m_fIsValid = value;
		}
	}

	public override string Text
	{
		set
		{
			if (MaxLength > 0 && value != null && value.Length > MaxLength)
			{
				base.Text = value.Substring(0, checked(MaxLength + 1));
			}
			else
			{
				base.Text = value;
			}
		}
	}

	public string ColumnSpan
	{
		get
		{
			return m_strColumnSpan;
		}
		set
		{
			m_strColumnSpan = value;
		}
	}

	public virtual void Validate()
	{
		m_fIsValid = true;
		if (Enabled && MaxLength > 0 && Text != null)
		{
			StringInfo stringInfo = new StringInfo(Text);
			if (stringInfo.LengthInTextElements > MaxLength)
			{
				ErrorMessage = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1748), new object[1] { MaxLength });
				m_fIsValid = false;
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		Page.Validators.Add(this);
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		string text = "\r\n                function GetEffectTiveTextLengthInControl(ThisControl, SelectedText)\r\n                {\r\n                    var EffectTiveTextLengthInControl = ThisControl.innerText.length;\r\n\r\n                    if (SelectedText != null && SelectedText.parentElement() == ThisControl)\r\n                    {\r\n                        EffectTiveTextLengthInControl -= SelectedText.text.length;\r\n                    }\r\n                    return EffectTiveTextLengthInControl;\r\n                }\r\n\r\n                function MultiLineTextBoxOnKeyPress(ThisControl, MaxLength)\r\n                {\r\n                    if (ThisControl.isMultiLine && MaxLength > 0) \r\n                    {\r\n                        var SelectedText = document.selection.createRange();\r\n                        var EffectTiveTextLengthInControl = GetEffectTiveTextLengthInControl(ThisControl, SelectedText);\r\n\r\n                        if (EffectTiveTextLengthInControl >= MaxLength)\r\n                        {\r\n                            event.returnValue = false;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                function MultiLineTextBoxOnPaste(ThisControl, MaxLength)\r\n                {\r\n                    if (ThisControl.isMultiLine && MaxLength > 0)\r\n                    {\r\n                        var SelectedText = document.selection.createRange();\r\n                        var EffectTiveTextLengthInControl = GetEffectTiveTextLengthInControl(ThisControl, SelectedText);\r\n\r\n                        var CanPasteLength = MaxLength - EffectTiveTextLengthInControl;\r\n\r\n                        if (CanPasteLength <= 0) \r\n                        {\r\n                            event.returnValue = false;\r\n                        }\r\n                        else \r\n                        {\r\n                            var TextToPaste = window.clipboardData.getData('Text');\r\n\r\n                            if (TextToPaste != null && TextToPaste.length > CanPasteLength)\r\n                            {\r\n                                TextToPaste = TextToPaste.substr(0, CanPasteLength);\r\n                                SelectedText.text = TextToPaste;\r\n                                event.returnValue = false;\r\n                            }\r\n                        }\r\n                    }\r\n                }\r\n                ";
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "MultiLineTextBoxSupportSrcipt", text);
		base.OnLoad(e);
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (TextMode == TextBoxMode.MultiLine && MaxLength > 0)
		{
			base.Attributes.Add("onkeypress", "MultiLineTextBoxOnKeyPress(this, " + MaxLength + ")");
			base.Attributes.Add("onpaste", "MultiLineTextBoxOnPaste(this, " + MaxLength + ")");
		}
		base.Render(output);
		if (!IsValid)
		{
			LocControlsHelper.RenderInputFormValidationErrorBeforeMessage(output, ColumnSpan);
			SPHttpUtility.HtmlEncode(ErrorMessage, (TextWriter)output);
			LocControlsHelper.RenderInputFormValidationErrorAfterMessage(output);
		}
	}
}
