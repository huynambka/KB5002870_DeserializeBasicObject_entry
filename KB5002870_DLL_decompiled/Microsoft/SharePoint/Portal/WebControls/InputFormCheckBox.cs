using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormCheckBox : CheckBox
{
	public bool IsRequired;

	public bool SpacerRowEnabled = true;

	public bool IndentedControl = true;

	public HorizontalAlign HorizontalAlign;

	public bool ReverseHorizontalAlignIfRTL = true;

	private Control m_sameRowControls;

	private Control m_subFieldArea;

	public LocStringId AccessKeyLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["AccessKeyLocId"];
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
			ViewState["AccessKeyLocId"] = value;
			AccessKey = StringResourceManager.GetString(value);
		}
	}

	public int AccessKeyLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)AccessKeyLocId;
		}
		set
		{
			AccessKeyLocId = (LocStringId)value;
		}
	}

	public string LabelText
	{
		get
		{
			object obj = ViewState["LabelText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["LabelText"] = value;
		}
	}

	public LocStringId LabelTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["LabelTextLocId"];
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
			ViewState["LabelTextLocId"] = value;
			LabelText = StringResourceManager.GetString(value);
		}
	}

	public int LabelTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)LabelTextLocId;
		}
		set
		{
			LabelTextLocId = (LocStringId)value;
		}
	}

	public string ExampleText
	{
		get
		{
			object obj = ViewState["ExampleText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ExampleText"] = value;
		}
	}

	public LocStringId ExampleTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["ExampleTextLocId"];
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
			ViewState["ExampleTextLocId"] = value;
			ExampleText = StringResourceManager.GetString(value);
		}
	}

	public int ExampleTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)ExampleTextLocId;
		}
		set
		{
			ExampleTextLocId = (LocStringId)value;
		}
	}

	public override string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
			base.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(value);
		}
	}

	public string TextUnencoded => SPHttpUtility.HtmlEncode(Text);

	public LocStringId TextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TextLocId"];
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
			ViewState["TextLocId"] = value;
			Text = StringResourceManager.GetString(value);
		}
	}

	public int TextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TextLocId;
		}
		set
		{
			TextLocId = (LocStringId)value;
		}
	}

	public ControlCollection SameRowControls
	{
		get
		{
			if (m_sameRowControls == null)
			{
				m_sameRowControls = new Control();
				Controls.Add(m_sameRowControls);
			}
			return m_sameRowControls.Controls;
		}
	}

	public ControlCollection FollowingControls
	{
		get
		{
			if (m_subFieldArea == null)
			{
				m_subFieldArea = new Control();
				Controls.Add(m_subFieldArea);
			}
			return m_subFieldArea.Controls;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, "__INPUT_FORM_CHECK_BOX__"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__INPUT_FORM_CHECK_BOX__", "\r\nfunction Toggle(obj, disabledStatus)\r\n{\r\n    try\r\n    {\r\n        if (obj.setAttribute)\r\n            obj.setAttribute('disabled', disabledStatus);\r\n        if (!disabledStatus && obj.removeAttribute)\r\n            obj.removeAttribute('disabled');\r\n    } catch(e) { }\r\n    var objChildren = obj.childNodes;\r\n    for(var i=0; objChildren.length > i; i++)\r\n    {\r\n        Toggle(objChildren.item(i), disabledStatus);\r\n    }\r\n}\r\n");
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (SpacerRowEnabled)
		{
			output.Write("<tr><td class=\"ms-formspacer\"></td></tr>");
		}
		string empty = string.Empty;
		if (IndentedControl)
		{
			output.Write("<tr><td class=\"ms-formspacer\"><img alt=\"\" src=\"{0}\" width=\"10\"/></td><td  class=\"ms-authoringcontrols\" width=\"100%\" {1}>", ResourceFilePath.GetGlobalOrOtherUrl("trans.gif", ResourceFileContext.GlobalAdminImage, ResourceFileContext.SharedImage), empty);
		}
		else
		{
			output.Write("<tr><td class=\"ms-authoringcontrols\" colspan=\"2\" {0}>", empty);
		}
		string text = null;
		bool flag = false;
		if (!AutoPostBack)
		{
			text = "fCheckBoxClick" + ClientID;
			flag = m_sameRowControls != null || m_subFieldArea != null;
			if (flag)
			{
				base.Attributes.Add("OnClick", text + "('" + ClientID + "')");
			}
		}
		output.Write("<table class=\"ms-authoringcontrols\" cellspacing=\"0\" cellpadding=\"0\"><tr><td NOWRAP valign=\"top\">");
		string text2 = Text;
		Text = string.Empty;
		base.Render(output);
		output.Write("</td><td><label");
		if (!Enabled)
		{
			output.Write(" DISABLED");
		}
		HttpEncodingUtility.HtmlAttributeEncode("for", ClientID, output);
		output.Write(">");
		output.Write(text2);
		output.Write("</label></td>");
		if (m_sameRowControls != null)
		{
			output.Write("<td><table style=\"DISPLAY:inline\" cellspacing=\"0\" cellpadding=\"0\">");
			RenderControl(output, m_sameRowControls);
			output.Write("</table></td>");
		}
		output.Write("</tr></table>");
		output.Write("</td></tr>");
		LocControlsHelper.RenderInputFormLabel(output, this, fIsRequired: false, fIsIndented: true, ExampleText, fLabelForControl: true, ContentDirection.NotSet);
		if (m_subFieldArea != null)
		{
			RenderControl(output, m_subFieldArea);
		}
		if (flag && !AutoPostBack)
		{
			output.Write("\r\n<script language=\"JavaScript\">\r\nfunction ");
			output.Write(text);
			output.Write("(id)\r\n{\r\n    var isChecked = true;\r\n    if (document.getElementById(id).checked == true) {\r\n        isChecked = false;\r\n    }\r\n");
			RenderDisablingScript(output, m_sameRowControls);
			RenderDisablingScript(output, m_subFieldArea);
			output.WriteLine("window.event.returnValue = true;}</script>");
		}
	}

	private void RenderControl(HtmlTextWriter output, Control ctrl)
	{
		bool flag = false;
		if (HttpContext.Current != null)
		{
			HttpRequest request = HttpContext.Current.Request;
			if (SearchCommon.IsIE5Plus(request.Browser) && request.Browser.MajorVersion == 5 && request.Browser.MinorVersion <= 1.0)
			{
				flag = true;
			}
		}
		for (int i = 0; i < ctrl.Controls.Count; i = checked(i + 1))
		{
			bool flag2 = false;
			if (ctrl.Controls[i] is WebControl webControl)
			{
				flag2 = flag && webControl is InputFormRadioButtonList && !Checked;
				if (!flag2 || !Enabled)
				{
					webControl.Enabled = Checked && Enabled;
				}
			}
			ctrl.Controls[i].RenderControl(output);
			if (flag2)
			{
				output.Write("<script language=\"javascript\">");
				output.Write("Toggle(document.getElementById('");
				SPHttpUtility.EcmaScriptStringLiteralEncode(ctrl.Controls[i].ClientID, (TextWriter)output);
				output.WriteLine("'), true);</script>");
			}
		}
	}

	private void RenderDisablingScript(HtmlTextWriter output, Control ctrl)
	{
		if (ctrl == null)
		{
			return;
		}
		for (int i = 0; i < ctrl.Controls.Count; i = checked(i + 1))
		{
			BaseValidator baseValidator = ctrl.Controls[i] as BaseValidator;
			if ((baseValidator == null || !baseValidator.IsValid) && (baseValidator != null || (!(ctrl.Controls[i] is LiteralControl) && !(ctrl.Controls[i] is InputFormLabel))))
			{
				output.Write("Toggle(document.getElementById('");
				SPHttpUtility.EcmaScriptStringLiteralEncode(ctrl.Controls[i].ClientID, (TextWriter)output);
				output.WriteLine("'), isChecked);");
			}
		}
	}
}
