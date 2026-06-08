using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002ED2 RID: 11986
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class SelectInterfaceGroups : Control
	{
		// Token: 0x0601CFC9 RID: 118729 RVA: 0x009EAEA0 File Offset: 0x009E90A0
		public SelectInterfaceGroups()
		{
			base.PreRender += this.OnSelectGroupsPreRender;
		}

		// Token: 0x0601CFCA RID: 118730 RVA: 0x009EAEBC File Offset: 0x009E90BC
		private void OnSelectGroupsPreRender(object sender, EventArgs eventArgs)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, "MS_MaxedOutError", SPHttpUtility.NoEncode(WebPartPageResource.GetString("CommunicationMaxedErrorMessageInGroupDialog")));
			SPPageContentManager.RegisterHiddenField(this.Page, "MS_FinishText", SPHttpUtility.NoEncode(WebPartPageResource.GetString("ConnectionsFinish")));
			SPPageContentManager.RegisterHiddenField(this.Page, "MS_ConfigureText", SPHttpUtility.NoEncode(WebPartPageResource.GetString("ConfigureButton")));
			ScriptLink.Register(this, this.Page, "ows.js", SPUtility.ContextCompatibilityLevel < 15);
		}

		// Token: 0x0601CFCB RID: 118731 RVA: 0x009EAF40 File Offset: 0x009E9140
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.UIVersion >= 4)
			{
				CssRegistration.Register(this, "WPEditModev4.css");
			}
			else
			{
				CssRegistration.Register(this, "WPEditmode.css");
			}
			Table table = new Table();
			table.Height = Unit.Percentage(100.0);
			table.Width = Unit.Percentage(100.0);
			table.Attributes["align"] = "center";
			table.Attributes["class"] = "ms-BuilderBackground";
			table.Attributes["id"] = "MS_Table";
			table.CellPadding = 0;
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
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
			if (currentUICulture != null && Utility.IsBidiLocale((uint)currentUICulture.LCID))
			{
				tableCell2.Attributes["align"] = "left";
			}
			else
			{
				tableCell2.Attributes["align"] = "right";
			}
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
			tableCell3.Controls.Add(new LiteralControl("<table width='100%' cellspacing='0' cellpadding='0' border='0'><tr><td><nobr width='100%'><span align='center' class='ConnectionChooseActiveTab' id='MS_CHOOSEBUTTON' tabindex='0'>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ChooseConnection")) + "</span>"));
			tableCell3.Controls.Add(new LiteralControl("<span align='center' class='ConnectionChooseInactiveTab'><a id='MS_CONFIGUREBUTTON' class='ConnectionTabLink' style='display:none' tabindex='0' href='javascript:MSOConn_ConfigureHandler();' onclick='javascript:MSOConn_ConfigureHandler(); return false;'>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConfigureConnection")) + "</a></span>"));
			tableCell3.Controls.Add(new LiteralControl("</td><td width='100%'><span width='100%' class='UserConnectionTop'>&#160;</span></nobr></td></tr></table>"));
			tableRow3.Controls.Add(tableCell3);
			table.Controls.Add(tableRow3);
			TableRow tableRow4 = new TableRow();
			TableCell tableCell4 = new TableCell();
			tableCell4.Controls.Add(new LiteralControl("<label class=\"UserButton\" tabindex='-1' id='MS_TitleLabel' >" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SelectGroupTitleLabel")) + "</label>"));
			tableRow4.Controls.Add(tableCell4);
			table.Controls.Add(tableRow4);
			TableRow tableRow5 = new TableRow();
			TableCell tableCell5 = new TableCell();
			tableCell5.Attributes["align"] = "center";
			tableCell5.Attributes["height"] = "100%";
			tableCell5.Controls.Add(new LiteralControl("&#160;&#160;<label class=\"UserButton\" tabindex='-1' style='wordWrap:normal;'>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConnDropDownLabel")) + ":</label>&#160;"));
			tableRow5.Controls.Add(tableCell5);
			tableCell5.Controls.Add(new LiteralControl("<select title='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConnDropDownLabel")) + "' id='MS_DropDownList' tabindex='0' onchange='javascript:MSO_OnSelectChange();'  size='1'></select>"));
			table.Controls.Add(tableRow5);
			TableRow tableRow6 = new TableRow();
			TableCell tableCell6 = new TableCell();
			tableCell6.Controls.Add(new LiteralControl("<input align='center' id='MS_NEXTBUTTON' class=\"UserButton\"  type=\"button\" tabindex='0' value='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConfigureButton")) + "' onclick='javascript:MSOConn_ConfigureHandler();'></input>&#160;"));
			if (currentUICulture != null && Utility.IsBidiLocale((uint)currentUICulture.LCID))
			{
				tableCell6.Attributes["align"] = "left";
			}
			else
			{
				tableCell6.Attributes["align"] = "right";
			}
			tableCell6.CssClass = "UserButton";
			tableRow6.Controls.Add(tableCell6);
			table.Controls.Add(tableRow6);
			TableRow tableRow7 = new TableRow();
			TableCell tableCell7 = new TableCell();
			tableCell7.CssClass = "UserButton";
			tableCell7.Attributes["Height"] = "100%";
			tableCell7.Attributes["id"] = "MS_DesDiv";
			tableRow7.Controls.Add(tableCell7);
			table.Controls.Add(tableRow7);
			TableRow tableRow8 = new TableRow();
			TableCell tableCell8 = new TableCell();
			tableCell8.CssClass = "ms-ConnError";
			tableCell8.Attributes["id"] = "MS_ErrorDiv";
			tableRow8.Controls.Add(tableCell8);
			table.Controls.Add(tableRow8);
			TableRow tableRow9 = new TableRow();
			TableCell tableCell9 = new TableCell();
			tableCell9.Controls.Add(new LiteralControl("<div class='ms-sectionline' height='2' ><img src='images/blank.gif' alt=''></img></div>"));
			tableRow9.Controls.Add(tableCell9);
			table.Controls.Add(tableRow9);
			this.Controls.Add(table);
		}

		// Token: 0x0601CFCC RID: 118732 RVA: 0x009EB51B File Offset: 0x009E971B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			this.RenderChildren(output);
		}

		// Token: 0x040181E4 RID: 98788
		private const string _removeEventHandler = "MSOConn_RemoveHandler";

		// Token: 0x040181E5 RID: 98789
		private const string _chooseEventHandler = "MSOConn_ChooseHandler";

		// Token: 0x040181E6 RID: 98790
		private const string _configureEventHandler = "MSOConn_ConfigureHandler";

		// Token: 0x040181E7 RID: 98791
		private const string _closeEventHandler = "MSOConn_CloseHandler";

		// Token: 0x040181E8 RID: 98792
		private const string _labelId = "MS_TitleLabel";

		// Token: 0x040181E9 RID: 98793
		private const string _desId = "MS_DesDiv";

		// Token: 0x040181EA RID: 98794
		private const string _errorId = "MS_ErrorDiv";

		// Token: 0x040181EB RID: 98795
		private const string _tableId = "MS_Table";

		// Token: 0x040181EC RID: 98796
		private const string _dropDownListId = "MS_DropDownList";

		// Token: 0x040181ED RID: 98797
		private const string _maxedOutFieldName = "MS_MaxedOutError";

		// Token: 0x040181EE RID: 98798
		private const string _finishFieldName = "MS_FinishText";

		// Token: 0x040181EF RID: 98799
		private const string _configureFieldName = "MS_ConfigureText";
	}
}
