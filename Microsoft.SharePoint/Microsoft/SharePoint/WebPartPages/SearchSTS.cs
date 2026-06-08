using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Policy;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EC8 RID: 11976
	internal sealed class SearchSTS : SearchResultTable
	{
		// Token: 0x170095D8 RID: 38360
		// (get) Token: 0x0601CF61 RID: 118625 RVA: 0x009E71E1 File Offset: 0x009E53E1
		// (set) Token: 0x0601CF62 RID: 118626 RVA: 0x009E71E9 File Offset: 0x009E53E9
		public int UnfilteredCount
		{
			get
			{
				return this._unfilteredCount;
			}
			set
			{
				this._unfilteredCount = value;
			}
		}

		// Token: 0x170095D9 RID: 38361
		// (get) Token: 0x0601CF63 RID: 118627 RVA: 0x009E71F2 File Offset: 0x009E53F2
		// (set) Token: 0x0601CF64 RID: 118628 RVA: 0x009E71FA File Offset: 0x009E53FA
		public bool EnableMaxResults
		{
			get
			{
				return this._enableMaxResults;
			}
			set
			{
				this._enableMaxResults = value;
			}
		}

		// Token: 0x170095DA RID: 38362
		// (get) Token: 0x0601CF65 RID: 118629 RVA: 0x009E7203 File Offset: 0x009E5403
		public SPWeb ContextWeb
		{
			get
			{
				return SPControl.GetContextWeb(this.Context);
			}
		}

		// Token: 0x170095DB RID: 38363
		// (get) Token: 0x0601CF66 RID: 118630 RVA: 0x009E7210 File Offset: 0x009E5410
		private bool NeedFilter
		{
			get
			{
				return this._needFilter;
			}
		}

		// Token: 0x170095DC RID: 38364
		// (get) Token: 0x0601CF67 RID: 118631 RVA: 0x009E7218 File Offset: 0x009E5418
		private SearchSTS.ResultFilterType FilterType
		{
			get
			{
				if (this.Page == null || this._ddl == null)
				{
					return SearchSTS.ResultFilterType.All;
				}
				string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOGallery_FilterString", SPRequestParameterSource.Form);
				string value2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, this._ddl.UniqueID, SPRequestParameterSource.Form);
				if (value != null && value.Length > 0)
				{
					if (value == "MSOGallery_" + WebPartPageResource.GetString("AllItems"))
					{
						this._filterType = SearchSTS.ResultFilterType.All;
					}
					else if (value == "MSOGallery_" + WebPartPageResource.GetString("WebParts"))
					{
						this._filterType = SearchSTS.ResultFilterType.WebParts;
					}
					else if (value == "MSOGallery_" + WebPartPageResource.GetString("Lists"))
					{
						this._filterType = SearchSTS.ResultFilterType.Lists;
					}
					else if (value == "MSOGallery_" + WebPartPageResource.GetString("DocLibraries"))
					{
						this._filterType = SearchSTS.ResultFilterType.DocLibs;
					}
					else
					{
						this._filterType = SearchSTS.ResultFilterType.Custom;
					}
					return this._filterType;
				}
				if (value2 == null || value2 == "MSOGallery_" + WebPartPageResource.GetString("AllItems"))
				{
					this._filterType = SearchSTS.ResultFilterType.All;
				}
				else if (value2 == "MSOGallery_" + WebPartPageResource.GetString("WebParts"))
				{
					this._filterType = SearchSTS.ResultFilterType.WebParts;
				}
				else if (value2 == "MSOGallery_" + WebPartPageResource.GetString("Lists"))
				{
					this._filterType = SearchSTS.ResultFilterType.Lists;
				}
				else if (value2 == "MSOGallery_" + WebPartPageResource.GetString("DocLibraries"))
				{
					this._filterType = SearchSTS.ResultFilterType.DocLibs;
				}
				else
				{
					this._filterType = SearchSTS.ResultFilterType.Custom;
				}
				return this._filterType;
			}
		}

		// Token: 0x170095DD RID: 38365
		// (get) Token: 0x0601CF68 RID: 118632 RVA: 0x009E73C3 File Offset: 0x009E55C3
		public DropDownList FilterDropDown
		{
			get
			{
				this.EnsureChildControls();
				return this._ddl;
			}
		}

		// Token: 0x0601CF69 RID: 118633 RVA: 0x009E73D1 File Offset: 0x009E55D1
		public SearchSTS()
		{
			if (this.ContextWeb == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
			}
		}

		// Token: 0x170095DE RID: 38366
		// (get) Token: 0x0601CF6A RID: 118634 RVA: 0x009E7406 File Offset: 0x009E5606
		// (set) Token: 0x0601CF6B RID: 118635 RVA: 0x009E740E File Offset: 0x009E560E
		public bool ShowDescription
		{
			get
			{
				return this._showDescription;
			}
			set
			{
				this._showDescription = value;
			}
		}

		// Token: 0x0601CF6C RID: 118636 RVA: 0x009E7418 File Offset: 0x009E5618
		public override int BrowseWebParts(int maxResults, int startAt)
		{
			if (maxResults > 0)
			{
				this.EnsureChildControls();
			}
			ArrayList arrayList = new ArrayList();
			base.FirstResultIndex = startAt;
			base.Browse = true;
			SPListCollection allLists = this.GetAllLists();
			if (allLists != null)
			{
				foreach (object obj in allLists)
				{
					SPList splist = (SPList)obj;
					if (this.ShowList(splist))
					{
						arrayList.Add(new STSResult(splist, this.ShowDescription)
						{
							Score = 0
						});
					}
					if (!splist.Hidden && (!(splist is SPDocumentLibrary) || !((SPDocumentLibrary)splist).IsCatalog))
					{
						this.UnfilteredCount++;
					}
				}
			}
			ArrayList arrayList2 = null;
			if (this.SPWebPartManager.RootWeb != null)
			{
				arrayList2 = this.FindSTSWebParts(null);
			}
			if (arrayList2 != null && (this.FilterType == SearchSTS.ResultFilterType.WebParts || this.FilterType == SearchSTS.ResultFilterType.All || this.FilterType == SearchSTS.ResultFilterType.Custom))
			{
				arrayList.AddRange(arrayList2);
			}
			arrayList.Sort();
			base.MoreResults = startAt + maxResults < arrayList.Count;
			int count = arrayList.Count;
			if (maxResults > 0)
			{
				if (this.EnableMaxResults)
				{
					arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
				}
				base.SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
			}
			return count;
		}

		// Token: 0x0601CF6D RID: 118637 RVA: 0x009E7584 File Offset: 0x009E5784
		public override int FindWebParts(string qryString, int maxResults, int startAt)
		{
			if (maxResults > 0)
			{
				this.EnsureChildControls();
			}
			ArrayList arrayList = new ArrayList();
			string[] array = qryString.Split(null);
			base.Keywords = qryString;
			base.FirstResultIndex = startAt;
			ArrayList arrayList2 = this.FindListWebParts(array);
			if (arrayList2 != null)
			{
				arrayList.AddRange(arrayList2);
			}
			ArrayList arrayList3 = null;
			if (this.SPWebPartManager.RootWeb != null)
			{
				arrayList3 = this.FindSTSWebParts(array);
			}
			if (arrayList3 != null && (this.FilterType == SearchSTS.ResultFilterType.WebParts || this.FilterType == SearchSTS.ResultFilterType.All || this.FilterType == SearchSTS.ResultFilterType.Custom))
			{
				arrayList.AddRange(arrayList3);
			}
			arrayList.Sort();
			base.MoreResults = startAt + maxResults < arrayList.Count;
			int count = arrayList.Count;
			if (maxResults > 0)
			{
				if (this.EnableMaxResults)
				{
					arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
				}
				base.SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
			}
			return count;
		}

		// Token: 0x0601CF6E RID: 118638 RVA: 0x009E7664 File Offset: 0x009E5864
		private SPListCollection GetAllLists()
		{
			SPListCollection lists = this.ContextWeb.Lists;
			if (lists == null || lists.Count <= 0)
			{
				return null;
			}
			return lists;
		}

		// Token: 0x0601CF6F RID: 118639 RVA: 0x009E768C File Offset: 0x009E588C
		private ArrayList FindListWebParts(string[] keywords)
		{
			ArrayList arrayList = new ArrayList();
			SPListCollection allLists = this.GetAllLists();
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			for (int i = 0; i < keywords.Length; i++)
			{
				keywords[i] = keywords[i].ToUpper(currentUICulture);
			}
			if (allLists != null)
			{
				foreach (object obj in allLists)
				{
					SPList splist = (SPList)obj;
					if (!splist.Hidden && (!(splist is SPDocumentLibrary) || !((SPDocumentLibrary)splist).IsCatalog))
					{
						string text = splist.Title.ToUpper(currentUICulture);
						string text2 = splist.Description.ToUpper(currentUICulture);
						if (keywords != null)
						{
							STSResult stsresult = null;
							bool flag = false;
							foreach (string text3 in keywords)
							{
								if (!string.IsNullOrEmpty(text3))
								{
									int num = base.SearchText(text, text3);
									int num2 = base.SearchText(text2, text3);
									int num3 = num * 12 + num2 * 10;
									if (num3 > 0)
									{
										if (!flag)
										{
											this.UnfilteredCount++;
											if (!this.ShowList(splist))
											{
												break;
											}
											stsresult = new STSResult(splist, this.ShowDescription);
											stsresult.Score = num3;
											arrayList.Add(stsresult);
											flag = true;
										}
										else
										{
											stsresult.Score += num3;
										}
									}
								}
							}
						}
					}
				}
			}
			return arrayList;
		}

		// Token: 0x0601CF70 RID: 118640 RVA: 0x009E7820 File Offset: 0x009E5A20
		private bool ShowList(SPList list)
		{
			return (this.FilterType == SearchSTS.ResultFilterType.All || (this.FilterType == SearchSTS.ResultFilterType.Lists && !(list is SPDocumentLibrary)) || (this.FilterType == SearchSTS.ResultFilterType.DocLibs && list is SPDocumentLibrary)) && (!(list is SPDocumentLibrary) || !((SPDocumentLibrary)list).IsCatalog) && !list.Hidden;
		}

		// Token: 0x170095DF RID: 38367
		// (get) Token: 0x0601CF71 RID: 118641 RVA: 0x009E7878 File Offset: 0x009E5A78
		private SPListItemCollection WebPartCatalogItems
		{
			get
			{
				if (this._webPartCatalogItems == null)
				{
					SPWeb web = this.SPWebPartManager.Web;
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							SPDocumentLibrary spdocumentLibrary = null;
							if (web.IsRootWeb)
							{
								using (IEnumerator enumerator = web.Lists.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										object obj = enumerator.Current;
										SPList splist = (SPList)obj;
										if (splist.BaseTemplate == SPListTemplateType.WebPartCatalog)
										{
											spdocumentLibrary = (SPDocumentLibrary)splist;
											break;
										}
									}
									goto IL_008A;
								}
							}
							spdocumentLibrary = (SPDocumentLibrary)web.Site.GetCatalog(SPListTemplateType.WebPartCatalog);
							IL_008A:
							if (spdocumentLibrary != null)
							{
								this._webPartCatalogItems = spdocumentLibrary.GetItems(new SPQuery
								{
									IncludeMandatoryColumns = true,
									ViewFields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"Group\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef>"
								});
							}
						}
						catch (Exception)
						{
							this._webPartCatalogItems = null;
						}
					}
				}
				return this._webPartCatalogItems;
			}
		}

		// Token: 0x0601CF72 RID: 118642 RVA: 0x009E7980 File Offset: 0x009E5B80
		private ArrayList FindSTSWebParts(string[] keywords)
		{
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			SPListItemCollection webPartCatalogItems = this.WebPartCatalogItems;
			if (webPartCatalogItems == null || webPartCatalogItems.Count < 1)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			if (keywords != null)
			{
				for (int i = 0; i < keywords.Length; i++)
				{
					keywords[i] = keywords[i].ToUpper(currentUICulture);
				}
			}
			foreach (object obj in webPartCatalogItems)
			{
				SPListItem splistItem = (SPListItem)obj;
				string text = (string)splistItem.GetValue("Title");
				string text2 = (string)splistItem.GetValue("WebPartDescription");
				string text3 = (string)splistItem.GetValue("WebPartPartImageLarge");
				string text4 = (string)splistItem.GetValue("WebPartAssembly");
				string text5 = (string)splistItem.GetValue("WebPartTypeName");
				text3 = Utility.ReplaceClassResourcePathTokens(text3, text4, text5);
				if (string.IsNullOrEmpty(text))
				{
					text = splistItem.Name;
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = WebPartPageResource.GetString("NoWebPartDescriptionToolTip");
				}
				STSWebPartResult stswebPartResult = null;
				if (keywords != null)
				{
					string text6 = text.ToUpper(currentUICulture);
					string text7 = text2.ToUpper(currentUICulture);
					bool flag = false;
					foreach (string text8 in keywords)
					{
						if (!string.IsNullOrEmpty(text8))
						{
							int num = base.SearchText(text6, text8);
							int num2 = base.SearchText(text7, text8);
							int num3 = num * 12 + num2 * 10;
							if (num3 > 0)
							{
								if (!flag)
								{
									stswebPartResult = new STSWebPartResult(text, text2, (string)splistItem.GetValue("EncodedAbsUrl"), text3);
									stswebPartResult.Score = num3;
									flag = true;
								}
								else
								{
									stswebPartResult.Score += num3;
								}
							}
						}
					}
				}
				else
				{
					stswebPartResult = new STSWebPartResult(text, text2, (string)splistItem.GetValue("EncodedAbsUrl"), text3);
				}
				if (stswebPartResult != null)
				{
					this.UnfilteredCount++;
					if (this.FilterType == SearchSTS.ResultFilterType.Custom)
					{
						string text9 = (string)splistItem.GetValue("Group");
						ArrayList arrayList2 = SearchSTS.GroupsFromString(text9);
						string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOGallery_FilterString", SPRequestParameterSource.Form);
						string text10 = ((!string.IsNullOrEmpty(value)) ? value : SPRequestParameterUtility.GetValue<string>(this.Page.Request, this._ddl.UniqueID, SPRequestParameterSource.Form));
						bool flag2 = false;
						if (arrayList2 != null)
						{
							foreach (object obj2 in arrayList2)
							{
								string text11 = (string)obj2;
								if (string.Compare(text11, text10, true, currentUICulture) == 0)
								{
									flag2 = true;
									break;
								}
							}
						}
						if (!flag2)
						{
							continue;
						}
					}
					arrayList.Add(stswebPartResult);
				}
			}
			return arrayList;
		}

		// Token: 0x0601CF73 RID: 118643 RVA: 0x009E7C88 File Offset: 0x009E5E88
		protected override SearchResult CreateResult(string str)
		{
			char[] array = new char[1];
			char[] array2 = array;
			string[] array3 = str.Split(array2);
			switch ((SearchResultType)Enum.Parse(typeof(SearchResultType), array3[0]))
			{
			case SearchResultType.List:
				return new STSResult(str);
			case SearchResultType.StsPart:
				return new STSWebPartResult(str);
			default:
				return null;
			}
		}

		// Token: 0x0601CF74 RID: 118644 RVA: 0x009E7CE4 File Offset: 0x009E5EE4
		public override WebPart LoadWebPart(SearchResult result)
		{
			WebPart webPart = null;
			try
			{
				string text = result.Serialize();
				char[] array = new char[1];
				char[] array2 = array;
				text.Split(array2);
				switch (result.ResultType)
				{
				case SearchResultType.List:
				{
					STSResult stsresult = (STSResult)result;
					SPList splist = this.ContextWeb.Lists[stsresult.Title];
					webPart = SearchSTS.CreateWebPartFromList(splist, this.ContextWeb, this.ParentToolPane.InCustomToolPane);
					webPart.CatalogIconImageUrl = result.PartImageLink;
					break;
				}
				case SearchResultType.StsPart:
				{
					STSWebPartResult stswebPartResult = (STSWebPartResult)result;
					string fileAsString = this.SPWebPartManager.RootWeb.GetFileAsString(stswebPartResult.FileRef);
					SPWebPartManager spwebPartManager = this.SPWebPartManager;
					Uri uri = (this.ParentToolPane.InCustomToolPane ? new Uri(spwebPartManager.Web.Url) : SPAlternateUrl.ContextUri);
					using (StringReader stringReader = new StringReader(fileAsString))
					{
						WebPartImporter webPartImporter = WebPartImporter.Import(spwebPartManager, new XmlTextReader(stringReader)
						{
							DtdProcessing = DtdProcessing.Prohibit
						}, true, uri, this.ContextWeb);
						webPart = webPartImporter.ImportedWebPart;
					}
					break;
				}
				}
			}
			catch (WebPartPageUserException)
			{
				throw;
			}
			catch (SPException ex)
			{
				throw new WebPartPageUserException(ex.Message);
			}
			catch (UnauthorizedAccessException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				if (ex2 is SecurityException || ex2 is PolicyException)
				{
					throw;
				}
				webPart = null;
			}
			return webPart;
		}

		// Token: 0x0601CF75 RID: 118645 RVA: 0x009E7EB4 File Offset: 0x009E60B4
		public static WebPart CreateWebPartFromList(SPList list, SPWeb web)
		{
			return SearchSTS.CreateWebPartFromList(list, web, false);
		}

		// Token: 0x0601CF76 RID: 118646 RVA: 0x009E7EC0 File Offset: 0x009E60C0
		public static WebPart CreateWebPartFromList(SPList list, SPWeb web, bool forCustomToolpane)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			WebPart webPart = SPWebPartManager.CreateWebPartFromList(list, forCustomToolpane);
			web.WebPartManager.RegisterWebPart(webPart, false);
			return webPart;
		}

		// Token: 0x0601CF77 RID: 118647 RVA: 0x009E7F00 File Offset: 0x009E6100
		protected override void CreateHeaderRow()
		{
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			tableCell.VerticalAlign = VerticalAlign.Bottom;
			tableCell.ColumnSpan = 2;
			LiteralControl literalControl = new LiteralControl("<table class='UserSectionTitle' style='margin-bottom:3px'><tr><td class='ms-bold' valign='bottom'>" + SPHttpUtility.HtmlEncode(this.Title) + "</td>");
			if (this.NeedFilter && this.SPWebPartManager.IE50UpRender)
			{
				if (Utility.IsBidiWeb())
				{
					LiteralControl literalControl2 = literalControl;
					literalControl2.Text = literalControl2.Text + "<td align='left' style='padding-bottom:2px'><span tabindex='0' title='" + WebPartPageResource.GetString("FilterList") + "'";
				}
				else
				{
					LiteralControl literalControl3 = literalControl;
					literalControl3.Text = literalControl3.Text + "<td align='right' style='padding-bottom:2px'><span tabindex='0' title='" + WebPartPageResource.GetString("FilterList") + "'";
				}
				LiteralControl literalControl4 = literalControl;
				literalControl4.Text += "style='cursor:hand' ondrag='return false;' onclick='MSOTlPn_ShowListFilter();' onkeydown='if(event.keyCode == 32 || event.keyCode == 13) {this.click(); event.returnValue = false; event.cancelBubble=true;}'>";
				LiteralControl literalControl5 = literalControl;
				string text = literalControl5.Text;
				literalControl5.Text = string.Concat(new string[]
				{
					text,
					"<img align='absbottom' alt='",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("FilterList")),
					"' src='",
					SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/wpfilter.gif")),
					"' width='16' height='16'/><a tabindex='-1' ondrag='return false;' href='#'>&#160;",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Filter")),
					"</a></span></td>"
				});
			}
			LiteralControl literalControl6 = literalControl;
			literalControl6.Text += "</tr></table>";
			tableCell.Controls.Add(literalControl);
			tableRow.Cells.Add(tableCell);
			this.Rows.Add(tableRow);
			if (this.NeedFilter)
			{
				string text2 = (Utility.IsBidiWeb() ? "<div style='text-align: left;" : "<div style='text-align: right;");
				LiteralControl literalControl7 = new LiteralControl(SPHttpUtility.NoEncode(text2));
				if (SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOGallery_FilterVisible", SPRequestParameterSource.Form) != "true" && this.SPWebPartManager.IE50UpRender)
				{
					LiteralControl literalControl8 = literalControl7;
					literalControl8.Text += "display:none;";
				}
				LiteralControl literalControl9 = literalControl7;
				literalControl9.Text += "padding-top:3px' id='WebPartListFilter'>";
				tableCell.Controls.Add(literalControl7);
				this._ddl = new DropDownList();
				this._ddl.AutoPostBack = true;
				this._ddl.CssClass = "UserSelect";
				this._ddl.Attributes["title"] = WebPartPageResource.GetString("Filter");
				LabelTagControl labelTagControl = new LabelTagControl(this._ddl, WebPartPageResource.GetString("Show") + " ");
				tableCell.Controls.Add(labelTagControl);
				tableCell.Controls.Add(this._ddl);
				if (this._ddl.Items.Count == 0)
				{
					ListItem listItem = new ListItem(WebPartPageResource.GetString("AllItems"), "MSOGallery_" + WebPartPageResource.GetString("AllItems"));
					this._ddl.Items.Add(listItem);
					listItem.Selected = this.FilterType == SearchSTS.ResultFilterType.All;
					listItem = new ListItem(WebPartPageResource.GetString("WebParts"), "MSOGallery_" + WebPartPageResource.GetString("WebParts"));
					this._ddl.Items.Add(listItem);
					listItem.Selected = this.FilterType == SearchSTS.ResultFilterType.WebParts;
					listItem = new ListItem(WebPartPageResource.GetString("Lists"), "MSOGallery_" + WebPartPageResource.GetString("Lists"));
					this._ddl.Items.Add(listItem);
					listItem.Selected = this.FilterType == SearchSTS.ResultFilterType.Lists;
					listItem = new ListItem(WebPartPageResource.GetString("DocLibraries"), "MSOGallery_" + WebPartPageResource.GetString("DocLibraries"));
					this._ddl.Items.Add(listItem);
					listItem.Selected = this.FilterType == SearchSTS.ResultFilterType.DocLibs;
				}
				SPListItemCollection webPartCatalogItems = this.WebPartCatalogItems;
				if (webPartCatalogItems != null && webPartCatalogItems.Count > 0)
				{
					foreach (object obj in webPartCatalogItems)
					{
						SPListItem splistItem = (SPListItem)obj;
						string text3 = (string)splistItem.GetValue("Group");
						ArrayList arrayList = SearchSTS.GroupsFromString(text3);
						if (arrayList != null)
						{
							foreach (object obj2 in arrayList)
							{
								string text4 = (string)obj2;
								if (text4 != null && text4.Length > 0 && this._ddl.Items.FindByValue(text4) == null)
								{
									ListItem listItem = new ListItem(Utility.FakeHTMLEllipsis(text4, 25), text4);
									this._ddl.Items.Add(listItem);
									listItem.Selected = this.FilterType == SearchSTS.ResultFilterType.Custom && (text4 == SPRequestParameterUtility.GetValue<string>(this.Page.Request, this._ddl.UniqueID, SPRequestParameterSource.Form) || text4 == SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOGallery_FilterString", SPRequestParameterSource.Form));
								}
							}
						}
					}
				}
				this._ddl.SelectedIndexChanged += this.OnFilterChange;
				tableCell.Controls.Add(new LiteralControl("</div>"));
			}
		}

		// Token: 0x0601CF78 RID: 118648 RVA: 0x009E8488 File Offset: 0x009E6688
		private void OnFilterChange(object s, EventArgs e)
		{
			base.RefreshResults = true;
			base.FirstResultIndex = 0;
		}

		// Token: 0x0601CF79 RID: 118649 RVA: 0x009E8498 File Offset: 0x009E6698
		private static ArrayList GroupsFromString(string group)
		{
			ArrayList arrayList = null;
			if (group != null && group.Length > 0)
			{
				arrayList = new ArrayList();
				int num = 0;
				int num2;
				while ((num2 = group.IndexOf(";#", num)) != -1)
				{
					arrayList.Add(group.Substring(num, num2 - num));
					num = num2 + 2;
				}
				arrayList.Add(group.Substring(num));
			}
			return arrayList;
		}

		// Token: 0x170095E0 RID: 38368
		// (get) Token: 0x0601CF7A RID: 118650 RVA: 0x009E84F4 File Offset: 0x009E66F4
		private SPWebPartManager SPWebPartManager
		{
			get
			{
				return WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			}
		}

		// Token: 0x040181B0 RID: 98736
		private const string _strPageLibViewFields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"Group\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef>";

		// Token: 0x040181B1 RID: 98737
		private bool _showDescription = true;

		// Token: 0x040181B2 RID: 98738
		private bool _enableMaxResults = true;

		// Token: 0x040181B3 RID: 98739
		private DropDownList _ddl;

		// Token: 0x040181B4 RID: 98740
		private int _unfilteredCount;

		// Token: 0x040181B5 RID: 98741
		private bool _needFilter = true;

		// Token: 0x040181B6 RID: 98742
		private SearchSTS.ResultFilterType _filterType;

		// Token: 0x040181B7 RID: 98743
		private SPListItemCollection _webPartCatalogItems;

		// Token: 0x02002EC9 RID: 11977
		public enum ResultFilterType
		{
			// Token: 0x040181B9 RID: 98745
			All,
			// Token: 0x040181BA RID: 98746
			WebParts,
			// Token: 0x040181BB RID: 98747
			Lists,
			// Token: 0x040181BC RID: 98748
			DocLibs,
			// Token: 0x040181BD RID: 98749
			Custom
		}
	}
}
