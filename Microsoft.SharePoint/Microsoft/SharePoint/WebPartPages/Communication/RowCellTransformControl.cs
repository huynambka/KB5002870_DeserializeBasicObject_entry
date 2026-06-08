using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002EB8 RID: 11960
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class RowCellTransformControl : Control
	{
		// Token: 0x0601CED1 RID: 118481 RVA: 0x009E3709 File Offset: 0x009E1909
		public RowCellTransformControl()
		{
			base.PreRender += this.RowCellTransformPreRender;
		}

		// Token: 0x0601CED2 RID: 118482 RVA: 0x009E3723 File Offset: 0x009E1923
		private void RowCellTransformPreRender(object sender, EventArgs eventArgs)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, "MS_MissingFieldError", SPHttpUtility.NoEncode(WebPartPageResource.GetString("CommunicationMissingFieldName")));
			ScriptLink.Register(this, this.Page, "ows.js", SPUtility.ContextCompatibilityLevel < 15);
		}

		// Token: 0x0601CED3 RID: 118483 RVA: 0x009E3760 File Offset: 0x009E1960
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			Table table = new Table();
			table.Attributes["class"] = "UserButton ms-BuilderBackground";
			table.Height = Unit.Percentage(100.0);
			table.Width = Unit.Percentage(100.0);
			table.Attributes["align"] = "center";
			table.Attributes["id"] = "MS_Table";
			table.CellPadding = 2;
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			tableCell.Attributes["align"] = (Utility.IsBidiWeb() ? "left" : "right");
			Table table2 = new Table();
			table2.CellPadding = 1;
			table2.CellSpacing = 0;
			table2.Width = new Unit(100.0, UnitType.Percentage);
			table2.Height = new Unit(21.0, UnitType.Pixel);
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
				"tphelp.gif'></img></a>&nbsp;"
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
			tableCell3.Controls.Add(new LiteralControl("</td><td width='100%'><span width='100%' class='UserConnectionTop'>&nbsp;</span></nobr></td></tr></table>"));
			tableRow3.Controls.Add(tableCell3);
			table.Controls.Add(tableRow3);
			TableRow tableRow4 = new TableRow();
			TableCell tableCell4 = new TableCell();
			tableCell4.Controls.Add(new LiteralControl("<label class=\"UserButton\" tabindex='-1' id='MS_TitleLabel' >" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RCXformTitleLabel")) + "</label>"));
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
			tableCell6.Controls.Add(new LiteralControl("<label class=\"UserButton\" tabindex='-1' >" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XformColumnLabel")) + "</label>&nbsp"));
			tableRow6.Controls.Add(tableCell6);
			tableCell6.Controls.Add(new LiteralControl("<select title='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XformColumnLabel")) + "' id='MS_DropDownList' tabindex='0' onchange='javascript:MSO_OnSelectChange();'  size='1'></select>"));
			table.Controls.Add(tableRow6);
			TableRow tableRow7 = new TableRow();
			TableCell tableCell7 = new TableCell();
			tableCell7.Attributes["align"] = (Utility.IsBidiWeb() ? "left" : "right");
			tableCell7.Controls.Add(new LiteralControl("<input align='center' id='MS_FINISHBUTTON' class=\"UserButton\" type=\"button\" tabindex='0' value='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConnectionsFinish")) + "' onclick='javascript:MSOConn_FinishHandler();'></input>&nbsp;"));
			tableCell7.Controls.Add(new LiteralControl("<input align='center' id='MS_CANBUTTON' type=\"button\"  class=\"UserButton\" tabindex='0' value='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Cancel")) + "' onclick='javascript:MSOConn_CancelHandler();'></input>&nbsp;"));
			tableRow7.Controls.Add(tableCell7);
			table.Controls.Add(tableRow7);
			TableRow tableRow8 = new TableRow();
			TableCell tableCell8 = new TableCell();
			tableCell8.Controls.Add(new LiteralControl("<div height='8' ><img src='" + SPUtility.ContextImagesRoot + "blank.gif' alt=''></img></div>"));
			tableRow8.Controls.Add(tableCell8);
			table.Controls.Add(tableRow8);
			this.Controls.Add(table);
		}

		// Token: 0x0601CED4 RID: 118484 RVA: 0x009E3CD4 File Offset: 0x009E1ED4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			this.RenderChildren(output);
		}

		// Token: 0x04018142 RID: 98626
		private const string _finishEventHandler = "MSOConn_FinishHandler";

		// Token: 0x04018143 RID: 98627
		private const string _cancelEventHandler = "MSOConn_CancelHandler";

		// Token: 0x04018144 RID: 98628
		private const string _removeEventHandler = "MSOConn_RemoveHandler";

		// Token: 0x04018145 RID: 98629
		private const string _chooseEventHandler = "MSOConn_ChooseHandler";

		// Token: 0x04018146 RID: 98630
		private const string _closeEventHandler = "MSOConn_CloseHandler";

		// Token: 0x04018147 RID: 98631
		private const string _labelId = "MS_TitleLabel";

		// Token: 0x04018148 RID: 98632
		private const string _desId = "MS_DesDiv";

		// Token: 0x04018149 RID: 98633
		private const string _tableId = "MS_Table";

		// Token: 0x0401814A RID: 98634
		private const string _dropDownListId = "MS_DropDownList";

		// Token: 0x0401814B RID: 98635
		private const string _errorId = "MS_ErrorDiv";

		// Token: 0x0401814C RID: 98636
		private const string _missingFieldName = "MS_MissingFieldError";
	}
}
