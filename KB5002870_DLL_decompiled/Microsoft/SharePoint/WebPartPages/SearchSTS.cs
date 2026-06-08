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

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SearchSTS : SearchResultTable
{
	public enum ResultFilterType
	{
		All,
		WebParts,
		Lists,
		DocLibs,
		Custom
	}

	private const string _strPageLibViewFields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"Group\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef>";

	private bool _showDescription = true;

	private bool _enableMaxResults = true;

	private DropDownList _ddl;

	private int _unfilteredCount;

	private bool _needFilter = true;

	private ResultFilterType _filterType;

	private SPListItemCollection _webPartCatalogItems;

	public int UnfilteredCount
	{
		get
		{
			return _unfilteredCount;
		}
		set
		{
			_unfilteredCount = value;
		}
	}

	public bool EnableMaxResults
	{
		get
		{
			return _enableMaxResults;
		}
		set
		{
			_enableMaxResults = value;
		}
	}

	public SPWeb ContextWeb => SPControl.GetContextWeb(Context);

	private bool NeedFilter => _needFilter;

	private ResultFilterType FilterType
	{
		get
		{
			if (Page == null || _ddl == null)
			{
				return ResultFilterType.All;
			}
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOGallery_FilterString", SPRequestParameterSource.Form);
			string value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, _ddl.UniqueID, SPRequestParameterSource.Form);
			if (value != null && value.Length > 0)
			{
				if (value == "MSOGallery_" + WebPartPageResource.GetString("AllItems"))
				{
					_filterType = ResultFilterType.All;
				}
				else if (value == "MSOGallery_" + WebPartPageResource.GetString("WebParts"))
				{
					_filterType = ResultFilterType.WebParts;
				}
				else if (value == "MSOGallery_" + WebPartPageResource.GetString("Lists"))
				{
					_filterType = ResultFilterType.Lists;
				}
				else if (value == "MSOGallery_" + WebPartPageResource.GetString("DocLibraries"))
				{
					_filterType = ResultFilterType.DocLibs;
				}
				else
				{
					_filterType = ResultFilterType.Custom;
				}
				return _filterType;
			}
			if (value2 == null || value2 == "MSOGallery_" + WebPartPageResource.GetString("AllItems"))
			{
				_filterType = ResultFilterType.All;
			}
			else if (value2 == "MSOGallery_" + WebPartPageResource.GetString("WebParts"))
			{
				_filterType = ResultFilterType.WebParts;
			}
			else if (value2 == "MSOGallery_" + WebPartPageResource.GetString("Lists"))
			{
				_filterType = ResultFilterType.Lists;
			}
			else if (value2 == "MSOGallery_" + WebPartPageResource.GetString("DocLibraries"))
			{
				_filterType = ResultFilterType.DocLibs;
			}
			else
			{
				_filterType = ResultFilterType.Custom;
			}
			return _filterType;
		}
	}

	public DropDownList FilterDropDown
	{
		get
		{
			EnsureChildControls();
			return _ddl;
		}
	}

	public bool ShowDescription
	{
		get
		{
			return _showDescription;
		}
		set
		{
			_showDescription = value;
		}
	}

	private SPListItemCollection WebPartCatalogItems
	{
		get
		{
			if (_webPartCatalogItems == null)
			{
				SPWeb web = SPWebPartManager.Web;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						SPDocumentLibrary sPDocumentLibrary = null;
						if (web.IsRootWeb)
						{
							foreach (SPList list in web.Lists)
							{
								if (list.BaseTemplate == SPListTemplateType.WebPartCatalog)
								{
									sPDocumentLibrary = (SPDocumentLibrary)list;
									break;
								}
							}
						}
						else
						{
							sPDocumentLibrary = (SPDocumentLibrary)web.Site.GetCatalog(SPListTemplateType.WebPartCatalog);
						}
						if (sPDocumentLibrary != null)
						{
							SPQuery sPQuery = new SPQuery();
							sPQuery.IncludeMandatoryColumns = true;
							sPQuery.ViewFields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"Group\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef>";
							_webPartCatalogItems = sPDocumentLibrary.GetItems(sPQuery);
						}
					}
					catch (Exception)
					{
						_webPartCatalogItems = null;
					}
				}
			}
			return _webPartCatalogItems;
		}
	}

	private SPWebPartManager SPWebPartManager => WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;

	public SearchSTS()
	{
		if (ContextWeb == null)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
		}
	}

	public override int BrowseWebParts(int maxResults, int startAt)
	{
		if (maxResults > 0)
		{
			EnsureChildControls();
		}
		ArrayList arrayList = new ArrayList();
		base.FirstResultIndex = startAt;
		base.Browse = true;
		SPListCollection allLists = GetAllLists();
		if (allLists != null)
		{
			foreach (SPList item in allLists)
			{
				if (ShowList(item))
				{
					STSResult sTSResult = new STSResult(item, ShowDescription);
					sTSResult.Score = 0;
					arrayList.Add(sTSResult);
				}
				if (!item.Hidden && (!(item is SPDocumentLibrary) || !((SPDocumentLibrary)item).IsCatalog))
				{
					UnfilteredCount++;
				}
			}
		}
		ArrayList arrayList2 = null;
		if (SPWebPartManager.RootWeb != null)
		{
			arrayList2 = FindSTSWebParts(null);
		}
		if (arrayList2 != null && (FilterType == ResultFilterType.WebParts || FilterType == ResultFilterType.All || FilterType == ResultFilterType.Custom))
		{
			arrayList.AddRange(arrayList2);
		}
		arrayList.Sort();
		base.MoreResults = startAt + maxResults < arrayList.Count;
		int count = arrayList.Count;
		if (maxResults > 0)
		{
			if (EnableMaxResults)
			{
				arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
			}
			SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
		}
		return count;
	}

	public override int FindWebParts(string qryString, int maxResults, int startAt)
	{
		if (maxResults > 0)
		{
			EnsureChildControls();
		}
		ArrayList arrayList = new ArrayList();
		string[] keywords = qryString.Split(null);
		base.Keywords = qryString;
		base.FirstResultIndex = startAt;
		ArrayList arrayList2 = FindListWebParts(keywords);
		if (arrayList2 != null)
		{
			arrayList.AddRange(arrayList2);
		}
		ArrayList arrayList3 = null;
		if (SPWebPartManager.RootWeb != null)
		{
			arrayList3 = FindSTSWebParts(keywords);
		}
		if (arrayList3 != null && (FilterType == ResultFilterType.WebParts || FilterType == ResultFilterType.All || FilterType == ResultFilterType.Custom))
		{
			arrayList.AddRange(arrayList3);
		}
		arrayList.Sort();
		base.MoreResults = startAt + maxResults < arrayList.Count;
		int count = arrayList.Count;
		if (maxResults > 0)
		{
			if (EnableMaxResults)
			{
				arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
			}
			SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
		}
		return count;
	}

	private SPListCollection GetAllLists()
	{
		SPListCollection lists = ContextWeb.Lists;
		if (lists == null || lists.Count <= 0)
		{
			return null;
		}
		return lists;
	}

	private ArrayList FindListWebParts(string[] keywords)
	{
		ArrayList arrayList = new ArrayList();
		SPListCollection allLists = GetAllLists();
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		for (int i = 0; i < keywords.Length; i++)
		{
			keywords[i] = keywords[i].ToUpper(currentUICulture);
		}
		if (allLists != null)
		{
			foreach (SPList item in allLists)
			{
				if (item.Hidden || (item is SPDocumentLibrary && ((SPDocumentLibrary)item).IsCatalog))
				{
					continue;
				}
				string text = item.Title.ToUpper(currentUICulture);
				string text2 = item.Description.ToUpper(currentUICulture);
				if (keywords == null)
				{
					continue;
				}
				STSResult sTSResult = null;
				bool flag = false;
				foreach (string text3 in keywords)
				{
					if (string.IsNullOrEmpty(text3))
					{
						continue;
					}
					int num = SearchText(text, text3);
					int num2 = SearchText(text2, text3);
					int num3 = num * 12 + num2 * 10;
					if (num3 <= 0)
					{
						continue;
					}
					if (!flag)
					{
						UnfilteredCount++;
						if (!ShowList(item))
						{
							break;
						}
						sTSResult = new STSResult(item, ShowDescription);
						sTSResult.Score = num3;
						arrayList.Add(sTSResult);
						flag = true;
					}
					else
					{
						sTSResult.Score += num3;
					}
				}
			}
		}
		return arrayList;
	}

	private bool ShowList(SPList list)
	{
		if ((FilterType == ResultFilterType.All || (FilterType == ResultFilterType.Lists && !(list is SPDocumentLibrary)) || (FilterType == ResultFilterType.DocLibs && list is SPDocumentLibrary)) && (!(list is SPDocumentLibrary) || !((SPDocumentLibrary)list).IsCatalog))
		{
			return !list.Hidden;
		}
		return false;
	}

	private ArrayList FindSTSWebParts(string[] keywords)
	{
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		SPListItemCollection webPartCatalogItems = WebPartCatalogItems;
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
		foreach (SPListItem item in webPartCatalogItems)
		{
			string text = (string)item.GetValue("Title");
			string text2 = (string)item.GetValue("WebPartDescription");
			string originalString = (string)item.GetValue("WebPartPartImageLarge");
			string assembly = (string)item.GetValue("WebPartAssembly");
			string typeName = (string)item.GetValue("WebPartTypeName");
			originalString = Utility.ReplaceClassResourcePathTokens(originalString, assembly, typeName);
			if (string.IsNullOrEmpty(text))
			{
				text = item.Name;
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = WebPartPageResource.GetString("NoWebPartDescriptionToolTip");
			}
			STSWebPartResult sTSWebPartResult = null;
			if (keywords != null)
			{
				string text3 = text.ToUpper(currentUICulture);
				string text4 = text2.ToUpper(currentUICulture);
				bool flag = false;
				foreach (string text5 in keywords)
				{
					if (string.IsNullOrEmpty(text5))
					{
						continue;
					}
					int num = SearchText(text3, text5);
					int num2 = SearchText(text4, text5);
					int num3 = num * 12 + num2 * 10;
					if (num3 > 0)
					{
						if (!flag)
						{
							sTSWebPartResult = new STSWebPartResult(text, text2, (string)item.GetValue("EncodedAbsUrl"), originalString);
							sTSWebPartResult.Score = num3;
							flag = true;
						}
						else
						{
							sTSWebPartResult.Score += num3;
						}
					}
				}
			}
			else
			{
				sTSWebPartResult = new STSWebPartResult(text, text2, (string)item.GetValue("EncodedAbsUrl"), originalString);
			}
			if (sTSWebPartResult == null)
			{
				continue;
			}
			UnfilteredCount++;
			if (FilterType == ResultFilterType.Custom)
			{
				string text6 = (string)item.GetValue("Group");
				ArrayList arrayList2 = GroupsFromString(text6);
				string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOGallery_FilterString", SPRequestParameterSource.Form);
				string strB = ((!string.IsNullOrEmpty(value)) ? value : SPRequestParameterUtility.GetValue<string>(Page.Request, _ddl.UniqueID, SPRequestParameterSource.Form));
				bool flag2 = false;
				if (arrayList2 != null)
				{
					foreach (string item2 in arrayList2)
					{
						if (string.Compare(item2, strB, ignoreCase: true, currentUICulture) == 0)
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
			arrayList.Add(sTSWebPartResult);
		}
		return arrayList;
	}

	protected override SearchResult CreateResult(string str)
	{
		char[] array = new char[1];
		char[] separator = array;
		string[] array2 = str.Split(separator);
		return (SearchResultType)Enum.Parse(typeof(SearchResultType), array2[0]) switch
		{
			SearchResultType.List => new STSResult(str), 
			SearchResultType.StsPart => new STSWebPartResult(str), 
			_ => null, 
		};
	}

	public override System.Web.UI.WebControls.WebParts.WebPart LoadWebPart(SearchResult result)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		try
		{
			string text = result.Serialize();
			char[] array = new char[1];
			char[] separator = array;
			text.Split(separator);
			switch (result.ResultType)
			{
			case SearchResultType.List:
			{
				STSResult sTSResult = (STSResult)result;
				SPList list = ContextWeb.Lists[sTSResult.Title];
				webPart = CreateWebPartFromList(list, ContextWeb, ParentToolPane.InCustomToolPane);
				webPart.CatalogIconImageUrl = result.PartImageLink;
				break;
			}
			case SearchResultType.StsPart:
			{
				STSWebPartResult sTSWebPartResult = (STSWebPartResult)result;
				string fileAsString = SPWebPartManager.RootWeb.GetFileAsString(sTSWebPartResult.FileRef);
				SPWebPartManager sPWebPartManager = SPWebPartManager;
				Uri webPartPageUri = (ParentToolPane.InCustomToolPane ? new Uri(sPWebPartManager.Web.Url) : SPAlternateUrl.ContextUri);
				using (StringReader input = new StringReader(fileAsString))
				{
					XmlTextReader xmlTextReader = new XmlTextReader(input);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					WebPartImporter webPartImporter = WebPartImporter.Import(sPWebPartManager, xmlTextReader, clearConnections: true, webPartPageUri, ContextWeb);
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
		catch (SPException ex2)
		{
			throw new WebPartPageUserException(ex2.Message);
		}
		catch (UnauthorizedAccessException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			if (ex4 is SecurityException || ex4 is PolicyException)
			{
				throw;
			}
			webPart = null;
		}
		return webPart;
	}

	public static WebPart CreateWebPartFromList(SPList list, SPWeb web)
	{
		return CreateWebPartFromList(list, web, forCustomToolpane: false);
	}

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
		web.WebPartManager.RegisterWebPart(webPart, allowDuplicateControlId: false);
		return webPart;
	}

	protected override void CreateHeaderRow()
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.VerticalAlign = VerticalAlign.Bottom;
		tableCell.ColumnSpan = 2;
		LiteralControl literalControl = new LiteralControl("<table class='UserSectionTitle' style='margin-bottom:3px'><tr><td class='ms-bold' valign='bottom'>" + SPHttpUtility.HtmlEncode(Title) + "</td>");
		if (NeedFilter && SPWebPartManager.IE50UpRender)
		{
			if (Utility.IsBidiWeb())
			{
				literalControl.Text = literalControl.Text + "<td align='left' style='padding-bottom:2px'><span tabindex='0' title='" + WebPartPageResource.GetString("FilterList") + "'";
			}
			else
			{
				literalControl.Text = literalControl.Text + "<td align='right' style='padding-bottom:2px'><span tabindex='0' title='" + WebPartPageResource.GetString("FilterList") + "'";
			}
			literalControl.Text += "style='cursor:hand' ondrag='return false;' onclick='MSOTlPn_ShowListFilter();' onkeydown='if(event.keyCode == 32 || event.keyCode == 13) {this.click(); event.returnValue = false; event.cancelBubble=true;}'>";
			string text = literalControl.Text;
			literalControl.Text = text + "<img align='absbottom' alt='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("FilterList")) + "' src='" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/wpfilter.gif")) + "' width='16' height='16'/><a tabindex='-1' ondrag='return false;' href='#'>&#160;" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Filter")) + "</a></span></td>";
		}
		literalControl.Text += "</tr></table>";
		tableCell.Controls.Add(literalControl);
		tableRow.Cells.Add(tableCell);
		Rows.Add(tableRow);
		if (!NeedFilter)
		{
			return;
		}
		string valueToEncode = (Utility.IsBidiWeb() ? "<div style='text-align: left;" : "<div style='text-align: right;");
		LiteralControl literalControl2 = new LiteralControl(SPHttpUtility.NoEncode(valueToEncode));
		if (SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOGallery_FilterVisible", SPRequestParameterSource.Form) != "true" && SPWebPartManager.IE50UpRender)
		{
			literalControl2.Text += "display:none;";
		}
		literalControl2.Text += "padding-top:3px' id='WebPartListFilter'>";
		tableCell.Controls.Add(literalControl2);
		_ddl = new DropDownList();
		_ddl.AutoPostBack = true;
		_ddl.CssClass = "UserSelect";
		_ddl.Attributes["title"] = WebPartPageResource.GetString("Filter");
		LabelTagControl child = new LabelTagControl(_ddl, WebPartPageResource.GetString("Show") + " ");
		tableCell.Controls.Add(child);
		tableCell.Controls.Add(_ddl);
		if (_ddl.Items.Count == 0)
		{
			ListItem listItem = new ListItem(WebPartPageResource.GetString("AllItems"), "MSOGallery_" + WebPartPageResource.GetString("AllItems"));
			_ddl.Items.Add(listItem);
			listItem.Selected = FilterType == ResultFilterType.All;
			listItem = new ListItem(WebPartPageResource.GetString("WebParts"), "MSOGallery_" + WebPartPageResource.GetString("WebParts"));
			_ddl.Items.Add(listItem);
			listItem.Selected = FilterType == ResultFilterType.WebParts;
			listItem = new ListItem(WebPartPageResource.GetString("Lists"), "MSOGallery_" + WebPartPageResource.GetString("Lists"));
			_ddl.Items.Add(listItem);
			listItem.Selected = FilterType == ResultFilterType.Lists;
			listItem = new ListItem(WebPartPageResource.GetString("DocLibraries"), "MSOGallery_" + WebPartPageResource.GetString("DocLibraries"));
			_ddl.Items.Add(listItem);
			listItem.Selected = FilterType == ResultFilterType.DocLibs;
		}
		SPListItemCollection webPartCatalogItems = WebPartCatalogItems;
		if (webPartCatalogItems != null && webPartCatalogItems.Count > 0)
		{
			foreach (SPListItem item in webPartCatalogItems)
			{
				string text2 = (string)item.GetValue("Group");
				ArrayList arrayList = GroupsFromString(text2);
				if (arrayList == null)
				{
					continue;
				}
				foreach (string item2 in arrayList)
				{
					if (item2 != null && item2.Length > 0 && _ddl.Items.FindByValue(item2) == null)
					{
						ListItem listItem = new ListItem(Utility.FakeHTMLEllipsis(item2, 25), item2);
						_ddl.Items.Add(listItem);
						listItem.Selected = FilterType == ResultFilterType.Custom && (item2 == SPRequestParameterUtility.GetValue<string>(Page.Request, _ddl.UniqueID, SPRequestParameterSource.Form) || item2 == SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOGallery_FilterString", SPRequestParameterSource.Form));
					}
				}
			}
		}
		_ddl.SelectedIndexChanged += OnFilterChange;
		tableCell.Controls.Add(new LiteralControl("</div>"));
	}

	private void OnFilterChange(object s, EventArgs e)
	{
		base.RefreshResults = true;
		base.FirstResultIndex = 0;
	}

	private static ArrayList GroupsFromString(string group)
	{
		ArrayList arrayList = null;
		if (group != null && group.Length > 0)
		{
			arrayList = new ArrayList();
			int num = 0;
			int num2 = 0;
			while ((num2 = group.IndexOf(";#", num)) != -1)
			{
				arrayList.Add(group.Substring(num, num2 - num));
				num = num2 + 2;
			}
			arrayList.Add(group.Substring(num));
		}
		return arrayList;
	}
}
