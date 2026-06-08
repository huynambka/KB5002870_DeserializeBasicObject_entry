using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormGridAdd : WebControl
{
	public bool IsRequired;

	public bool SpacerRowEnabled = true;

	public bool IndentedControl = true;

	public HorizontalAlign HorizontalAlign;

	public bool ReverseHorizontalAlignIfRTL = true;

	protected TextBox m_tbAddText;

	protected LinkButtonLoc addchoice;

	protected LinkButtonLoc save;

	protected LinkButtonLoc cancel;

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

	public bool EditMode
	{
		get
		{
			object obj = ViewState["GridAddEditMode"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["GridAddEditMode"] = value;
		}
	}

	public string Text
	{
		get
		{
			return m_tbAddText.Text;
		}
		set
		{
			m_tbAddText.Text = value;
		}
	}

	public event EventHandler AddClick;

	public event EventHandler SaveClick;

	public event EventHandler CancelClick;

	protected override void OnInit(EventArgs e)
	{
		addchoice = new LinkButtonLoc();
		addchoice.ID = "lbAddChoice";
		addchoice.Text = StringResourceManager.GetString((LocStringId)6493);
		addchoice.Click += AddChoice_Click;
		Controls.Add(addchoice);
		m_tbAddText = new TextBox();
		m_tbAddText.Width = Unit.Percentage(100.0);
		m_tbAddText.ID = "tbAddText";
		m_tbAddText.MaxLength = 255;
		Controls.Add(m_tbAddText);
		save = new LinkButtonLoc();
		save.ID = "lbAddSave";
		save.Text = StringResourceManager.GetString((LocStringId)6494);
		save.Click += SaveChoice_Click;
		Controls.Add(save);
		cancel = new LinkButtonLoc();
		cancel.ID = "lbAddCancel";
		cancel.Text = StringResourceManager.GetString((LocStringId)6495);
		cancel.Click += CancelChoice_Click;
		Controls.Add(cancel);
	}

	public override void Focus()
	{
		m_tbAddText.Focus();
	}

	private void AddChoice_Click(object sender, EventArgs e)
	{
		EditMode = true;
		if (this.AddClick != null)
		{
			this.AddClick(sender, e);
		}
	}

	private void SaveChoice_Click(object sender, EventArgs e)
	{
		EditMode = false;
		if (this.SaveClick != null)
		{
			this.SaveClick(sender, e);
		}
	}

	private void CancelChoice_Click(object sender, EventArgs e)
	{
		EditMode = false;
		if (this.CancelClick != null)
		{
			this.CancelClick(sender, e);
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
		addchoice.Visible = !EditMode;
		save.Visible = EditMode;
		cancel.Visible = EditMode;
		m_tbAddText.Visible = EditMode;
		output.Write("<div id='");
		output.Write(ClientID);
		output.Write("_add' style='WIDTH:100%;' class='ms-vb ms-dgadd");
		if (EditMode)
		{
			output.Write(" ms-dgselected");
		}
		output.Write("'>");
		output.Write("<table width='100%'><tr width='100%'><td width='100%' class='ms-vb' style='white-space:nowrap;'>");
		addchoice.RenderControl(output);
		m_tbAddText.RenderControl(output);
		output.Write("</td>");
		if (EditMode)
		{
			output.Write("<td class='ms-vb ms-dgselected' style='white-space:nowrap;'>");
			save.RenderControl(output);
			output.Write(" | ");
			cancel.RenderControl(output);
			output.Write("</td>");
		}
		output.Write("</tr></table>");
		output.Write("</div>");
	}
}
