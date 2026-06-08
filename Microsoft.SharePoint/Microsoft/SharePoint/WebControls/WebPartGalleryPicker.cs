using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002FAF RID: 12207
	[Obsolete("Functionality has been superceded by the WebPartAdder class.")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class WebPartGalleryPicker : Control
	{
		// Token: 0x0601D906 RID: 121094 RVA: 0x00A2EDD4 File Offset: 0x00A2CFD4
		public WebPartGalleryPicker(string[] groups, bool showListsAndLibraries, string zoneName)
		{
			this.groups = groups;
			this.showListsAndLibraries = showListsAndLibraries;
			this.zoneName = zoneName;
			this.suggestedWebPartInfos = new List<WebPartInfo>();
			this.allWebPartInfos = new List<WebPartInfo>();
			this.listsInfos = new List<WebPartInfo>();
			this.suggestedWebPartCheckBoxes = new List<CheckBox>();
			this.allWebPartCheckBoxes = new List<CheckBox>();
			this.listsCheckBoxes = new List<CheckBox>();
			this.numberOfWebPartsAdded = 0;
		}

		// Token: 0x1700982E RID: 38958
		// (get) Token: 0x0601D907 RID: 121095 RVA: 0x00A2EEC2 File Offset: 0x00A2D0C2
		public SPWeb ContextWeb
		{
			get
			{
				return SPControl.GetContextWeb(this.Context);
			}
		}

		// Token: 0x1700982F RID: 38959
		// (get) Token: 0x0601D908 RID: 121096 RVA: 0x00A2EECF File Offset: 0x00A2D0CF
		public SPWeb CurrentWeb
		{
			get
			{
				if (this.currentWeb == null)
				{
					this.currentWeb = SPContext.Current.Web;
				}
				return this.currentWeb;
			}
		}

		// Token: 0x0601D909 RID: 121097 RVA: 0x00A2EEF0 File Offset: 0x00A2D0F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.InitializeWebPartTable();
			if (this.groups != null && this.groups.Length > 0)
			{
				this.FindSTSWebParts(this.groups);
				this.AddWebPartsChoices(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SuggestedWebParts", new object[0]), new object[] { this.zoneName }), this.suggestedWebPartInfos, this.suggestedWebPartCheckBoxes, "SuggestedWebPartsCheckBox_", "SuggestedWebPartsTable_", string.Format(CultureInfo.InvariantCulture, SPResource.GetString("NoPartsFoundSuggested", new object[0]), new object[] { this.GetGroupNames() }));
			}
			if (this.showListsAndLibraries)
			{
				this.FindListWebParts();
				this.AddWebPartsChoices(SPResource.GetString("ListsAndLibrariesWebParts", new object[0]), this.listsInfos, this.listsCheckBoxes, "ListWebPartsCheckBox_", "ListWebPartsTable_", SPResource.GetString("NoPartsFoundListAndLibraries", new object[0]));
			}
			this.FindAllWebParts();
			this.AddAllWebPartsSection();
			this.AddWarningTableIfMaxWebPartsAdded();
			base.CreateChildControls();
		}

		// Token: 0x0601D90A RID: 121098 RVA: 0x00A2EFFC File Offset: 0x00A2D1FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(WebPartGalleryPicker), "WebPartGalleryPickerExpandOrCollapse"))
			{
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(WebPartGalleryPicker), "WebPartGalleryPickerExpandOrCollapse", this.ExpandCollapseScript);
			}
			base.OnLoad(e);
		}

		// Token: 0x0601D90B RID: 121099 RVA: 0x00A2F054 File Offset: 0x00A2D254
		private SPListItemCollection GetWebPartCatalogItems(string[] filterGroups)
		{
			SPListItemCollection splistItemCollection;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPDocumentLibrary spdocumentLibrary = null;
					if (this.CurrentWeb.IsRootWeb)
					{
						using (IEnumerator enumerator = this.CurrentWeb.Lists.GetEnumerator())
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
							goto IL_0082;
						}
					}
					spdocumentLibrary = (SPDocumentLibrary)this.CurrentWeb.Site.GetCatalog(SPListTemplateType.WebPartCatalog);
					IL_0082:
					if (spdocumentLibrary != null)
					{
						SPQuery spquery = new SPQuery();
						spquery.IncludeMandatoryColumns = true;
						spquery.ViewFields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"QuickAddGroups\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef><FieldRef Name=\"Group\"></FieldRef>";
						StringBuilder stringBuilder = new StringBuilder("<OrderBy><FieldRef Name=\"Title\"/></OrderBy>");
						if (filterGroups != null && filterGroups.Length != 0)
						{
							stringBuilder.Append("<Where>");
							stringBuilder.Append(this.GetQuery(filterGroups));
							stringBuilder.Append("</Where>");
						}
						spquery.Query = stringBuilder.ToString();
						splistItemCollection = spdocumentLibrary.GetItems(spquery);
					}
					else
					{
						splistItemCollection = null;
					}
				}
				catch (Exception)
				{
					splistItemCollection = null;
				}
			}
			return splistItemCollection;
		}

		// Token: 0x0601D90C RID: 121100 RVA: 0x00A2F190 File Offset: 0x00A2D390
		private void FindAllWebParts()
		{
			if (this.ViewState["AllWebParts"] == null)
			{
				this.FindSTSWebParts(this.allWebPartInfos, false, null);
				VirtualServerWebPartDataProvider virtualServerWebPartDataProvider = new VirtualServerWebPartDataProvider(this.CurrentWeb);
				if (virtualServerWebPartDataProvider.WebpartListForWebCulture != null)
				{
					foreach (object obj in virtualServerWebPartDataProvider.WebpartListForWebCulture.Values)
					{
						WebPartData webPartData = (WebPartData)obj;
						WebPartInfo webPartInfo = new WebPartInfo();
						webPartInfo.Description = webPartData.Description;
						webPartInfo.PartLargeImage = webPartData.PartImageLink;
						webPartInfo.Title = (string.IsNullOrEmpty(webPartData.Title) ? webPartData.FileName : webPartData.Title);
						webPartInfo.ToolTip = (string.IsNullOrEmpty(webPartData.Title) ? SPResource.GetString("NoWebPartTitleToolTip", new object[0]) : webPartData.Title);
						webPartInfo.Group = SPResource.GetString("MiscellaneousWebPartGroup", new object[0]);
						webPartInfo.Key = "virtualserverwp:" + webPartData.FilePath.Replace('\\', '/') + ";" + SPHttpUtility.UrlKeyValueEncode(webPartInfo.Title);
						webPartInfo.TypeName = webPartData.TypeName;
						this.allWebPartInfos.Add(webPartInfo);
					}
				}
				this.allWebPartInfos.Sort(new AllWebPartInfoSorter());
				this.ViewState["AllWebParts"] = this.allWebPartInfos;
				return;
			}
			this.allWebPartInfos = (List<WebPartInfo>)this.ViewState["AllWebParts"];
		}

		// Token: 0x0601D90D RID: 121101 RVA: 0x00A2F334 File Offset: 0x00A2D534
		private void FindSTSWebParts(string[] groups)
		{
			if (this.ViewState["SuggestedWebParts"] == null)
			{
				this.FindSTSWebParts(this.suggestedWebPartInfos, true, groups);
				this.ViewState["SuggestedWebParts"] = this.suggestedWebPartInfos;
				return;
			}
			this.suggestedWebPartInfos = (List<WebPartInfo>)this.ViewState["SuggestedWebParts"];
		}

		// Token: 0x0601D90E RID: 121102 RVA: 0x00A2F394 File Offset: 0x00A2D594
		private void FindSTSWebParts(List<WebPartInfo> list, bool resort, string[] groups)
		{
			if (list == null)
			{
				return;
			}
			SPListItemCollection webPartCatalogItems = this.GetWebPartCatalogItems(groups);
			try
			{
				if (webPartCatalogItems == null || webPartCatalogItems.Count < 1)
				{
					return;
				}
			}
			catch (SPException)
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < webPartCatalogItems.Count; i++)
			{
				string text = SPUtility.GetLocalizedString((string)webPartCatalogItems[i].GetValue("Title"), null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text2 = SPUtility.GetLocalizedString((string)webPartCatalogItems[i].GetValue("WebPartDescription"), null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text3 = SPUtility.GetLocalizedString((string)webPartCatalogItems[i].GetValue("Group"), null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text4 = text;
				text3 = (string.IsNullOrEmpty(text3) ? SPResource.GetString("MiscellaneousWebPartGroup", new object[0]) : text3);
				if (text == null)
				{
					text = webPartCatalogItems[i].Name;
					flag = true;
					text4 = SPResource.GetString("NoWebPartTitleToolTip", new object[0]);
				}
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				WebPartInfo webPartInfo = new WebPartInfo();
				webPartInfo.Title = text;
				webPartInfo.ToolTip = text4;
				webPartInfo.Description = text2;
				webPartInfo.PartLargeImage = this.ComputePartLargeImageUrl(webPartCatalogItems[i]);
				string text5 = (string)webPartCatalogItems[i].GetValue("EncodedAbsUrl");
				webPartInfo.Key = SPHttpUtility.UrlKeyValueEncode(text5) + ";" + SPHttpUtility.UrlKeyValueEncode(webPartInfo.Title);
				webPartInfo.Group = text3;
				int num = text5.LastIndexOf('/');
				webPartInfo.TypeName = ((num >= 0) ? text5.Substring(num + 1) : string.Empty);
				list.Add(webPartInfo);
			}
			if (resort && flag)
			{
				list.Sort(new WebPartInfoSorter());
			}
		}

		// Token: 0x0601D90F RID: 121103 RVA: 0x00A2F574 File Offset: 0x00A2D774
		private void FindListWebParts()
		{
			if (this.ViewState["ListWebParts"] == null)
			{
				SPListCollection lists = this.CurrentWeb.Lists;
				foreach (object obj in lists)
				{
					SPList splist = (SPList)obj;
					if (this.ShowList(splist))
					{
						WebPartInfo webPartInfo = new WebPartInfo();
						webPartInfo.Title = splist.Title;
						webPartInfo.ToolTip = splist.Title;
						webPartInfo.Description = splist.Description;
						webPartInfo.PartLargeImage = splist.ImageUrl;
						webPartInfo.Key = splist.ListViewWebPartKey;
						webPartInfo.TypeName = null;
						this.listsInfos.Add(webPartInfo);
					}
				}
				this.ViewState["ListWebParts"] = this.listsInfos;
				return;
			}
			this.listsInfos = (List<WebPartInfo>)this.ViewState["ListWebParts"];
		}

		// Token: 0x0601D910 RID: 121104 RVA: 0x00A2F678 File Offset: 0x00A2D878
		private string ComputePartLargeImageUrl(SPListItem item)
		{
			string text = (string)item.GetValue("WebPartPartImageLarge");
			if (text != null && (text.StartsWith("_WPR_") || text.StartsWith("_WPSRR_")))
			{
				string text2 = (string)item.GetValue("WebPartAssembly");
				string text3 = (string)item.GetValue("WebPartTypeName");
				try
				{
					TypeCacheEntry typeCacheEntry = null;
					SPWeb spweb = Utility.CurrentWeb();
					if (spweb != null)
					{
						typeCacheEntry = spweb.TypeCache.GetTypeCacheEntry(spweb, text2, text3);
					}
					if (typeCacheEntry != null && spweb != null)
					{
						if (text.StartsWith("_WPR_"))
						{
							string text4 = spweb.Url + "/" + typeCacheEntry.WebRelativeClassResourcePath;
							text = text.Replace("_WPR_", text4);
						}
						else if (text.StartsWith("_WPSRR_"))
						{
							string serverRelativeUrlFromUrl = spweb.GetServerRelativeUrlFromUrl(typeCacheEntry.WebRelativeClassResourcePath);
							text = text.Replace("_WPSRR_", serverRelativeUrlFromUrl);
						}
					}
				}
				catch
				{
				}
			}
			return text;
		}

		// Token: 0x0601D911 RID: 121105 RVA: 0x00A2F778 File Offset: 0x00A2D978
		private bool ShowList(SPList list)
		{
			return !list.Hidden && (!(list is SPDocumentLibrary) || !((SPDocumentLibrary)list).IsCatalog);
		}

		// Token: 0x0601D912 RID: 121106 RVA: 0x00A2F79C File Offset: 0x00A2D99C
		public string[] GetListOfSelectedWebParts()
		{
			ArrayList arrayList = new ArrayList();
			this.EnsureChildControls();
			if (this.groups != null && this.groups.Length > 0)
			{
				this.GetCheckBoxes(this.suggestedWebPartCheckBoxes, this.suggestedWebPartInfos, arrayList);
			}
			if (this.showListsAndLibraries)
			{
				this.GetCheckBoxes(this.listsCheckBoxes, this.listsInfos, arrayList);
			}
			this.GetCheckBoxes(this.allWebPartCheckBoxes, this.allWebPartInfos, arrayList);
			return (string[])arrayList.ToArray(typeof(string));
		}

		// Token: 0x0601D913 RID: 121107 RVA: 0x00A2F820 File Offset: 0x00A2DA20
		private string GetGroupNames()
		{
			if (this.groups == null || this.groups.Length <= 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(this.groups[0]);
			for (int i = 1; i < this.groups.Length; i++)
			{
				stringBuilder.Append(" , ");
				stringBuilder.Append(this.groups[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601D914 RID: 121108 RVA: 0x00A2F888 File Offset: 0x00A2DA88
		private void GetCheckBoxes(List<CheckBox> checkBoxes, List<WebPartInfo> infos, ArrayList webParts)
		{
			for (int i = 0; i < checkBoxes.Count; i++)
			{
				if (checkBoxes[i] == null)
				{
					return;
				}
				if (checkBoxes[i].Checked)
				{
					webParts.Add(infos[i].Key);
				}
			}
		}

		// Token: 0x0601D915 RID: 121109 RVA: 0x00A2F8D4 File Offset: 0x00A2DAD4
		private string GetQuery(string[] filterGroups)
		{
			if (filterGroups == null || filterGroups.Length <= 0)
			{
				return null;
			}
			string text = this.GetOneGroupItem(filterGroups[0]);
			for (int i = 1; i < filterGroups.Length; i++)
			{
				text = this.combineItems(text, this.GetOneGroupItem(filterGroups[i]));
			}
			return text;
		}

		// Token: 0x0601D916 RID: 121110 RVA: 0x00A2F916 File Offset: 0x00A2DB16
		private string GetOneGroupItem(string groupName)
		{
			return "<Contains><FieldRef Name=\"QuickAddGroups\"/><Value Type=\"Text\">;#" + SPHttpUtility.HtmlEncode(groupName) + ";#</Contains></Eq>";
		}

		// Token: 0x0601D917 RID: 121111 RVA: 0x00A2F930 File Offset: 0x00A2DB30
		private string combineItems(string query1, string query2)
		{
			return "<Or>" + query1 + query2 + "</Or>";
		}

		// Token: 0x0601D918 RID: 121112 RVA: 0x00A2F950 File Offset: 0x00A2DB50
		private void AddAllWebPartsSection()
		{
			if (this.numberOfWebPartsAdded <= 500)
			{
				string @string = SPResource.GetString("AllWebParts", new object[0]);
				if (this.allWebPartInfos.Count > 0)
				{
					Table table = WebPartGalleryPicker.CreateHeaderTable();
					table.ID = SPHttpUtility.HtmlEncode("AllWebPartTable__HeaderTable");
					TableRow tableRow = new TableRow();
					tableRow.Attributes.Add("height", "1px");
					tableRow.Attributes.Add("bgcolor", "f2f8ff");
					tableRow.Cells.Add(new TableCell());
					table.Rows.Add(tableRow);
					Table table2 = this.CreateGroupedSectionTable(this.allWebPartInfos, this.allWebPartCheckBoxes, "AllWebPartCheckBox_", string.Empty);
					table2.ID = SPHttpUtility.HtmlEncode("AllWebPartTable__WebPartTable");
					WebPartGalleryPicker.AddControlToCell(this.webPartTable, table);
					WebPartGalleryPicker.AddControlToCell(this.webPartTable, table2);
					WebPartGalleryPicker.AddExpandCollapseIcon(@string, table, table2, this.suggestedWebPartInfos.Count > 0);
					return;
				}
				this.AddWebPartsChoices(@string, this.allWebPartInfos, this.allWebPartCheckBoxes, "AllWebPartTable_", "AllWebPartCheckBox_", SPResource.GetString("NoPartsFoundAllWebParts", new object[0]));
			}
		}

		// Token: 0x0601D919 RID: 121113 RVA: 0x00A2FA7C File Offset: 0x00A2DC7C
		private void InitializeWebPartTable()
		{
			if (this.webPartTable == null)
			{
				this.webPartTable = new Table();
				this.webPartTable.CellPadding = 0;
				this.webPartTable.CellSpacing = 0;
				this.webPartTable.ID = "WebPartGalleryPickerMainTable";
				this.webPartTable.CssClass = "ms-descriptiontext";
				this.webPartTable.Width = new Unit(100.0, UnitType.Percentage);
				this.Controls.Add(this.webPartTable);
			}
		}

		// Token: 0x0601D91A RID: 121114 RVA: 0x00A2FB00 File Offset: 0x00A2DD00
		private void AddWebPartsChoices(string headerTitle, List<WebPartInfo> webPartsToShow, List<CheckBox> checkBoxes, string checkBoxPrefix, string tablePrefix, string noWebPartsMessage)
		{
			if (this.numberOfWebPartsAdded <= 500)
			{
				Table table = WebPartGalleryPicker.CreateHeaderTable();
				table.ID = SPHttpUtility.HtmlEncode(tablePrefix + "_HeaderTable");
				Table table2 = this.CreateSectionTable(webPartsToShow, checkBoxes, checkBoxPrefix, noWebPartsMessage);
				table2.ID = SPHttpUtility.HtmlEncode(tablePrefix + "_WebPartTable");
				WebPartGalleryPicker.AddControlToCell(this.webPartTable, table);
				WebPartGalleryPicker.AddControlToCell(this.webPartTable, table2);
				WebPartGalleryPicker.AddExpandCollapseIcon(headerTitle, table, table2, false);
			}
		}

		// Token: 0x0601D91B RID: 121115 RVA: 0x00A2FB7C File Offset: 0x00A2DD7C
		private static void AddExpandCollapseIcon(string headerTitle, Table table, Table tableToCollapse, bool isCollapsed)
		{
			string text = (isCollapsed ? "plus.gif" : "minus.gif");
			string text2 = SPUtility.ContextImagesRoot + text;
			string @string = SPResource.GetString(SPHttpUtility.HtmlEncode("ExpandCollapseAltText"), new object[0]);
			TableCell tableCell = table.Rows[0].Cells[0];
			tableCell.HorizontalAlign = (Utility.IsBidiWeb() ? HorizontalAlign.Right : HorizontalAlign.Left);
			Image image = new Image();
			image.ID = SPHttpUtility.HtmlEncode(table.ID + "_ExpandCollapseImage");
			image.ImageUrl = text2;
			image.ToolTip = @string + " " + SPHttpUtility.HtmlEncode(headerTitle);
			image.AlternateText = @string;
			tableCell.Controls.Add(image);
			string text3 = string.Format(CultureInfo.InvariantCulture, "WebPartGalleryPickerExpandOrCollapse('{0}','{1}')", new object[] { image.ClientID, tableToCollapse.ClientID });
			tableCell.Attributes.Add("onclick", text3);
			tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "&#160;", new object[0])));
			tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "&#160;", new object[0])));
			HtmlAnchor htmlAnchor = new HtmlAnchor();
			htmlAnchor.ID = SPHttpUtility.HtmlEncode(table.ID + "_ExpandCollapseLink");
			htmlAnchor.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(headerTitle)));
			htmlAnchor.Title = image.ToolTip;
			htmlAnchor.Attributes.Add("href", "javascript:WebPartGalleryPickerAnchorEvent()");
			tableCell.Controls.Add(htmlAnchor);
			tableCell.Attributes.Add("onmouseover", "this.style.cursor='hand'");
			tableCell.Attributes.Add("onmouseout", "this.style.cursor='default'");
			if (isCollapsed)
			{
				tableToCollapse.Attributes.Add("style", "display:none");
			}
		}

		// Token: 0x0601D91C RID: 121116 RVA: 0x00A2FD78 File Offset: 0x00A2DF78
		private void AddWarningTableIfMaxWebPartsAdded()
		{
			if (this.numberOfWebPartsAdded > 500)
			{
				Table table = new Table();
				table.CellPadding = 0;
				table.CellSpacing = 0;
				table.CssClass = "ms-descriptiontext";
				table.Width = new Unit(100.0, UnitType.Percentage);
				TableRow tableRow = new TableRow();
				TableCell tableCell = new TableCell();
				Image image = new Image();
				image.Height = new Unit(8.0, UnitType.Pixel);
				image.ImageUrl = SPUtility.GetImageUrlWithRevision(SPUtility.ContextImagesRoot + "blank.gif");
				tableCell.Controls.Add(image);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new TableRow();
				tableRow.Width = new Unit(100.0, UnitType.Percentage);
				tableCell = new TableCell();
				tableCell.CssClass = "ms-webpartpickeralign ms-webpartpickerwarning";
				tableCell.Width = new Unit(100.0, UnitType.Percentage);
				LiteralControl literalControl = new LiteralControl(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("MaximumNumberOfWebPartsDisplayed", new object[0]), new object[] { 500.ToString(CultureInfo.CurrentUICulture) }));
				tableCell.Controls.Add(literalControl);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				this.Controls.Add(table);
			}
		}

		// Token: 0x0601D91D RID: 121117 RVA: 0x00A2FEE8 File Offset: 0x00A2E0E8
		private static void AddControlToCell(Table table, Control ctrl)
		{
			TableRow tableRow = new TableRow();
			table.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(ctrl);
		}

		// Token: 0x0601D91E RID: 121118 RVA: 0x00A2FF28 File Offset: 0x00A2E128
		private static Table CreateHeaderTable()
		{
			Table table = new Table();
			table.CellPadding = 0;
			table.CellSpacing = 0;
			table.CssClass = "ms-descriptiontext";
			table.Width = new Unit(100.0, UnitType.Percentage);
			TableRow tableRow = new TableRow();
			tableRow.Attributes.Add("valign", "center");
			table.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-WPTitle";
			tableRow.Cells.Add(tableCell);
			table.Attributes.Add("bgcolor", "#c1dafa");
			TableRow tableRow2 = new TableRow();
			tableRow2.Attributes.Add("height", "1px");
			tableRow2.Attributes.Add("bgcolor", "83b0ec");
			tableRow2.Cells.Add(new TableCell());
			table.Rows.Add(tableRow2);
			return table;
		}

		// Token: 0x0601D91F RID: 121119 RVA: 0x00A30014 File Offset: 0x00A2E214
		private Table CreateGroupedSectionTable(List<WebPartInfo> webPartsToShow, List<CheckBox> checkBoxes, string checkBoxPrefix, string noWebPartsMessage)
		{
			Table table = this.CreateWebPartsTable();
			if (webPartsToShow == null || webPartsToShow.Count == 0)
			{
				WebPartGalleryPicker.AddNoWebPartsMessage(table, noWebPartsMessage);
			}
			else
			{
				int i = 0;
				string text = webPartsToShow[0].Group;
				List<WebPartInfo> list = new List<WebPartInfo>();
				while (i < webPartsToShow.Count)
				{
					if (webPartsToShow[i].Group.Equals(text, StringComparison.CurrentCulture))
					{
						list.Add(webPartsToShow[i++]);
					}
					else
					{
						if (this.numberOfWebPartsAdded > 500)
						{
							break;
						}
						WebPartGalleryPicker.AddHeaderRow(table, text);
						this.AddWebPartsToSectionTable(table, list, checkBoxes, checkBoxPrefix, string.Empty);
						list = new List<WebPartInfo>();
						text = webPartsToShow[i].Group;
					}
				}
				if (list.Count > 0 && this.numberOfWebPartsAdded <= 500)
				{
					WebPartGalleryPicker.AddHeaderRow(table, text);
					this.AddWebPartsToSectionTable(table, list, checkBoxes, checkBoxPrefix, string.Empty);
				}
			}
			return table;
		}

		// Token: 0x0601D920 RID: 121120 RVA: 0x00A300EC File Offset: 0x00A2E2EC
		private void AddWebPartsToSectionTable(Table sectionTable, List<WebPartInfo> webPartsToShow, List<CheckBox> checkBoxes, string checkBoxPrefix, string noWebPartsMessage)
		{
			if (webPartsToShow == null || webPartsToShow.Count == 0)
			{
				WebPartGalleryPicker.AddNoWebPartsMessage(sectionTable, noWebPartsMessage);
				return;
			}
			for (int i = 0; i < webPartsToShow.Count; i++)
			{
				this.numberOfWebPartsAdded++;
				if (this.numberOfWebPartsAdded > 500)
				{
					return;
				}
				TableRow tableRow = new TableRow();
				if (i == 0)
				{
					tableRow.Attributes.Add("style", "padding-top:8px");
				}
				tableRow.Width = new Unit(100.0, UnitType.Percentage);
				WebPartGalleryPicker.AddBlankCell(tableRow, 10);
				WebPartGalleryPicker.AddBlankCell(tableRow, 10);
				TableCell tableCell = new TableCell();
				tableCell.Width = new Unit(15.0, UnitType.Pixel);
				CheckBox checkBox = new CheckBox();
				string text = (string.IsNullOrEmpty(webPartsToShow[i].TypeName) ? checkBoxes.Count.ToString(CultureInfo.InvariantCulture) : (checkBoxes.Count.ToString(CultureInfo.InvariantCulture) + "_" + webPartsToShow[i].TypeName));
				checkBox.ID = checkBoxPrefix + text;
				checkBox.InputAttributes.Add("title", webPartsToShow[i].Title);
				checkBox.LabelAttributes.Add("title", webPartsToShow[i].Title);
				checkBoxes.Add(checkBox);
				tableCell.Controls.Add(checkBox);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Width = new Unit(20.0, UnitType.Pixel);
				Image image = new Image();
				if (string.IsNullOrEmpty(webPartsToShow[i].PartLargeImage))
				{
					image.ImageUrl = Utility.MakeLayoutsRootServerRelative("images/webpart.gif");
				}
				else
				{
					image.ImageUrl = webPartsToShow[i].PartLargeImage;
				}
				image.Width = new Unit(20.0, UnitType.Pixel);
				image.Height = new Unit(20.0, UnitType.Pixel);
				image.ToolTip = webPartsToShow[i].ToolTip;
				image.AlternateText = WebPartPageResource.GetString("WebPartIcon");
				tableCell.Controls.Add(image);
				tableCell.Attributes.Add("style", "padding-left:6px;padding-right:6px");
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(webPartsToShow[i].Title)));
				tableCell.CssClass = "ms-bold ms-webpartpickerpagetext";
				tableCell.HorizontalAlign = (Utility.IsBidiWeb() ? HorizontalAlign.Right : HorizontalAlign.Left);
				tableCell.Width = new Unit(100.0, UnitType.Percentage);
				tableRow.Cells.Add(tableCell);
				sectionTable.Rows.Add(tableRow);
				tableRow = new TableRow();
				WebPartGalleryPicker.AddBlankCell(tableRow, 10);
				WebPartGalleryPicker.AddBlankCell(tableRow, 10);
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.CssClass = "ms-webpartpickerpagetext";
				tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(webPartsToShow[i].Description)));
				tableCell.HorizontalAlign = (Utility.IsBidiWeb() ? HorizontalAlign.Right : HorizontalAlign.Left);
				tableCell.VerticalAlign = VerticalAlign.Top;
				tableCell.Attributes.Add("style", "padding-bottom:12px");
				tableRow.Cells.Add(tableCell);
				sectionTable.Rows.Add(tableRow);
			}
		}

		// Token: 0x0601D921 RID: 121121 RVA: 0x00A30464 File Offset: 0x00A2E664
		private static void AddNoWebPartsMessage(Table sectionTable, string message)
		{
			TableRow tableRow = new TableRow();
			tableRow.Attributes.Add("valign", "center");
			WebPartGalleryPicker.AddBlankCell(tableRow, 10);
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-WPTitle";
			tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(message)));
			tableCell.HorizontalAlign = (Utility.IsBidiWeb() ? HorizontalAlign.Right : HorizontalAlign.Left);
			tableCell.ColumnSpan = 4;
			tableCell.Attributes.Add("style", "padding-left:16px");
			tableCell.Attributes.Add("bgcolor", "f2f8ff");
			tableRow.Cells.Add(tableCell);
			sectionTable.Rows.Add(tableRow);
		}

		// Token: 0x0601D922 RID: 121122 RVA: 0x00A30518 File Offset: 0x00A2E718
		private static void AddBlankCell(TableRow row, int width)
		{
			TableCell tableCell = new TableCell();
			tableCell.Text = string.Format(CultureInfo.InvariantCulture, "&#160;", new object[0]);
			tableCell.Attributes.Add("style", "padding-right:" + width + "px");
			row.Cells.Add(tableCell);
		}

		// Token: 0x0601D923 RID: 121123 RVA: 0x00A30578 File Offset: 0x00A2E778
		private static void AddHeaderRow(Table sectionTable, string message)
		{
			TableRow tableRow = new TableRow();
			tableRow.Attributes.Add("valign", "center");
			WebPartGalleryPicker.AddBlankCell(tableRow, 10);
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-WPTitle";
			tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(message)));
			tableCell.HorizontalAlign = (Utility.IsBidiWeb() ? HorizontalAlign.Right : HorizontalAlign.Left);
			tableCell.ColumnSpan = 4;
			tableCell.Attributes.Add("style", "padding-left:16px");
			tableCell.Attributes.Add("bgcolor", "d6e8ff");
			tableRow.Cells.Add(tableCell);
			sectionTable.Rows.Add(tableRow);
		}

		// Token: 0x0601D924 RID: 121124 RVA: 0x00A3062C File Offset: 0x00A2E82C
		private Table CreateSectionTable(List<WebPartInfo> webPartsToShow, List<CheckBox> checkBoxes, string checkBoxPrefix, string noWebPartsMessage)
		{
			Table table = this.CreateWebPartsTable();
			this.AddWebPartsToSectionTable(table, webPartsToShow, checkBoxes, checkBoxPrefix, noWebPartsMessage);
			return table;
		}

		// Token: 0x0601D925 RID: 121125 RVA: 0x00A30650 File Offset: 0x00A2E850
		private Table CreateWebPartsTable()
		{
			Table table = new Table();
			table.CellPadding = 0;
			table.CellSpacing = 0;
			table.Attributes.Add("bgcolor", "f2f8ff");
			table.CssClass = "ms-descriptiontext";
			table.Width = new Unit(100.0, UnitType.Percentage);
			return table;
		}

		// Token: 0x0601D926 RID: 121126 RVA: 0x00A306A8 File Offset: 0x00A2E8A8
		public static string RemoveExtension(string filename)
		{
			if (string.IsNullOrEmpty(filename))
			{
				return filename;
			}
			string text = filename;
			int num = filename.LastIndexOf('.');
			if (num != -1)
			{
				text = filename.Substring(0, num);
			}
			return text;
		}

		// Token: 0x04018BB5 RID: 101301
		private const string StrPageLibViewFields = "<FieldRef Name=\"Title\"></FieldRef><FieldRef Name=\"WebPartDescription\"></FieldRef><FieldRef Name=\"WebPartPartImageLarge\"></FieldRef><FieldRef Name=\"WebPartAssembly\"></FieldRef><FieldRef Name=\"WebPartTypeName\"></FieldRef><FieldRef Name=\"QuickAddGroups\"></FieldRef><FieldRef Name=\"EncodedAbsUrl\"></FieldRef><FieldRef Name=\"Group\"></FieldRef>";

		// Token: 0x04018BB6 RID: 101302
		private const string WebPartGroupColumnName = "QuickAddGroups";

		// Token: 0x04018BB7 RID: 101303
		private const string WebPartGroupNameSeperator = ";#";

		// Token: 0x04018BB8 RID: 101304
		private const int MaxNumberOfWebParts = 500;

		// Token: 0x04018BB9 RID: 101305
		private const string SuggestedWebPartsViewStateKey = "SuggestedWebParts";

		// Token: 0x04018BBA RID: 101306
		private const string ListWebPartsViewStateKey = "ListWebParts";

		// Token: 0x04018BBB RID: 101307
		private const string AllWebPartsViewStateKey = "AllWebParts";

		// Token: 0x04018BBC RID: 101308
		private const string SuggestedWebPartsCheckBoxPrefix = "SuggestedWebPartsCheckBox_";

		// Token: 0x04018BBD RID: 101309
		private const string ListWebPartsCheckBoxPrefix = "ListWebPartsCheckBox_";

		// Token: 0x04018BBE RID: 101310
		private const string AllWebPartsCheckBoxPrefix = "AllWebPartCheckBox_";

		// Token: 0x04018BBF RID: 101311
		private const string SuggestedWebPartsTablePrefix = "SuggestedWebPartsTable_";

		// Token: 0x04018BC0 RID: 101312
		private const string ListWebPartsTablePrefix = "ListWebPartsTable_";

		// Token: 0x04018BC1 RID: 101313
		private const string AllWebPartsTablePrefix = "AllWebPartTable_";

		// Token: 0x04018BC2 RID: 101314
		private const string HeaderTableSuffix = "_HeaderTable";

		// Token: 0x04018BC3 RID: 101315
		private const string WebPartTableSuffix = "_WebPartTable";

		// Token: 0x04018BC4 RID: 101316
		private const string ExpandCollapseImageSuffix = "_ExpandCollapseImage";

		// Token: 0x04018BC5 RID: 101317
		private const string ExpandCollapseLinkSuffix = "_ExpandCollapseLink";

		// Token: 0x04018BC6 RID: 101318
		private Table webPartTable;

		// Token: 0x04018BC7 RID: 101319
		private string[] groups;

		// Token: 0x04018BC8 RID: 101320
		private bool showListsAndLibraries;

		// Token: 0x04018BC9 RID: 101321
		private List<CheckBox> suggestedWebPartCheckBoxes = new List<CheckBox>();

		// Token: 0x04018BCA RID: 101322
		private List<CheckBox> listsCheckBoxes = new List<CheckBox>();

		// Token: 0x04018BCB RID: 101323
		private List<CheckBox> allWebPartCheckBoxes = new List<CheckBox>();

		// Token: 0x04018BCC RID: 101324
		private List<WebPartInfo> suggestedWebPartInfos = new List<WebPartInfo>();

		// Token: 0x04018BCD RID: 101325
		private List<WebPartInfo> listsInfos = new List<WebPartInfo>();

		// Token: 0x04018BCE RID: 101326
		private List<WebPartInfo> allWebPartInfos = new List<WebPartInfo>();

		// Token: 0x04018BCF RID: 101327
		private string zoneName;

		// Token: 0x04018BD0 RID: 101328
		private int numberOfWebPartsAdded;

		// Token: 0x04018BD1 RID: 101329
		private string ExpandCollapseScript = string.Concat(new string[]
		{
			"\r\nfunction WebPartGalleryPickerExpandOrCollapse(imageId,tableId)\r\n{\r\n   var table = document.getElementById(tableId);\r\n   var image = document.getElementById(imageId);\r\n   var divId = 'WebpartPickerMainDiv';\r\n   if ((table != null)&&(image != null))\r\n   {        \r\n        if (table.style.display != 'none')\r\n        {\r\n            table.style.display = 'none';\r\n            image.src = '",
			SPUtility.ContextImagesRoot,
			"plus.gif';\r\n        }\r\n        else\r\n        {\r\n            table.style.display = '';\r\n            image.src = '",
			SPUtility.ContextImagesRoot,
			"minus.gif';\r\n            image.scrollIntoView();\r\n        }        \r\n   }\r\n}\r\n\r\nfunction WebPartGalleryPickerAnchorEvent()\r\n{\r\n}\r\n"
		});

		// Token: 0x04018BD2 RID: 101330
		private SPWeb currentWeb;
	}
}
