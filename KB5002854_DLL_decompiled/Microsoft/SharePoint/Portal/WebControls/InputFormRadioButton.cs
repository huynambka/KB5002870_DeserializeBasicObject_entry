using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormRadioButton : RadioButton
{
	public bool IsRequired;

	public bool SpacerRowEnabled = true;

	public bool IndentedControl = true;

	public HorizontalAlign HorizontalAlign;

	public bool ReverseHorizontalAlignIfRTL = true;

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

	protected override void Render(HtmlTextWriter output)
	{
		if (SpacerRowEnabled)
		{
			output.Write("<tr><td class=\"ms-formspacer\"></td></tr>");
		}
		LocControlsHelper.RenderInputFormLabel(output, this, IsRequired, fIsIndented: false, LabelText, fLabelForControl: true, ContentDirection.NotSet);
		string inputFormLabelHorizontalAlignment = LocControlsHelper.GetInputFormLabelHorizontalAlignment(HorizontalAlign, ReverseHorizontalAlignIfRTL);
		if (IndentedControl)
		{
			output.Write("<tr><td class=\"ms-formspacer\"><img alt=\"\" src=\"{0}\" width=\"10\"/></td><td  class=\"ms-authoringcontrols\" width=\"100%\" {1}>", ResourceFilePath.GetGlobalOrOtherUrl("trans.gif", ResourceFileContext.GlobalAdminImage, ResourceFileContext.SharedImage), inputFormLabelHorizontalAlignment);
		}
		else
		{
			output.Write("<tr><td class=\"ms-authoringcontrols\" colspan=\"2\" {0}>", inputFormLabelHorizontalAlignment);
		}
		base.Render(output);
		output.Write("</td></tr>");
		LocControlsHelper.RenderInputFormLabel(output, this, fIsRequired: false, fIsIndented: true, ExampleText, fLabelForControl: true, ContentDirection.NotSet);
		RenderChildren(output);
	}

	protected override void RenderChildren(HtmlTextWriter output)
	{
		if (HasControls())
		{
			output.Write("<tr><td class='ms-formspacer'></td><td class='ms-authoringcontrols'><table width=\"100%\" cellspacing='0' cellpadding='0' border='0' class='ms-authoringcontrols' style=\"padding-left:30px;\">");
			ControlCollection controls = Controls;
			int count = controls.Count;
			Control control = null;
			for (int i = 0; i < count; i = checked(i + 1))
			{
				control = controls[i];
				control.RenderControl(output);
			}
			output.Write("</table></td></tr>");
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		ControlCollection controls = Controls;
		foreach (Control item in controls)
		{
			if (item is WebControl webControl)
			{
				if (Checked)
				{
					webControl.Enabled = true;
				}
				else
				{
					webControl.Enabled = false;
				}
			}
		}
	}
}
