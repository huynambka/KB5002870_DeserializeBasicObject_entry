using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class ToolBar : Control
{
	public const string MenuLinkID = "MSOTlPn_ToolBarLink";

	public const string MenuID = "MSOTlPn_ToolBar";

	internal ToolBarButton[] Buttons;

	protected Menu _menu;

	public int SelectedButtonIndex
	{
		get
		{
			if (Buttons == null || Buttons.Length == 0)
			{
				return -1;
			}
			int num = Buttons.Length;
			for (int i = 0; i < num; i++)
			{
				if (Buttons[i].Selected)
				{
					return i;
				}
			}
			return -1;
		}
	}

	public ToolBar(ToolBarButton[] buttons)
	{
		Buttons = buttons;
	}

	protected override void CreateChildControls()
	{
		if (Buttons == null || Buttons.Length < 1)
		{
			return;
		}
		if (!SPWebPartManager.IsDownLevelRender(Context))
		{
			_menu = new Menu();
			MenuItemCollection menuItems = _menu.MenuItems;
			ToolBarButton[] buttons = Buttons;
			for (int i = 0; i < buttons.Length; i++)
			{
				ToolBarButton toolBarButton = buttons[i];
				MenuItem menuItem = new MenuItem(toolBarButton.Caption, toolBarButton.OnClick, toolBarButton.Id);
				menuItem.Checked = toolBarButton.Selected;
				menuItems.Add(menuItem);
			}
		}
		else
		{
			Table table = new Table();
			table.ID = "MSOTlPn_ToolBar";
			table.EnableViewState = false;
			table.BorderWidth = 0;
			table.CellPadding = 0;
			table.CellSpacing = 1;
			table.Width = new Unit(100.0, UnitType.Percentage);
			TableRow tableRow = new TableRow();
			ToolBarButton[] buttons2 = Buttons;
			for (int j = 0; j < buttons2.Length; j++)
			{
				ToolBarButton toolBarButton2 = buttons2[j];
				TableCell tableCell = new TableCell();
				tableCell.Text = "<span tabindex='0' onkeydown='javascript:WebPartMenuKeyboardClick(this, 13, 32, event) '><nobr>" + SPHttpUtility.HtmlEncode(toolBarButton2.Caption) + "</nobr></span>";
				tableCell.Attributes["onclick"] = toolBarButton2.OnClick;
				tableCell.ID = toolBarButton2.Id;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				if (!Utility.BrowserIsIE(Page.Request.Browser))
				{
					tableCell.Style["cursor"] = "pointer";
				}
				else
				{
					tableCell.Style["cursor"] = "hand";
				}
				tableCell.CssClass = (toolBarButton2.Selected ? "UserCellSelected" : "UserCell");
				tableCell.Attributes["onmouseout"] = "this.className='" + tableCell.CssClass + "'";
				tableCell.Attributes["onmouseover"] = "this.className='UserCellHover'";
				tableRow.Cells.Add(tableCell);
			}
			table.Rows.Add(tableRow);
			Controls.Add(table);
		}
		base.CreateChildControls();
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (!SPWebPartManager.IsDownLevelRender(Context))
		{
			if (_menu != null)
			{
				StringWriter stringWriter = new StringWriter();
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Span);
				_menu.MenuID = "MSOTlPn_ToolBar";
				_menu.RenderAsPopup(htmlTextWriter, null);
				htmlTextWriter.RenderEndTag();
				ScriptManager.RegisterStartupScript(Page, typeof(ToolBar), "MSOTlPn_ToolBar", stringWriter.ToString(), addScriptTags: false);
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, "OpenWebPartMenu('MSOTlPn_ToolBar', document.getElementById('MSOTlPn_ToolBarTable'));", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_ToolBarLink", fEncode: false);
				output.AddStyleAttribute("cursor", "hand");
				int selectedButtonIndex = SelectedButtonIndex;
				string valueToEncode = ((selectedButtonIndex == -1) ? string.Empty : Buttons[selectedButtonIndex].Caption);
				output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.A);
				output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/menudark.gif")), fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("FindWebParts")), fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("FindWebParts")), fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Img);
				output.RenderEndTag();
				output.RenderEndTag();
			}
		}
		else
		{
			base.Render(output);
		}
	}
}
