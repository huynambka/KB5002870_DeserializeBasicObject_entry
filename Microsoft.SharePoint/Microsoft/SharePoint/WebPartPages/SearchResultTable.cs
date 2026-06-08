using System;
using System.Collections;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E3D RID: 11837
	internal abstract class SearchResultTable : Table, INamingContainer
	{
		// Token: 0x170094A9 RID: 38057
		// (get) Token: 0x0601CA12 RID: 117266 RVA: 0x009C64FD File Offset: 0x009C46FD
		public virtual string Title
		{
			get
			{
				if (!this.Browse)
				{
					return WebPartPageResource.GetString("SearchResults");
				}
				return WebPartPageResource.GetString("WebPartList");
			}
		}

		// Token: 0x170094AA RID: 38058
		// (get) Token: 0x0601CA13 RID: 117267 RVA: 0x009C651C File Offset: 0x009C471C
		public int DisplayedResultCount
		{
			get
			{
				this.EnsureChildControls();
				if (this._searchResults != null)
				{
					return this._searchResults.Length;
				}
				return 0;
			}
		}

		// Token: 0x170094AB RID: 38059
		// (get) Token: 0x0601CA14 RID: 117268 RVA: 0x009C6536 File Offset: 0x009C4736
		// (set) Token: 0x0601CA15 RID: 117269 RVA: 0x009C653E File Offset: 0x009C473E
		protected internal int FirstResultIndex
		{
			get
			{
				return this._firstResult;
			}
			set
			{
				this._firstResult = value;
			}
		}

		// Token: 0x170094AC RID: 38060
		// (get) Token: 0x0601CA16 RID: 117270 RVA: 0x009C6547 File Offset: 0x009C4747
		// (set) Token: 0x0601CA17 RID: 117271 RVA: 0x009C654F File Offset: 0x009C474F
		protected string Keywords
		{
			get
			{
				return this._keywords;
			}
			set
			{
				this._keywords = value;
			}
		}

		// Token: 0x170094AD RID: 38061
		// (get) Token: 0x0601CA18 RID: 117272 RVA: 0x009C6558 File Offset: 0x009C4758
		// (set) Token: 0x0601CA19 RID: 117273 RVA: 0x009C6560 File Offset: 0x009C4760
		protected int SearchLCID
		{
			get
			{
				return this._lcid;
			}
			set
			{
				this._lcid = value;
			}
		}

		// Token: 0x170094AE RID: 38062
		// (get) Token: 0x0601CA1A RID: 117274 RVA: 0x009C6569 File Offset: 0x009C4769
		// (set) Token: 0x0601CA1B RID: 117275 RVA: 0x009C6571 File Offset: 0x009C4771
		protected bool Browse
		{
			get
			{
				return this._browse;
			}
			set
			{
				this._browse = value;
			}
		}

		// Token: 0x170094AF RID: 38063
		// (get) Token: 0x0601CA1C RID: 117276 RVA: 0x009C657A File Offset: 0x009C477A
		// (set) Token: 0x0601CA1D RID: 117277 RVA: 0x009C6582 File Offset: 0x009C4782
		protected internal bool MoreResults
		{
			get
			{
				return this._moreResults;
			}
			set
			{
				this._moreResults = value;
			}
		}

		// Token: 0x170094B0 RID: 38064
		// (get) Token: 0x0601CA1E RID: 117278 RVA: 0x009C658B File Offset: 0x009C478B
		// (set) Token: 0x0601CA1F RID: 117279 RVA: 0x009C65A4 File Offset: 0x009C47A4
		protected string Error
		{
			get
			{
				if (this._errorSpan != null)
				{
					return this._errorSpan.Text;
				}
				return null;
			}
			set
			{
				if (this._errorSpan == null)
				{
					this.CreateErrorSpan();
				}
				this._errorSpan.Text = value;
				this._errorSpan.Attributes["tabindex"] = "0";
				this.CreateErrorRow();
				((TableRow)this._errorSpan.Parent.Parent).Style["display"] = "";
			}
		}

		// Token: 0x170094B1 RID: 38065
		// (get) Token: 0x0601CA20 RID: 117280 RVA: 0x009C6614 File Offset: 0x009C4814
		// (set) Token: 0x0601CA21 RID: 117281 RVA: 0x009C661C File Offset: 0x009C481C
		protected bool RefreshResults
		{
			get
			{
				return this._refreshResults;
			}
			set
			{
				this._refreshResults = value;
			}
		}

		// Token: 0x170094B2 RID: 38066
		// (get) Token: 0x0601CA22 RID: 117282 RVA: 0x009C6625 File Offset: 0x009C4825
		private HttpCookie EulaCookie
		{
			get
			{
				if (this._eulaCookie == null)
				{
					this._eulaCookie = this.Page.Request.Cookies["MSStsOnlCat"];
				}
				return this._eulaCookie;
			}
		}

		// Token: 0x0601CA23 RID: 117283 RVA: 0x009C6655 File Offset: 0x009C4855
		public SearchResultTable()
		{
			base.PreRender += this.OnPreRender;
			base.Load += this.OnLoad;
		}

		// Token: 0x0601CA24 RID: 117284 RVA: 0x009C6684 File Offset: 0x009C4884
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.CellSpacing = (SPWebPartManager.IsDownLevelRender(this.Context) ? 0 : 5);
			this.CellPadding = 0;
			this.BorderWidth = 0;
			this.Width = Unit.Percentage(100.0);
		}

		// Token: 0x0601CA25 RID: 117285 RVA: 0x009C66D8 File Offset: 0x009C48D8
		protected virtual void OnPreRender(object sender, EventArgs e)
		{
			this.ViewState["start"] = this.FirstResultIndex;
			this.ViewState["kw"] = this.Keywords;
			this.ViewState["lcid"] = this.SearchLCID;
			this.ViewState["brs"] = this.Browse;
			this.ViewState["mr"] = this.MoreResults;
			this.CreateScript();
		}

		// Token: 0x0601CA26 RID: 117286 RVA: 0x009C6770 File Offset: 0x009C4970
		public int AdjustResultsIfNeeded()
		{
			int num = -1;
			if (this.RefreshResults || this is SearchPageParts)
			{
				if (this.Browse)
				{
					num = this.BrowseWebParts(10, this.FirstResultIndex);
				}
				else
				{
					num = this.FindWebParts(this.Keywords, 10, this.FirstResultIndex);
				}
				this.RefreshResults = false;
			}
			return num;
		}

		// Token: 0x0601CA27 RID: 117287 RVA: 0x009C67C5 File Offset: 0x009C49C5
		public SearchResult GetResult(int index)
		{
			return this._searchResults[index];
		}

		// Token: 0x0601CA28 RID: 117288 RVA: 0x009C67CF File Offset: 0x009C49CF
		protected override void CreateChildControls()
		{
			this.Width = Unit.Percentage(100.0);
			this.LoadResultsFromViewState();
			base.CreateChildControls();
		}

		// Token: 0x0601CA29 RID: 117289 RVA: 0x009C67F4 File Offset: 0x009C49F4
		protected void OnLoad(object s, EventArgs e)
		{
			if (this.ViewState["mr"] != null)
			{
				this.MoreResults = (bool)this.ViewState["mr"];
			}
			if (this.ViewState["start"] != null)
			{
				this.FirstResultIndex = (int)this.ViewState["start"];
			}
			if (this.ViewState["kw"] != null)
			{
				this.Keywords = (string)this.ViewState["kw"];
			}
			if (this.ViewState["lcid"] != null)
			{
				this.SearchLCID = (int)this.ViewState["lcid"];
			}
			if (this.ViewState["brs"] != null)
			{
				this.Browse = (bool)this.ViewState["brs"];
			}
		}

		// Token: 0x0601CA2A RID: 117290 RVA: 0x009C68E4 File Offset: 0x009C4AE4
		protected virtual void LoadResultsFromViewState()
		{
			if (this.ViewState["brs"] != null)
			{
				this.Browse = (bool)this.ViewState["brs"];
			}
			int num;
			if (this.ViewState["sr"] != null && (num = (int)this.ViewState["sr"]) > 0)
			{
				SearchResult[] array = new SearchResult[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = this.CreateResult((string)this.ViewState["sr" + i.ToString()]);
				}
				this.SetResults(array);
				return;
			}
			this.SetResults(null);
		}

		// Token: 0x0601CA2B RID: 117291 RVA: 0x009C6998 File Offset: 0x009C4B98
		protected void SetResults(SearchResult[] results)
		{
			int num = 0;
			this.Rows.Clear();
			this._errorSpan = null;
			this._errorRowCreated = false;
			this.CreateErrorRow();
			this.CreateHeaderRow();
			if (results != null && results.Length > 0)
			{
				foreach (SearchResult searchResult in results)
				{
					if (!SPWebPartManager.IsDownLevelRender(this.Context))
					{
						searchResult.Attributes["onmousedown"] = "MSOGallery_OnRowMouseDown(event, this);";
						if (!this.ParentToolPane.InCustomToolPane)
						{
							searchResult.Attributes["ondragend"] = "MSOGallery_OnDragEnd(this)";
						}
					}
					searchResult.Width = Unit.Percentage(100.0);
					SearchResult searchResult2 = searchResult;
					searchResult2.ID = searchResult2.ID + "row" + num.ToString();
					if (!string.IsNullOrEmpty(searchResult.PreferredZoneID))
					{
						searchResult.Attributes["zoneid"] = searchResult.PreferredZoneID;
					}
					if (searchResult.DisableZoneChooser)
					{
						searchResult.Attributes["dzc"] = "1";
					}
					this.Rows.Add(searchResult);
					if (searchResult.ResultType != SearchResultType.Import)
					{
						this.ViewState["sr" + num++.ToString()] = searchResult.Serialize();
					}
				}
			}
			else
			{
				this.CreateNoResultsRow();
			}
			this.ViewState["sr"] = num;
			this._searchResults = results;
			if (this._searchResults != null)
			{
				this.GenerateEula();
			}
		}

		// Token: 0x0601CA2C RID: 117292 RVA: 0x009C6B1C File Offset: 0x009C4D1C
		protected void GenerateEula()
		{
			foreach (SearchResult searchResult in this._searchResults)
			{
				if (searchResult.ResultType == SearchResultType.GlobalLibraryPart)
				{
					SearchAWS.AWSResult awsresult = searchResult as SearchAWS.AWSResult;
					if (awsresult != null)
					{
						if (!string.IsNullOrEmpty(awsresult.EulaUrl) && (this.EulaCookie == null || this.EulaCookie.Values[this.Page.Server.UrlEncode(awsresult.EulaUrl)] != awsresult.EulaVersion))
						{
							searchResult.Attributes["needeula"] = awsresult.EulaAssetID;
							searchResult.Attributes["eulaversion"] = awsresult.EulaVersion;
						}
						else
						{
							searchResult.Attributes["needeula"] = string.Empty;
							searchResult.Attributes["eulaversion"] = string.Empty;
						}
					}
				}
			}
		}

		// Token: 0x0601CA2D RID: 117293 RVA: 0x009C6C04 File Offset: 0x009C4E04
		protected virtual void CreateHeaderRow()
		{
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			tableCell.VerticalAlign = VerticalAlign.Bottom;
			tableCell.ColumnSpan = 2;
			tableCell.Text = "<table cellpadding='0' cellspacing='0' border='0' width='100%'><tr><td valign='bottom' width='100%'><div class='UserSectionTitle ms-bold' style='margin-bottom:3px'>" + SPHttpUtility.HtmlEncode(this.Title) + "</div></td></tr></table>";
			tableRow.Cells.Add(tableCell);
			this.Rows.Add(tableRow);
		}

		// Token: 0x0601CA2E RID: 117294 RVA: 0x009C6C68 File Offset: 0x009C4E68
		protected void CreateErrorRow()
		{
			if (!this._errorRowCreated)
			{
				TableRow tableRow = new TableRow();
				tableRow.Style["display"] = "none";
				TableCell tableCell = new TableCell();
				tableCell.CssClass = "ms-ToolPaneError";
				tableCell.ColumnSpan = 2;
				tableRow.Cells.Add(tableCell);
				if (this._errorSpan == null)
				{
					this.CreateErrorSpan();
				}
				tableCell.Controls.Add(this._errorSpan);
				this.Rows.Add(tableRow);
				this._errorRowCreated = true;
			}
		}

		// Token: 0x0601CA2F RID: 117295 RVA: 0x009C6CF0 File Offset: 0x009C4EF0
		protected void CreateNoResultsRow()
		{
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			tableCell.ColumnSpan = 2;
			if (this.Browse)
			{
				tableCell.Text = WebPartPageResource.GetString("NoPartsToBrowse");
			}
			else
			{
				tableCell.Text = WebPartPageResource.GetString("NoResultsFound");
			}
			tableRow.Cells.Add(tableCell);
			this.Rows.Add(tableRow);
		}

		// Token: 0x0601CA30 RID: 117296 RVA: 0x009C6D54 File Offset: 0x009C4F54
		protected void CreateErrorSpan()
		{
			this._errorSpan = new Label();
			this._errorSpan.EnableViewState = false;
		}

		// Token: 0x0601CA31 RID: 117297 RVA: 0x009C6D70 File Offset: 0x009C4F70
		public void AddSelectedParts(WebPartZone zone, SPWebPartManager manager)
		{
			this.EnsureChildControls();
			TableRow tableRow = null;
			if (!SPWebPartManager.IsDownLevelRender(this.Context))
			{
				using (IEnumerator enumerator = this.Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						TableRow tableRow2 = (TableRow)obj;
						if (tableRow2.ClientID == SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOGallery_SelectedPart", SPRequestParameterSource.Form))
						{
							tableRow = tableRow2;
							break;
						}
					}
					goto IL_00C2;
				}
			}
			if (SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOGallery_SelectButtons", SPRequestParameterSource.Form) != null)
			{
				int value = SPRequestParameterUtility.GetValue<int?>(this.Page.Request, "MSOGallery_SelectButtons", SPRequestParameterSource.Form).Value;
				tableRow = this.Rows[value] as SearchResult;
			}
			IL_00C2:
			if (tableRow == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotInResultSet"));
			}
			if (zone != null || this.ParentToolPane.InCustomToolPane)
			{
				int count = manager.WebParts.Count;
				if (count >= Utility.ConfigSettings.MaxZoneParts)
				{
					string @string = WebPartPageResource.GetString("TooManyWebParts");
					ULSEvent.eventULS6630.Send(manager.FullUrl.ToString(), @string);
					throw new WebPartPageUserException(@string);
				}
				int num = this.Rows.GetRowIndex(tableRow) - 2;
				if (SPWebPartManager.IsDownLevelRender(this.Context) && !this._searchResults[num].EulaAccepted())
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("MustAcceptEULA"));
				}
				WebPart webPart = this.LoadWebPart(this._searchResults[num]);
				if (webPart == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("CantAddWebpart"));
				}
				int num2 = 0;
				if (zone != null)
				{
					num2 = this.DetermineDestinationZoneIndex(zone, manager);
				}
				ULS.SendTraceTag(943285813U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Usage: Gallery: webpart {0} is getting added to page from \"{1}\" catalog", new object[]
				{
					WSSProps.GetStorageKey(webPart, manager.AttachedProperties).ToString(),
					this._searchResults[num].ResultType.ToString()
				});
				SPLayoutProperties splayoutProperties = new SPLayoutProperties(manager, webPart);
				if (this.ParentToolPane.InCustomToolPane)
				{
					ListViewWebPart listViewWebPart = webPart as ListViewWebPart;
					if (listViewWebPart != null)
					{
						listViewWebPart.SetupViewSchema(false);
					}
					else
					{
						XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
						if (xsltListViewWebPart != null)
						{
							SPList splist = xsltListViewWebPart.SPList;
							SPView spview = splist.DefaultView;
							if (spview == null || string.IsNullOrEmpty(spview.ListViewXml))
							{
								foreach (object obj2 in splist.Views)
								{
									SPView spview2 = (SPView)obj2;
									if (!string.IsNullOrEmpty(spview2.ListViewXml))
									{
										spview = spview2;
										break;
									}
								}
							}
							if (spview != null && !string.IsNullOrEmpty(spview.ListViewXml) && string.IsNullOrEmpty(xsltListViewWebPart.XmlDefinition))
							{
								xsltListViewWebPart.XmlDefinition = spview.ListViewXml;
							}
							xsltListViewWebPart.view = spview;
						}
					}
					this.ParentToolPane.FrontPageGalleryPart = webPart;
				}
				else if (this._searchResults[num].ResultType != SearchResultType.PagePart)
				{
					SPSupersetWebPart spsupersetWebPart = new SPSupersetWebPart(webPart, zone.ID, num2);
					manager.AddWebPartInternal(spsupersetWebPart);
				}
				else if (this._searchResults[num].ResultType == SearchResultType.PagePart)
				{
					if (webPart.IsClosed)
					{
						if (zone != null && manager.GetEffectiveAllowZoneChange(webPart))
						{
							splayoutProperties.SetZoneID(zone.ID, true);
						}
						if (zone != null)
						{
							splayoutProperties.ZoneIndex = manager.MakeSpaceForWebPart(webPart, num2, zone.ID, false);
						}
						splayoutProperties.SetIsClosed(false, true);
						manager.WPSaveIsIncludedToStore(splayoutProperties);
						manager.OpenClosedPart(webPart, zone, num2);
						int num3 = ((this._searchResults.Length != 1) ? ((int)this.ViewState["start"]) : ((int)this.ViewState["start"] - 10));
						if (num3 < 0)
						{
							num3 = 0;
						}
						manager.RemoveFromClosedWebParts(webPart);
						if (this.Browse)
						{
							this.BrowseWebParts(10, num3);
						}
						else
						{
							this.FindWebParts((string)this.ViewState["kw"], 10, num3);
						}
						this.RefreshResults = true;
					}
					else
					{
						this.Error = WebPartPageResource.GetString("AddTwiceError");
					}
				}
				if (num < this._searchResults.Length && num >= 0)
				{
					SearchResult searchResult = this._searchResults[num];
					if (zone == null || searchResult == null || searchResult.ResultType != SearchResultType.PagePart)
					{
					}
				}
			}
		}

		// Token: 0x0601CA32 RID: 117298 RVA: 0x009C71FC File Offset: 0x009C53FC
		protected virtual void CreateScript()
		{
			if (!SPWebPartManager.IsIE50UpRender(this.Context) && !SPWebPartManager.IsFF30UpRender(this.Context))
			{
				return;
			}
			string text = "";
			if (this.DisplayedResultCount > 0)
			{
				text = this.Rows[2].ClientID;
			}
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOGallery_SelectedPart", SPHttpUtility.NoEncode(text));
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOGallery_DropLocation", "");
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(SearchResultTable), "MSOGallery_SelectScript"))
			{
				ScriptBuilder scriptBuilder = new ScriptBuilder(false);
				scriptBuilder.AddStatement("var zoneChooserID = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ParentToolPane.ZoneChooserID) + "';");
				scriptBuilder.AddStatement("var dropd = document.getElementById(zoneChooserID);");
				scriptBuilder.AddStatement("if (document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value != ''){");
				if (!SPWebPartManager.IsDownLevelRender(this.Context))
				{
					scriptBuilder.AddStatement("var oldPartCell = getFirstChild(document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value)).nextSibling;");
					scriptBuilder.AddStatement("oldPartCell.className = 'UserCellSelected';");
					scriptBuilder.AddStatement("oldPartCell.style.cursor= 'pointer';");
				}
				scriptBuilder.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ParentToolPane.AddButtonID) + "').disabled = false;");
				scriptBuilder.AddStatement("var obj = document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value);");
				scriptBuilder.AddStatement("if (obj.dzc!=null) dropd.disabled = true;");
				scriptBuilder.AddStatement("else dropd.disabled = false;");
				scriptBuilder.AddStatement("if (obj.zoneid != null)");
				scriptBuilder.AddStatement("for (i=0; i<dropd.options.length; i++) {");
				scriptBuilder.AddStatement("if (dropd.options[i].value == obj.zoneid)");
				scriptBuilder.AddStatement("dropd.options[i].selected = true;}}");
				scriptBuilder.AddStatement("else {document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ParentToolPane.AddButtonID) + "').disabled = true;");
				scriptBuilder.AddStatement("dropd.disabled = true;}");
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(SearchResultTable), "MSOGallery_SelectScript", scriptBuilder.ScriptText);
			}
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(SearchResultTable), "MSOGallery_ResultScript"))
			{
				ScriptBuilder scriptBuilder2 = new ScriptBuilder(false);
				ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder2.AddFunction("MSOGallery_OnRowMouseDown");
				scriptFunction.AddParameter("e");
				scriptFunction.AddParameter("obj");
				scriptFunction.AddStatement("ev = (e)? e: window.event");
				scriptFunction.AddStatement("var dropd = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ParentToolPane.ZoneChooserID) + "');");
				scriptFunction.AddStatement("if (document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value != ''){");
				scriptFunction.AddStatement("var selectedPartCell = getFirstChild(document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value)).nextSibling;");
				scriptFunction.AddStatement("selectedPartCell.className = 'UserCell';");
				scriptFunction.AddStatement("selectedPartCell.style.cursor= 'pointer';}");
				scriptFunction.AddStatement("else { dropd.disabled = false;}");
				scriptFunction.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ParentToolPane.AddButtonID) + "').disabled = false;");
				scriptFunction.AddStatement("document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value = obj.id;");
				scriptFunction.AddStatement("var partNameCell = getFirstChild(obj).nextSibling;");
				scriptFunction.AddStatement("partNameCell.className ='UserCellSelected';");
				scriptFunction.AddStatement("partNameCell.style.cursor ='pointer';");
				scriptFunction.AddStatement("if (obj.dzc!=null) dropd.disabled = true;");
				scriptFunction.AddStatement("else dropd.disabled = false;");
				scriptFunction.AddStatement("if (obj.zoneid != null && MSOLayout_iBar.style.display != 'inline')");
				scriptFunction.AddStatement("for (i=0; i<dropd.options.length; i++) {");
				scriptFunction.AddStatement("if (dropd.options[i].value == obj.zoneid)");
				scriptFunction.AddStatement("dropd.options[i].selected = true;}");
				ScriptBuilder.ScriptFunction scriptFunction2 = scriptBuilder2.AddFunction("MSOGallery_OnResultKeyDown");
				scriptFunction2.AddParameter("obj");
				scriptFunction.AddStatement("ev = (e)? e: window.event");
				scriptFunction2.AddStatement("if (ev.keyCode == 32) {");
				scriptFunction2.AddStatement("MSOGallery_OnRowMouseDown(ev, obj.parentNode.parentNode);");
				scriptFunction2.AddStatement("ev.cancelBubble = true; }");
				ScriptBuilder.ScriptFunction scriptFunction3 = scriptBuilder2.AddFunction("MSOGallery_OnDragEnd");
				scriptFunction3.AddParameter("obj");
				if (!this.ParentToolPane.InCustomToolPane)
				{
					if (SPUtility.IsCompatibilityLevel15Up)
					{
						scriptFunction3.AddStatement("if (MSOLayout_iBar.getAttribute('goodDrop') != 'true') {MSOLayout_iBar.style.display = 'none'; return;}");
						scriptFunction3.AddStatement("MSOLayout_iBar.setAttribute('goodDrop', 'false');");
						scriptFunction3.AddStatement("document.forms[MSOWebPartPageFormName].MSOGallery_DropLocation.value = MSOLayout_cellToDrop;");
					}
					else
					{
						scriptFunction3.AddStatement("if (MSOLayout_iBar.goodDrop != 'true') {MSOLayout_iBar.style.display = 'none'; return;}");
						scriptFunction3.AddStatement("MSOLayout_iBar.goodDrop = 'false';");
						scriptFunction3.AddStatement("document.forms[MSOWebPartPageFormName].MSOGallery_DropLocation.value = MSOLayout_cellToDrop +','+MSOLayout_rowToDrop;");
					}
					scriptFunction3.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ParentToolPane.AddButtonID) + "').click();");
					scriptFunction3.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ParentToolPane.AddButtonID) + "').disabled = true;");
				}
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SearchResultTable), "MSOGallery_ResultScript", scriptBuilder2.ScriptText);
			}
		}

		// Token: 0x0601CA33 RID: 117299 RVA: 0x009C7634 File Offset: 0x009C5834
		protected int SearchText(string text, string pattern)
		{
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(pattern))
			{
				return 0;
			}
			int num = 0;
			int[] array = SearchResultTable.PatternPrefix(pattern);
			int num2 = -1;
			for (int i = 0; i < text.Length; i++)
			{
				while (num2 > -1 && pattern[num2 + 1] != text[i])
				{
					num2 = array[num2];
				}
				if (pattern[num2 + 1] == text[i])
				{
					num2++;
				}
				if (num2 == pattern.Length - 1)
				{
					num++;
					num2 = array[num2];
				}
			}
			return num;
		}

		// Token: 0x0601CA34 RID: 117300 RVA: 0x009C76B4 File Offset: 0x009C58B4
		private static int[] PatternPrefix(string pattern)
		{
			int num = -1;
			int[] array = new int[pattern.Length];
			array[0] = -1;
			for (int i = 1; i < pattern.Length; i++)
			{
				while (num > -1 && pattern[num + 1] != pattern[i])
				{
					num = array[num];
				}
				if (pattern[num + 1] == pattern[i])
				{
					num++;
				}
				array[i] = num;
			}
			return array;
		}

		// Token: 0x0601CA35 RID: 117301 RVA: 0x009C771C File Offset: 0x009C591C
		protected int DetermineDestinationZoneIndex(WebPartZone zone, SPWebPartManager manager)
		{
			int num = 0;
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				num = SPRequestParameterUtility.TryGetValue<int?>(this.Page.Request, "MSOGallery_DropLocation", SPRequestParameterSource.Form) ?? 0;
			}
			else
			{
				Orientation layoutOrientation = zone.LayoutOrientation;
				try
				{
					string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOGallery_DropLocation", SPRequestParameterSource.Form);
					string[] array = value.Split(new char[] { ',' });
					switch (layoutOrientation)
					{
					case Orientation.Horizontal:
						num = int.Parse(array[0], CultureInfo.InvariantCulture);
						break;
					case Orientation.Vertical:
						num = int.Parse(array[1], CultureInfo.InvariantCulture);
						break;
					}
				}
				catch (Exception)
				{
					num = 0;
				}
				num--;
				if (num < 0)
				{
					num = 0;
				}
			}
			return manager.DetermineZoneIndexFromDroppedPartLocation(num, zone.ID);
		}

		// Token: 0x0601CA36 RID: 117302 RVA: 0x009C77F8 File Offset: 0x009C59F8
		public int NextPage()
		{
			if ((bool)this.ViewState["brs"])
			{
				return this.BrowseWebParts(10, (int)this.ViewState["start"] + 10);
			}
			return this.FindWebParts((string)this.ViewState["kw"], 10, (int)this.ViewState["start"] + 10);
		}

		// Token: 0x0601CA37 RID: 117303 RVA: 0x009C7874 File Offset: 0x009C5A74
		public int PreviousPage()
		{
			if ((bool)this.ViewState["brs"])
			{
				return this.BrowseWebParts(10, Math.Max(0, (int)this.ViewState["start"] - 10));
			}
			return this.FindWebParts((string)this.ViewState["kw"], 10, Math.Max(0, (int)this.ViewState["start"] - 10));
		}

		// Token: 0x0601CA38 RID: 117304
		public abstract int BrowseWebParts(int maxResults, int startAt);

		// Token: 0x0601CA39 RID: 117305
		public abstract int FindWebParts(string keywords, int maxResults, int startAt);

		// Token: 0x0601CA3A RID: 117306
		protected abstract SearchResult CreateResult(string str);

		// Token: 0x0601CA3B RID: 117307
		public abstract WebPart LoadWebPart(SearchResult result);

		// Token: 0x04017EAB RID: 97963
		protected const string _resultKey = "sr";

		// Token: 0x04017EAC RID: 97964
		internal const string _rowMouseDownFunctionName = "MSOGallery_OnRowMouseDown";

		// Token: 0x04017EAD RID: 97965
		internal const string _rowDragEndFunctionName = "MSOGallery_OnDragEnd";

		// Token: 0x04017EAE RID: 97966
		internal const string CellKeyDownFunctionName = "MSOGallery_OnResultKeyDown";

		// Token: 0x04017EAF RID: 97967
		internal const string _dropLocationFieldName = "MSOGallery_DropLocation";

		// Token: 0x04017EB0 RID: 97968
		public const string _selectionFieldName = "MSOGallery_SelectedPart";

		// Token: 0x04017EB1 RID: 97969
		protected const int _titleWeight = 12;

		// Token: 0x04017EB2 RID: 97970
		protected const int _descriptionWeight = 10;

		// Token: 0x04017EB3 RID: 97971
		internal const int _resultOffset = 2;

		// Token: 0x04017EB4 RID: 97972
		private SearchResult[] _searchResults;

		// Token: 0x04017EB5 RID: 97973
		protected int _firstResult;

		// Token: 0x04017EB6 RID: 97974
		protected string _keywords;

		// Token: 0x04017EB7 RID: 97975
		protected int _lcid;

		// Token: 0x04017EB8 RID: 97976
		protected bool _browse;

		// Token: 0x04017EB9 RID: 97977
		protected bool _moreResults;

		// Token: 0x04017EBA RID: 97978
		protected Label _errorSpan;

		// Token: 0x04017EBB RID: 97979
		protected bool _errorRowCreated;

		// Token: 0x04017EBC RID: 97980
		internal ToolPane ParentToolPane;

		// Token: 0x04017EBD RID: 97981
		private bool _refreshResults;

		// Token: 0x04017EBE RID: 97982
		private HttpCookie _eulaCookie;
	}
}
