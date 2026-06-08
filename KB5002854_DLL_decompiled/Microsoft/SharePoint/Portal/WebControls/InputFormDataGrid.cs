using System;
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
public class InputFormDataGrid : DataGrid
{
	public bool IsRequired;

	public bool SpacerRowEnabled = true;

	public bool IndentedControl = true;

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

	public string DeleteText
	{
		get
		{
			object obj = ViewState["DeleteText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["DeleteText"] = value;
		}
	}

	public LocStringId DeleteTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["DeleteTextLocId"];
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
			ViewState["DeleteTextLocId"] = value;
			DeleteText = StringResourceManager.GetString(value);
		}
	}

	public int DeleteTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)DeleteTextLocId;
		}
		set
		{
			DeleteTextLocId = (LocStringId)value;
		}
	}

	public string EditText
	{
		get
		{
			object obj = ViewState["EditText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["EditText"] = value;
		}
	}

	public LocStringId EditTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["EditTextLocId"];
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
			ViewState["EditTextLocId"] = value;
			EditText = StringResourceManager.GetString(value);
		}
	}

	public int EditTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)EditTextLocId;
		}
		set
		{
			EditTextLocId = (LocStringId)value;
		}
	}

	public string CancelText
	{
		get
		{
			object obj = ViewState["CancelText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["CancelText"] = value;
		}
	}

	public LocStringId CancelTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["CancelTextLocId"];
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
			ViewState["CancelTextLocId"] = value;
			CancelText = StringResourceManager.GetString(value);
		}
	}

	public int CancelTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)CancelTextLocId;
		}
		set
		{
			CancelTextLocId = (LocStringId)value;
		}
	}

	public string SaveText
	{
		get
		{
			object obj = ViewState["SaveText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["SaveText"] = value;
		}
	}

	public LocStringId SaveTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["SaveTextLocId"];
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
			ViewState["SaveTextLocId"] = value;
			SaveText = StringResourceManager.GetString(value);
		}
	}

	public int SaveTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)SaveTextLocId;
		}
		set
		{
			SaveTextLocId = (LocStringId)value;
		}
	}

	protected override void OnPreRender(EventArgs ea)
	{
		base.OnPreRender(ea);
		string text = SPRequestParameterUtility.GetValue<string>(Page.Request, ClientID + "_saveScrollPos", (SPRequestParameterSource)1);
		if (text == null || text.Length == 0)
		{
			text = "0";
		}
		SPPageContentManager.RegisterHiddenField(Page, ClientID + "_saveScrollPos", text);
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "__GRID_LOAD_SCROLL__" + ClientID, "loadScroll('" + ClientID + "');");
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__GRID_SCROLL_FUNCTIONS__", "\r\n\t\t\t\tfunction loadScroll(id)\r\n\t\t\t\t{\r\n\t\t\t\t\tdocument.all.item(id + '_grid').scrollTop=document.all.item(id + '_saveScrollPos').value;\r\n\t\t\t\t}\r\n\t\t\t\tfunction saveScroll(id)\r\n\t\t\t\t{\r\n\t\t\t\t\tdocument.all.item(id + '_saveScrollPos').value=document.all.item(id + '_grid').scrollTop;\r\n\t\t\t\t}\r\n\t\t\t\t");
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
		output.Write("<div id='");
		output.Write(ClientID);
		output.Write("_grid' class='ms-dgbottom' style='position:relative;top:-1px;OVERFLOW:auto; WIDTH:400px; HEIGHT:150px' onScroll=\"saveScroll('");
		output.Write(ClientID);
		output.Write("');\">");
		base.Render(output);
		output.Write("</div>");
		output.Write("</td></tr>");
		LocControlsHelper.RenderInputFormLabel(output, this, fIsRequired: false, fIsIndented: true, ExampleText, fLabelForControl: true, ContentDirection.NotSet);
	}
}
