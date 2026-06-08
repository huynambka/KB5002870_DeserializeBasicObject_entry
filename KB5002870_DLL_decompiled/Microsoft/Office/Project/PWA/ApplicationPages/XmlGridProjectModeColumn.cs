using System;
using System.Runtime.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[Serializable]
internal class XmlGridProjectModeColumn : XmlGridCheckboxColumn
{
	protected XmlGridProjectModeColumn(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public XmlGridProjectModeColumn(string id, string title, string datasrc, bool editable, PJContext pjContext)
		: base(id, title, datasrc, editable, pjContext)
	{
	}

	protected override void CreateChildControl(TableCell boundControl, object dataValue)
	{
		base.CreateChildControl(boundControl, dataValue);
		HtmlGenericControl htmlGenericControl = null;
		if (boundControl.Controls.Count > 0)
		{
			htmlGenericControl = boundControl.Controls[boundControl.Controls.Count - 1] as HtmlGenericControl;
			if (htmlGenericControl != null)
			{
				htmlGenericControl.Style["display"] = "none";
			}
		}
		XmlGridRow xmlGridRow = (XmlGridRow)((DataGridItem)boundControl.NamingContainer).DataItem;
		if (!xmlGridRow.IsGroupHeader && dataValue is bool && htmlGenericControl != null)
		{
			HtmlTable htmlTable = new HtmlTable();
			htmlTable.Rows.Add(new HtmlTableRow());
			htmlTable.Rows[0].Cells.Add(new HtmlTableCell());
			htmlTable.Border = 0;
			SetBorderStyle(htmlTable.Rows[0]);
			SetBorderStyle(htmlTable.Rows[0].Cells[0]);
			boundControl.Controls.Add(htmlTable);
			bool flag = !(bool)dataValue;
			HtmlButton htmlButton = new HtmlButton();
			htmlButton.InnerText = (flag ? PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_DEACTIVATE") : PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_ACTIVATE"));
			htmlTable.Rows[0].Cells[0].Controls.Add(htmlButton);
			htmlButton.Attributes["onclick"] = "return ModeButtonClick(this);";
			htmlButton.Attributes["title"] = htmlGenericControl.Attributes["title"];
			htmlButton.Disabled = htmlGenericControl.Disabled;
			if (flag)
			{
				HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("span");
				htmlGenericControl2.Attributes["class"] = "ms-vb2 ms-featurestatus";
				htmlGenericControl2.Style["margin-left"] = "10px";
				htmlGenericControl2.InnerText = PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_ACTIVE_LABEL");
				htmlTable.Rows[0].Cells.Add(new HtmlTableCell());
				SetBorderStyle(htmlTable.Rows[0].Cells[1]);
				htmlTable.Rows[0].Cells[1].Controls.Add(htmlGenericControl2);
			}
		}
	}

	private static void SetBorderStyle(HtmlControl ctl)
	{
		ctl.Style["border-top"] = "0px";
		ctl.Style["border-bottom"] = "0px";
		ctl.Style["border-left"] = "0px";
		ctl.Style["border-right"] = "0px";
	}
}
