using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002EBC RID: 11964
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class RowFilterTransformControl : Control
	{
		// Token: 0x0601CF06 RID: 118534 RVA: 0x009E4848 File Offset: 0x009E2A48
		public RowFilterTransformControl()
		{
			base.PreRender += this.RowFilterTransformPreRender;
		}

		// Token: 0x0601CF07 RID: 118535 RVA: 0x009E4862 File Offset: 0x009E2A62
		private void RowFilterTransformPreRender(object sender, EventArgs eventArgs)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, "MS_MissingFieldError", SPHttpUtility.NoEncode(WebPartPageResource.GetString("CommunicationMissingFieldName")));
			ScriptLink.Register(this, this.Page, "ows.js", SPUtility.ContextCompatibilityLevel < 15);
		}

		// Token: 0x0601CF08 RID: 118536 RVA: 0x009E48A0 File Offset: 0x009E2AA0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			Table table = new Table();
			table.Attributes["class"] = "ms-BuilderBackground";
			table.Height = Unit.Percentage(100.0);
			table.Width = Unit.Percentage(100.0);
			table.Attributes["align"] = "center";
			table.Attributes["id"] = "MS_Table";
			table.CellPadding = 2;
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			tableCell.Attributes["align"] = (Utility.IsBidiWeb() ? "left" : "right");
			Table table2 = new Table();
			table2.CellPadding = 0;
			table2.CellSpacing = 0;
			table2.Width = new Unit(100.0, UnitType.Percentage);
			table2.CssClass = "ms-toolbar";
			TableRow tableRow2 = new TableRow();
			TableCell tableCell2 = new TableCell();
			tableCell2.VerticalAlign = VerticalAlign.Middle;
			tableCell2.Width = new Unit(50.0, UnitType.Percentage);
			tableCell2.Controls.Add(new LiteralControl("<table><tr><td class=\"ms-toolbar ms-rtetoolbarunsel\" onmouseover=\"this.className='ms-toolbar ms-rtetoolbarhov'\" onmouseout=\"this.className='ms-toolbar ms-rtetoolbarunsel'\"><a id='MS_REMBUTTON' class='RemoveConnectionLink' style='display:none;' tabindex='0' href='javascript:MSOConn_RemoveHandler();' onclick='javascript:MSOConn_RemoveHandler(); return false;'>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RemoveConnection")) + "</a></td></tr></table>"));
			tableRow2.Controls.Add(tableCell2);
			tableCell2 = new TableCell();
			tableCell2.Width = new Unit(50.0, UnitType.Percentage);
			tableCell2.Attributes["align"] = (Utility.IsBidiWeb() ? "left" : "right");
			tableCell2.VerticalAlign = VerticalAlign.Middle;
			tableCell2.Controls.Add(new LiteralControl(string.Concat(new string[]
			{
				"<a href='javascript:HelpWindowKey(\"WSSEndUser_ConnectionDB\");' onclick='javascript:HelpWindowKey(\"WSSEndUser_ConnectionDB\"); return false;' tabindex='0'><img style='cursor:pointer;' title='",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("HelpToolTip")),
				"' alt='",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("HelpToolTip")),
				"' border=\"0\" style='display: inline' src='",
				SPUtility.ContextImagesRoot,
				"tphelp.gif'></img></a>&#160;"
			})));
			tableRow2.Controls.Add(tableCell2);
			table2.Controls.Add(tableRow2);
			tableCell.Controls.Add(table2);
			tableRow.Controls.Add(tableCell);
			table.Controls.Add(tableRow);
			TableRow tableRow3 = new TableRow();
			TableCell tableCell3 = new TableCell();
			tableCell3.ID = "MS_CONNECTIONCHOOSER";
			tableCell3.Style[HtmlTextWriterStyle.Display] = "none";
			tableCell3.Controls.Add(new LiteralControl("<table width='100%' cellspacing='0' cellpadding='0' border='0'><tr><td><nobr width='100%'><span align='center' class='ConnectionConfigureInactiveTab'><a id='MS_CHOOSEBUTTON' class='ConnectionTabLink' style='display:none' tabindex='0' href='javascript:MSOConn_ChooseHandler();' onclick='javascript:MSOConn_ChooseHandler(); return false;'>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ChooseConnection")) + "</a></span>"));
			tableCell3.Controls.Add(new LiteralControl("<span align='center' class='ConnectionConfigureActiveTab' id='MS_CONFIGUREBUTTON' tabindex='0'>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConfigureConnection")) + "</span>"));
			tableCell3.Controls.Add(new LiteralControl("</td><td width='100%'><span width='100%' class='UserConnectionTop'>&#160;</span></nobr></td></tr></table>"));
			tableRow3.Controls.Add(tableCell3);
			table.Controls.Add(tableRow3);
			TableRow tableRow4 = new TableRow();
			TableCell tableCell4 = new TableCell();
			if (SPRequestParameterUtility.QueryStringEquals(this.Page.Request, "part", "provider", StringComparison.Ordinal))
			{
				tableCell4.Controls.Add(new LiteralControl("<label class=\"UserButton\" tabindex='-1' id='MS_TitleLabel' >" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RFFirstXformTitleLabel")) + "</label>"));
			}
			else
			{
				tableCell4.Controls.Add(new LiteralControl("<label class=\"UserButton\" tabindex='-1' id='MS_TitleLabel' >" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RFSecondXformTitleLabel")) + "</label>"));
			}
			tableRow4.Controls.Add(tableCell4);
			table.Controls.Add(tableRow4);
			TableRow tableRow5 = new TableRow();
			TableCell tableCell5 = new TableCell();
			tableCell5.CssClass = "ms-ConnError";
			tableCell5.Controls.Add(new LiteralControl("<div id='MS_ErrorDiv'></div>"));
			tableRow5.Controls.Add(tableCell5);
			table.Controls.Add(tableRow5);
			TableRow tableRow6 = new TableRow();
			TableCell tableCell6 = new TableCell();
			tableCell6.Attributes["align"] = "center";
			tableCell6.Height = new Unit(100.0, UnitType.Percentage);
			tableCell6.Controls.Add(new LiteralControl("<label class=\"UserButton\" tabindex='-1' >" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XformColumnLabel")) + "</label>&#160;"));
			tableCell6.Controls.Add(new LiteralControl("<select title='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XformColumnLabel")) + "' id='MS_DropDownList' tabindex='0' onchange='javascript:MSO_OnSelectChange();'  size='1'></select>"));
			tableRow6.Controls.Add(tableCell6);
			table.Controls.Add(tableRow6);
			TableRow tableRow7 = new TableRow();
			TableCell tableCell7 = new TableCell();
			tableCell7.Attributes["align"] = (Utility.IsBidiWeb() ? "left" : "right");
			tableCell7.Controls.Add(new LiteralControl("<input align='center' id='MS_PREVIOUSBUTTON' type=\"button\" class=\"UserButton\" tabindex='0' value='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Previous")) + "' onclick='javascript:MSOConn_PreviousHandler();'></input>&#160;"));
			tableCell7.Controls.Add(new LiteralControl("<input align='center' id='MS_NEXTBUTTON' class=\"UserButton\" type=\"button\" tabindex='0' value='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Next")) + "' onclick='javascript:MSOConn_NextHandler();'></input>&#160;"));
			tableCell7.Controls.Add(new LiteralControl("<input align='center' id='MS_FINISHBUTTON' class=\"UserButton\" type=\"button\" tabindex='0' value='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConnectionsFinish")) + "' onclick='javascript:MSOConn_FinishHandler();'></input>&#160;"));
			tableCell7.Controls.Add(new LiteralControl("<input align='center' id='MS_CANBUTTON' type=\"button\"  class=\"UserButton\" tabindex='0' value='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Cancel")) + "' onclick='javascript:MSOConn_CancelHandler();'></input>&#160;"));
			tableRow7.Controls.Add(tableCell7);
			table.Controls.Add(tableRow7);
			TableRow tableRow8 = new TableRow();
			TableCell tableCell8 = new TableCell();
			tableCell8.Controls.Add(new LiteralControl("<div height='8' ><img src='" + SPUtility.ContextImagesRoot + "blank.gif' alt=''></img></div>"));
			tableRow8.Controls.Add(tableCell8);
			table.Controls.Add(tableRow8);
			this.Controls.Add(table);
		}

		// Token: 0x0601CF09 RID: 118537 RVA: 0x009E4EAB File Offset: 0x009E30AB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			this.RenderChildren(output);
		}

		// Token: 0x04018170 RID: 98672
		private const string _previousEventHandler = "MSOConn_PreviousHandler";

		// Token: 0x04018171 RID: 98673
		private const string _nextEventHandler = "MSOConn_NextHandler";

		// Token: 0x04018172 RID: 98674
		private const string _finishEventHandler = "MSOConn_FinishHandler";

		// Token: 0x04018173 RID: 98675
		private const string _cancelEventHandler = "MSOConn_CancelHandler";

		// Token: 0x04018174 RID: 98676
		private const string _removeEventHandler = "MSOConn_RemoveHandler";

		// Token: 0x04018175 RID: 98677
		private const string _chooseEventHandler = "MSOConn_ChooseHandler";

		// Token: 0x04018176 RID: 98678
		private const string _closeEventHandler = "MSOConn_CloseHandler";

		// Token: 0x04018177 RID: 98679
		private const string _labelId = "MS_TitleLabel";

		// Token: 0x04018178 RID: 98680
		private const string _tableId = "MS_Table";

		// Token: 0x04018179 RID: 98681
		private const string _desId = "MS_DesDiv";

		// Token: 0x0401817A RID: 98682
		private const string _dropDownListId = "MS_DropDownList";

		// Token: 0x0401817B RID: 98683
		private const string _errorId = "MS_ErrorDiv";

		// Token: 0x0401817C RID: 98684
		private const string _missingFieldName = "MS_MissingFieldError";
	}
}
