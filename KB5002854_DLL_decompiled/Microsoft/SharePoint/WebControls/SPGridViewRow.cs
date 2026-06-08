using System;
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
public sealed class SPGridViewRow : GridViewRow
{
	private string m_strHeaderText;

	private SPGridView gridView;

	public SPGridView GridView
	{
		get
		{
			return gridView;
		}
		set
		{
			gridView = value;
		}
	}

	public string HeaderText
	{
		get
		{
			return ViewState["HeaderText"] as string;
		}
		set
		{
			ViewState["HeaderText"] = value;
		}
	}

	public string HeaderImageUrl
	{
		get
		{
			return ViewState["HeaderImageUrl"] as string;
		}
		set
		{
			ViewState["HeaderImageUrl"] = value;
		}
	}

	public string HeaderImageDescription
	{
		get
		{
			return ViewState["HeaderImageDescription"] as string;
		}
		set
		{
			ViewState["HeaderImageDescription"] = value;
		}
	}

	public string HeaderDescription
	{
		get
		{
			return ViewState["HeaderDescription"] as string;
		}
		set
		{
			ViewState["HeaderDescription"] = value;
		}
	}

	public SPGridViewRow(int rowIndex, int dataItemIndex, DataControlRowType rowType, DataControlRowState rowState, SPGridView gridView, string headerText)
		: base(rowIndex, dataItemIndex, rowType, rowState)
	{
		if (!string.IsNullOrEmpty(headerText))
		{
			m_strHeaderText = headerText;
		}
		this.gridView = gridView;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!string.IsNullOrEmpty(m_strHeaderText))
		{
			HeaderText = m_strHeaderText;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs arguments)
	{
		PromoteRowAttributes(this);
	}

	private void PromoteRowAttributes(Control currentControl)
	{
		if (currentControl is SPGridViewRowAttributeValue sPGridViewRowAttributeValue && !string.IsNullOrEmpty(sPGridViewRowAttributeValue.Name))
		{
			base.Attributes.Add(sPGridViewRowAttributeValue.Name, sPGridViewRowAttributeValue.Value);
		}
		foreach (Control control in currentControl.Controls)
		{
			PromoteRowAttributes(control);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (GridView.AllowGrouping && !string.IsNullOrEmpty(HeaderText))
		{
			bool flag = false;
			if (!GridView.FirstHeaderRowHasBeenRendered)
			{
				flag = true;
				GridView.FirstHeaderRowHasBeenRendered = true;
			}
			if (flag)
			{
				output.Write("<tr><td style=\"width:20px\"></td><td style=\"width:100%\" colspan=\"99\"></td></tr>");
			}
			output.Write("<tr class=\"ms-gb\" ishdr=\"true\" isexp=\"true\"");
			output.Write(">");
			output.Write("<td colspan=\"100\" nowrap=\"nowrap\">");
			bool flag2 = false;
			if (!string.IsNullOrEmpty(GridView.GroupMenu.MenuTemplateId) || !string.IsNullOrEmpty(HeaderDescription))
			{
				output.Write("<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tr class=\"ms-gb\" ><td>");
				flag2 = true;
			}
			if (GridView.AllowGroupCollapse)
			{
				output.Write("<a href=\"javascript:\" onclick=\"ToggleSPGridViewGroup(this, ");
				output.Write(flag2 ? "true" : "false");
				output.Write(")\" title=\"");
				output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("ExpandCollapseAltText")));
				output.Write(" ");
				output.Write(SPHttpUtility.HtmlEncode(HeaderText));
				output.Write("\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/minus.gif\" border=\"0\" alt=\"");
				output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("ExpandCollapseAltText")));
				output.Write(" ");
				output.Write(SPHttpUtility.HtmlEncode(HeaderText));
				output.Write("\"/></a>&#160;");
				if (flag)
				{
					output.Write("<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/plus.gif\" border=\"0\" alt=\"\" style=\"display:none\" />");
				}
			}
			if (!string.IsNullOrEmpty(HeaderImageUrl))
			{
				output.Write("<img src=\"");
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(HeaderImageUrl));
				output.Write("\" border=\"0\" alt=\"");
				if (!string.IsNullOrEmpty(HeaderImageDescription))
				{
					output.Write(SPHttpUtility.HtmlEncode(HeaderImageDescription));
				}
				output.Write("\" />&#160;");
			}
			if (!string.IsNullOrEmpty(GridView.GroupMenu.MenuTemplateId))
			{
				output.Write("</td><td>");
				if (Cells[0].Controls[0] is Menu menu)
				{
					if (string.IsNullOrEmpty(menu.Text))
					{
						menu.Text = SPHttpUtility.NoEncode(HeaderText);
					}
					if (string.IsNullOrEmpty(menu.TextCssClass))
					{
						menu.TextCssClass = "ms-bold";
					}
					menu.Visible = true;
					menu.RenderControl(output);
					menu.Visible = false;
				}
				if (!string.IsNullOrEmpty(HeaderDescription))
				{
					output.Write("</td><td class=\"ms-descriptiontext\">");
					output.Write(SPHttpUtility.HtmlEncode(HeaderDescription));
				}
				output.Write("</td></tr></table>");
			}
			else
			{
				if (!string.IsNullOrEmpty(HeaderDescription))
				{
					output.Write("</td><td class=\"ms-bold\">");
				}
				output.Write(SPHttpUtility.HtmlEncode(HeaderText));
				if (!string.IsNullOrEmpty(HeaderDescription))
				{
					output.Write("</td><td>");
					output.Write("<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"20\" height=\"1\" alt=\"\" /></td>");
					output.Write("<td class=\"ms-descriptiontext\">");
					output.Write(SPHttpUtility.HtmlEncode(HeaderDescription));
					output.Write("</td></tr></table>");
				}
			}
			output.WriteLine("</td></tr>");
		}
		base.Render(output);
	}
}
