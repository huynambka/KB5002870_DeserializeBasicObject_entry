using System;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E3F RID: 11839
	internal abstract class SearchResult : TableRow, IComparable, INamingContainer
	{
		// Token: 0x170094B5 RID: 38069
		// (get) Token: 0x0601CA47 RID: 117319 RVA: 0x009C7B52 File Offset: 0x009C5D52
		// (set) Token: 0x0601CA48 RID: 117320 RVA: 0x009C7B5A File Offset: 0x009C5D5A
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x170094B6 RID: 38070
		// (get) Token: 0x0601CA49 RID: 117321 RVA: 0x009C7B63 File Offset: 0x009C5D63
		// (set) Token: 0x0601CA4A RID: 117322 RVA: 0x009C7B6B File Offset: 0x009C5D6B
		public string InfoLink
		{
			get
			{
				return this._infoLink;
			}
			set
			{
				this._infoLink = value;
			}
		}

		// Token: 0x170094B7 RID: 38071
		// (get) Token: 0x0601CA4B RID: 117323 RVA: 0x009C7B74 File Offset: 0x009C5D74
		public SearchResultType ResultType
		{
			get
			{
				return this._resultType;
			}
		}

		// Token: 0x170094B8 RID: 38072
		// (get) Token: 0x0601CA4C RID: 117324 RVA: 0x009C7B7C File Offset: 0x009C5D7C
		// (set) Token: 0x0601CA4D RID: 117325 RVA: 0x009C7B84 File Offset: 0x009C5D84
		public int Score
		{
			get
			{
				return this._score;
			}
			set
			{
				this._score = value;
			}
		}

		// Token: 0x170094B9 RID: 38073
		// (get) Token: 0x0601CA4E RID: 117326 RVA: 0x009C7B8D File Offset: 0x009C5D8D
		// (set) Token: 0x0601CA4F RID: 117327 RVA: 0x009C7B95 File Offset: 0x009C5D95
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x170094BA RID: 38074
		// (get) Token: 0x0601CA50 RID: 117328 RVA: 0x009C7B9E File Offset: 0x009C5D9E
		// (set) Token: 0x0601CA51 RID: 117329 RVA: 0x009C7BA6 File Offset: 0x009C5DA6
		public string PreferredZoneID
		{
			get
			{
				return this._zoneID;
			}
			set
			{
				this._zoneID = value;
			}
		}

		// Token: 0x170094BB RID: 38075
		// (get) Token: 0x0601CA52 RID: 117330 RVA: 0x009C7BAF File Offset: 0x009C5DAF
		// (set) Token: 0x0601CA53 RID: 117331 RVA: 0x009C7BB7 File Offset: 0x009C5DB7
		public string PartImageLink
		{
			get
			{
				return this._partImageLink;
			}
			set
			{
				this._partImageLink = value;
			}
		}

		// Token: 0x170094BC RID: 38076
		// (get) Token: 0x0601CA54 RID: 117332 RVA: 0x009C7BC0 File Offset: 0x009C5DC0
		public bool Selected
		{
			get
			{
				return this._selectOption.Checked;
			}
		}

		// Token: 0x170094BD RID: 38077
		// (get) Token: 0x0601CA55 RID: 117333 RVA: 0x009C7BCD File Offset: 0x009C5DCD
		// (set) Token: 0x0601CA56 RID: 117334 RVA: 0x009C7BD5 File Offset: 0x009C5DD5
		public bool DisableZoneChooser
		{
			get
			{
				return this._disableZoneChooser;
			}
			set
			{
				this._disableZoneChooser = value;
			}
		}

		// Token: 0x0601CA57 RID: 117335 RVA: 0x009C7BDE File Offset: 0x009C5DDE
		public SearchResult()
		{
			base.Style["display"] = "block";
		}

		// Token: 0x0601CA58 RID: 117336 RVA: 0x009C7C0B File Offset: 0x009C5E0B
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.CssClass = "UserGenericText";
		}

		// Token: 0x0601CA59 RID: 117337 RVA: 0x009C7C20 File Offset: 0x009C5E20
		public virtual int CompareTo(object obj)
		{
			SearchResult searchResult = obj as SearchResult;
			if (searchResult == null)
			{
				throw new ArgumentException(WebPartPageResource.GetString("InvalidInstanceOfSearchResultError"), "obj");
			}
			int num = searchResult.Score - this.Score;
			if (num == 0)
			{
				num = string.Compare(this.Title, searchResult.Title, true, Thread.CurrentThread.CurrentUICulture);
			}
			return num;
		}

		// Token: 0x0601CA5A RID: 117338 RVA: 0x009C7C7B File Offset: 0x009C5E7B
		public virtual bool EulaAccepted()
		{
			return true;
		}

		// Token: 0x0601CA5B RID: 117339
		public abstract string Serialize();

		// Token: 0x0601CA5C RID: 117340 RVA: 0x009C7C80 File Offset: 0x009C5E80
		protected override void CreateChildControls()
		{
			SearchResultTable searchResultTable = this.Parent as SearchResultTable;
			if (this.Title == null || this.Title.Length == 0)
			{
				this.Title = WebPartPageResource.GetString("Untitled");
			}
			int rowIndex = ((Table)this.Parent).Rows.GetRowIndex(this);
			bool flag = SPWebPartManager.IsDownLevelRender(this.Context);
			if (flag)
			{
				TableCell tableCell = new TableCell();
				this.Cells.Add(tableCell);
				string text = string.Empty;
				if (rowIndex == 2)
				{
					text = " checked='true' ";
				}
				tableCell.Text = string.Concat(new string[]
				{
					"<input type='radio' id='MSOGallery_SelectButtons' name='MSOGallery_SelectButtons' value='",
					rowIndex.ToString(),
					"'",
					text,
					" parentrow='",
					this.ClientID,
					"'/>"
				});
			}
			else
			{
				TableCell tableCell2 = new TableCell();
				if (!searchResultTable.ParentToolPane.InCustomToolPane)
				{
					tableCell2.Attributes["onmousedown"] = "MSOGallery_OnRowMouseDown(event, this.parentNode);MSOLayout_MoveWebPartStart(event, this.parentNode,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.Title) + "',true);";
				}
				string text2 = string.Empty;
				tableCell2.Style["cursor"] = "move";
				text2 = this.Title + " - " + WebPartPageResource.GetString("DragSearchResult");
				tableCell2.Text = string.Concat(new string[]
				{
					"<img id='MSOGallery_wpimg",
					rowIndex.ToString(),
					"' width='16px' height='16px' align='absmiddle' alt='",
					WebPartPageResource.GetString("WebPartIcon"),
					"' title='",
					SPHttpUtility.HtmlEncode(text2),
					"' src='",
					SPHttpUtility.HtmlEncode(this._partImageLink),
					"'>"
				});
				this.Cells.Add(tableCell2);
			}
			TableCell tableCell3 = new TableCell();
			tableCell3.Width = Unit.Percentage(100.0);
			tableCell3.CssClass = "UserCell";
			if (!flag)
			{
				tableCell3.Style["cursor"] = "hand";
				if (!searchResultTable.ParentToolPane.InCustomToolPane)
				{
					tableCell3.Attributes["onmousedown"] = "MSOGallery_OnRowMouseDown(event, this.parentNode);MSOLayout_MoveWebPartStart(event, this.parentNode,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.Title) + "',true);";
				}
				else
				{
					tableCell3.Attributes["onmousedown"] = string.Concat(new string[]
					{
						"MSOGallery_OnRowMouseDown(event, this.parentNode);window.external.beginDrag('MSOGallery_wpimg",
						rowIndex.ToString(),
						"');document.all['MSOGallery_wpimg",
						rowIndex.ToString(),
						"'].dragDrop();"
					});
				}
			}
			Label label = new Label();
			label.Attributes["tabindex"] = "0";
			if (!flag)
			{
				label.Attributes["onkeydown"] = "MSOGallery_OnResultKeyDown(this);";
			}
			if (this.Description != null)
			{
				label.Attributes["title"] = this.Description.Trim();
			}
			string text3 = this.Title;
			if (!Utility.BrowserIsIE60OrAbove(this.Page.Request.Browser))
			{
				text3 = Utility.FakeHTMLEllipsis(this.Title, 19);
			}
			if (Utility.BrowserIsIE60OrAbove(this.Page.Request.Browser))
			{
				int num = (searchResultTable.ParentToolPane.InCustomToolPane ? 130 : 210);
				if (searchResultTable.ParentToolPane.ToolPaneMaximized)
				{
					num += Utility.ChangeInToolPaneWidthWhenMaximized;
				}
				label.Text = string.Concat(new string[]
				{
					"<span ms-TlPnWiden='true' style='height:1.2em; width:",
					num.ToString(),
					"px; text-overflow:ellipsis; overflow:hidden'><NOBR>",
					SPHttpUtility.HtmlEncode(text3),
					"</NOBR></span>"
				});
			}
			else if (SPWebPartManager.IsIE50UpRender(this.Context))
			{
				int num2 = (searchResultTable.ParentToolPane.InCustomToolPane ? 130 : 210);
				if (searchResultTable.ParentToolPane.ToolPaneMaximized)
				{
					num2 += Utility.ChangeInToolPaneWidthWhenMaximized;
				}
				label.Text = string.Concat(new string[]
				{
					"<span ms-TlPnWiden='true' style='height:1.2em; width:",
					num2.ToString(),
					"px;'><NOBR>",
					SPHttpUtility.HtmlEncode(text3),
					"</NOBR></span>"
				});
			}
			else
			{
				label.Text = SPHttpUtility.HtmlEncode(text3);
			}
			tableCell3.Controls.Add(label);
			this._titleLinePlaceHolder = new PlaceHolder();
			tableCell3.Controls.Add(this._titleLinePlaceHolder);
			if (!string.IsNullOrEmpty(this.InfoLink))
			{
				tableCell3.Controls.Add(new LiteralControl(string.Concat(new string[]
				{
					"<a href='",
					SPHttpUtility.HtmlEncode(this.InfoLink),
					"'>",
					WebPartPageResource.GetString("Discuss"),
					"</a>"
				})));
			}
			this.Cells.Add(tableCell3);
			base.CreateChildControls();
		}

		// Token: 0x04017EC1 RID: 97985
		protected string _title;

		// Token: 0x04017EC2 RID: 97986
		protected string _infoLink;

		// Token: 0x04017EC3 RID: 97987
		protected SearchResultType _resultType;

		// Token: 0x04017EC4 RID: 97988
		protected int _score;

		// Token: 0x04017EC5 RID: 97989
		protected string _description;

		// Token: 0x04017EC6 RID: 97990
		protected PlaceHolder _titleLinePlaceHolder;

		// Token: 0x04017EC7 RID: 97991
		protected string _zoneID;

		// Token: 0x04017EC8 RID: 97992
		protected string _partImageLink = Utility.MakeLayoutsRootServerRelative("images/webpart.gif");

		// Token: 0x04017EC9 RID: 97993
		protected RadioButton _selectOption;

		// Token: 0x04017ECA RID: 97994
		protected bool _disableZoneChooser;
	}
}
