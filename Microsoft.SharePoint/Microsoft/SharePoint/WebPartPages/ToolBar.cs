using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F63 RID: 12131
	internal class ToolBar : Control
	{
		// Token: 0x17009791 RID: 38801
		// (get) Token: 0x0601D695 RID: 120469 RVA: 0x00A1D974 File Offset: 0x00A1BB74
		public int SelectedButtonIndex
		{
			get
			{
				if (this.Buttons == null || this.Buttons.Length == 0)
				{
					return -1;
				}
				int num = this.Buttons.Length;
				for (int i = 0; i < num; i++)
				{
					if (this.Buttons[i].Selected)
					{
						return i;
					}
				}
				return -1;
			}
		}

		// Token: 0x0601D696 RID: 120470 RVA: 0x00A1D9C0 File Offset: 0x00A1BBC0
		public ToolBar(ToolBarButton[] buttons)
		{
			this.Buttons = buttons;
		}

		// Token: 0x0601D697 RID: 120471 RVA: 0x00A1D9D0 File Offset: 0x00A1BBD0
		protected override void CreateChildControls()
		{
			if (this.Buttons == null || this.Buttons.Length < 1)
			{
				return;
			}
			if (!SPWebPartManager.IsDownLevelRender(this.Context))
			{
				this._menu = new Menu();
				MenuItemCollection menuItems = this._menu.MenuItems;
				foreach (ToolBarButton toolBarButton in this.Buttons)
				{
					menuItems.Add(new MenuItem(toolBarButton.Caption, toolBarButton.OnClick, toolBarButton.Id)
					{
						Checked = toolBarButton.Selected
					});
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
				foreach (ToolBarButton toolBarButton2 in this.Buttons)
				{
					TableCell tableCell = new TableCell();
					tableCell.Text = "<span tabindex='0' onkeydown='javascript:WebPartMenuKeyboardClick(this, 13, 32, event) '><nobr>" + SPHttpUtility.HtmlEncode(toolBarButton2.Caption) + "</nobr></span>";
					tableCell.Attributes["onclick"] = toolBarButton2.OnClick;
					tableCell.ID = toolBarButton2.Id;
					tableCell.HorizontalAlign = HorizontalAlign.Center;
					if (!Utility.BrowserIsIE(this.Page.Request.Browser))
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
				this.Controls.Add(table);
			}
			base.CreateChildControls();
		}

		// Token: 0x0601D698 RID: 120472 RVA: 0x00A1DC18 File Offset: 0x00A1BE18
		protected override void Render(HtmlTextWriter output)
		{
			if (!SPWebPartManager.IsDownLevelRender(this.Context))
			{
				if (this._menu != null)
				{
					StringWriter stringWriter = new StringWriter();
					HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
					htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Span);
					this._menu.MenuID = "MSOTlPn_ToolBar";
					this._menu.RenderAsPopup(htmlTextWriter, null);
					htmlTextWriter.RenderEndTag();
					ScriptManager.RegisterStartupScript(this.Page, typeof(ToolBar), "MSOTlPn_ToolBar", stringWriter.ToString(), false);
					output.AddAttribute(HtmlTextWriterAttribute.Onclick, "OpenWebPartMenu('MSOTlPn_ToolBar', document.getElementById('MSOTlPn_ToolBarTable'));", false);
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_ToolBarLink", false);
					output.AddStyleAttribute("cursor", "hand");
					int selectedButtonIndex = this.SelectedButtonIndex;
					string text = ((selectedButtonIndex == -1) ? string.Empty : this.Buttons[selectedButtonIndex].Caption);
					output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(text), false);
					output.RenderBeginTag(HtmlTextWriterTag.A);
					output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/menudark.gif")), false);
					output.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", false);
					output.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("FindWebParts")), false);
					output.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("FindWebParts")), false);
					output.RenderBeginTag(HtmlTextWriterTag.Img);
					output.RenderEndTag();
					output.RenderEndTag();
					return;
				}
			}
			else
			{
				base.Render(output);
			}
		}

		// Token: 0x04018A48 RID: 100936
		public const string MenuLinkID = "MSOTlPn_ToolBarLink";

		// Token: 0x04018A49 RID: 100937
		public const string MenuID = "MSOTlPn_ToolBar";

		// Token: 0x04018A4A RID: 100938
		internal ToolBarButton[] Buttons;

		// Token: 0x04018A4B RID: 100939
		protected Menu _menu;
	}
}
