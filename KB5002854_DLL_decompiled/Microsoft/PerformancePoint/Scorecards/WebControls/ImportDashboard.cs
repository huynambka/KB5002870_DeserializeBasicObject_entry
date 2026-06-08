using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.ServerCommon.Extensions.Client;
using Microsoft.PerformancePoint.Scorecards.Store;
using Microsoft.PerformancePoint.Scorecards.Store.Migration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[CLSCompliant(false)]
public class ImportDashboard : LayoutsPageBase
{
	private class DestinationList
	{
		public string Url { get; private set; }

		public SPContentTypeCollection ContentTypes { get; private set; }

		public DestinationList(string url, SPContentTypeCollection contentTypes)
		{
			Url = url;
			ContentTypes = contentTypes;
		}
	}

	[DataContract]
	private class DatasourceMappingChoice
	{
		[DataMember]
		public string Name { get; set; }

		[DataMember]
		public string Url { get; set; }

		public DatasourceMappingChoice(string name, string url)
		{
			Name = name;
			Url = url;
		}
	}

	private const string ImportItemsViewStateKey = "ContentImportItems";

	private const string DestListIdsScriptKey = "DestinationListIds";

	private const string DatasourceChoicesScriptKey = "DatasourceChoices";

	private const string DatasourceChoicesDropdownSuffix = "_DSChoices";

	private const string DatasourceChoiceValueFieldSuffix = "_SelectedDS";

	private Uri _siteUri;

	private readonly List<DestinationList> _allListsInDestinationWeb = new List<DestinationList>();

	private readonly Dictionary<string, List<DatasourceMappingChoice>> _datastoresInDestinationLists = new Dictionary<string, List<DatasourceMappingChoice>>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, List<ContentMigrationItem>> _sourceListsToItems = new Dictionary<string, List<ContentMigrationItem>>(StringComparer.OrdinalIgnoreCase);

	private List<ContentMigrationItem> _sourceMigrationItems;

	private string _arrowUrl;

	private readonly List<SPContentTypeId> _targetListSupportedContentTypes = new List<SPContentTypeId>
	{
		SPBuiltInContentTypeId.WebPartPage,
		new SPContentTypeId("0x0101004C06BE72B56941358D9BD0B31603EC4D01"),
		new SPContentTypeId("0x01002DDC53CB1D5F4520BE0568558051291F")
	};

	private readonly List<int> _targetListSupportedTemplates = new List<int> { 101, 110 };

	protected HtmlGenericControl ImportSelectContentPanel;

	protected TextBox ImportPackageUrl;

	protected HtmlButton ImportBrowseButton;

	protected AssetUrlSelector ImportPackageUrlSelector;

	protected Button SelectContentNext;

	protected HtmlGenericControl AnalyzingContentPanel;

	protected HtmlGenericControl MappingPanel;

	protected HtmlGenericControl ImportContentItemCount;

	protected HtmlTableRow MasterPageSelectRow;

	protected DropDownList MasterPageSelect;

	protected Table MappingTable;

	protected Button ImportContentButton;

	protected Dictionary<string, DropDownList> SrcListUrlToDestUrl = new Dictionary<string, DropDownList>();

	protected Dictionary<string, HiddenField> SrcDsUrlToDestDsUrl = new Dictionary<string, HiddenField>();

	protected HtmlGenericControl ImportingContentPanel;

	protected HtmlGenericControl ImportResultsPanel;

	protected HtmlGenericControl ImportSuccessItems;

	protected HtmlGenericControl ImportFailedItems;

	protected HtmlGenericControl ImportErrorMessage;

	protected override void CreateChildControls()
	{
		_siteUri = new Uri(SPContext.Current.Site.Url);
		_arrowUrl = (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? "/_layouts/15/PPSWebParts/GreenArrowRTL.png" : "/_layouts/15/PPSWebParts/GreenArrowLTR.png");
		LoadTargetSiteListsAndDatastores();
		LoadContentMigrationItems();
		LoadDestinationMasterPages();
		ImportPackageUrlSelector.DefaultOpenLocationUrl = _siteUri.ToString();
		ImportPackageUrlSelector.DefaultToLastUsedLocation = false;
		ImportPackageUrlSelector.OverrideDialogDescription = WebControlsResources.GetString("Migrate.ImportBrowseDialogTitle");
		ImportPackageUrlSelector.OverrideDialogTitle = WebControlsResources.GetString("Migrate.ImportBrowseDialogDescription");
		ImportPackageUrlSelector.AllowExternalUrls = false;
		ImportPackageUrlSelector.AutoPostBack = false;
		ImportPackageUrlSelector.AssetPickerButtonVisible = false;
		ImportPackageUrlSelector.AssetUrlTextBoxVisible = false;
		ImportPackageUrlSelector.IsUrlRequired = false;
		ImportPackageUrlSelector.ValidateUrl = false;
		ImportPackageUrlSelector.ClientCallback = "OnImportItemSelected";
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
	}

	private void LoadContentMigrationItems()
	{
		if (((Control)(object)this).ViewState["ContentImportItems"] != null)
		{
			string text = ((Control)(object)this).ViewState["ContentImportItems"].ToString();
			_sourceMigrationItems = JsonExtensions.FromJson<List<ContentMigrationItem>>(text);
		}
		if (_sourceMigrationItems == null)
		{
			return;
		}
		_sourceListsToItems.Clear();
		IEnumerable<ContentMigrationItem> source = _sourceMigrationItems.Where((ContentMigrationItem item) => (int)item.ItemType == 9);
		Dictionary<string, string> dictionary = source.ToDictionary((ContentMigrationItem folderItem) => folderItem.RelativeUrl, (ContentMigrationItem folderItem) => folderItem.ItemPath);
		foreach (ContentMigrationItem sourceMigrationItem in _sourceMigrationItems)
		{
			string key = sourceMigrationItem.ItemPath;
			while (dictionary.ContainsKey(key))
			{
				key = dictionary[key];
			}
			if (!_sourceListsToItems.ContainsKey(key))
			{
				_sourceListsToItems.Add(key, new List<ContentMigrationItem>());
			}
			_sourceListsToItems[key].Add(sourceMigrationItem);
		}
	}

	private static bool IsContentTypeSupportedInList(SPContentTypeId baseTypeId, SPContentTypeCollection listTypes)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		foreach (SPContentType item in (SPBaseCollection)listTypes)
		{
			SPContentType val = item;
			if (!(val.Id == baseTypeId))
			{
				SPContentTypeId id = val.Id;
				if (!((SPContentTypeId)(ref id)).IsChildOf(baseTypeId))
				{
					continue;
				}
			}
			return true;
		}
		return false;
	}

	private void LoadTargetSiteListsAndDatastores()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected I4, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		_datastoresInDestinationLists.Clear();
		_allListsInDestinationWeb.Clear();
		SPContentTypeId baseTypeId = default(SPContentTypeId);
		((SPContentTypeId)(ref baseTypeId))._002Ector("0x0101004C06BE72B56941358D9BD0B31603EC4D01");
		foreach (SPList item in (SPBaseCollection)SPContext.Current.Web.Lists)
		{
			SPList val = item;
			if (val.RootFolder == null)
			{
				continue;
			}
			int listBaseTemplate = (int)val.BaseTemplate;
			SPContentTypeCollection listTypes = val.ContentTypes;
			if (_targetListSupportedTemplates.Any((int supportedType) => supportedType == listBaseTemplate))
			{
				_allListsInDestinationWeb.Add(new DestinationList(val.RootFolder.ServerRelativeUrl, listTypes));
			}
			else
			{
				if (!_targetListSupportedContentTypes.Any((SPContentTypeId supportedType) => IsContentTypeSupportedInList(supportedType, listTypes)))
				{
					continue;
				}
				_allListsInDestinationWeb.Add(new DestinationList(val.RootFolder.ServerRelativeUrl, listTypes));
				if (IsContentTypeSupportedInList(baseTypeId, listTypes))
				{
					IEnumerable<FirstClassElement> source = from FirstClassElement element in (IEnumerable)SPDataStore.GlobalDataStore.GetListItems(val.RootFolder.ServerRelativeUrl)
						where (int)element.ContentType == 512
						select element;
					List<DatasourceMappingChoice> list = source.Select((FirstClassElement dsElement) => new DatasourceMappingChoice(((Element)dsElement).Name.Text, dsElement.Location.ItemUrl)).ToList();
					list.Sort((DatasourceMappingChoice dsMap1, DatasourceMappingChoice dsMap2) => string.Compare(dsMap1.Name, dsMap2.Name, StringComparison.CurrentCulture));
					if (list.Count > 0)
					{
						_datastoresInDestinationLists.Add(val.RootFolder.ServerRelativeUrl, list);
					}
				}
			}
		}
		_allListsInDestinationWeb.Sort((DestinationList destinationList, DestinationList destinationList2) => string.Compare(destinationList.Url, destinationList2.Url, StringComparison.CurrentCulture));
	}

	private static bool IsCompatibleUiVersion(string uiVersionField)
	{
		if (string.IsNullOrEmpty(uiVersionField))
		{
			return false;
		}
		char[] separator = new char[1] { ',' };
		string[] array = uiVersionField.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string s in array2)
		{
			if (int.TryParse(s, out var result) && Constants.V15Version <= result)
			{
				return true;
			}
		}
		return false;
	}

	private void LoadDestinationMasterPages()
	{
		MasterPageSelect.Items.Clear();
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		IEnumerable<SPList> enumerable = from SPList spList in (IEnumerable)SPContext.Current.Web.Lists
			where (int)spList.BaseTemplate == 116
			select spList;
		foreach (SPList item in enumerable)
		{
			IEnumerable<SPListItem> enumerable2 = from SPListItem spListItem in (IEnumerable)item.Items
				where ((SPItem)spListItem).Fields.ContainsField("File_x0020_Type") && ((SPItem)spListItem)["File_x0020_Type"] != null && ((SPItem)spListItem)["File_x0020_Type"].ToString() == "master" && !string.IsNullOrEmpty(spListItem.DisplayName) && ((SPItem)spListItem).Fields.ContainsField("UIVersion")
				select spListItem;
			foreach (SPListItem item2 in enumerable2)
			{
				object obj = ((SPItem)item2)["UIVersion"];
				if (obj != null && IsCompatibleUiVersion(obj.ToString()))
				{
					list.Add(new Tuple<string, string>(item2.DisplayName, item2.File.ServerRelativeUrl));
				}
			}
		}
		string defaultMasterPageUrl = ContentImporter.DefaultMasterPageUrl;
		list.Add(new Tuple<string, string>(ContentImporter.DefaultMasterPageDisplayName, defaultMasterPageUrl));
		list.Sort((Tuple<string, string> x, Tuple<string, string> y) => string.Compare(x.Item1, y.Item1, StringComparison.CurrentCulture));
		foreach (Tuple<string, string> item3 in list)
		{
			MasterPageSelect.Items.Add(new ListItem
			{
				Text = item3.Item1,
				Value = item3.Item2
			});
			if (string.Equals(defaultMasterPageUrl, item3.Item2, StringComparison.OrdinalIgnoreCase))
			{
				MasterPageSelect.SelectedIndex = MasterPageSelect.Items.Count - 1;
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		EnableDisableMasterPageRow();
		BuildMappingTable();
		if (!((Page)this).IsPostBack)
		{
			((Page)this).SetFocus((Control)ImportPackageUrl);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ImportBrowseButton.Attributes.Add("onClick", ImportPackageUrlSelector.GetClientLaunchPickerReference());
	}

	private static void ShowHideControl(HtmlControl control, bool show)
	{
		if (show)
		{
			control.Style.Remove("display");
		}
		else
		{
			control.Style.Add("display", "none");
		}
	}

	protected void OnClickAnalyze(object sender, EventArgs e)
	{
		//IL_00c6: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (string.IsNullOrEmpty(ImportPackageUrl.Text))
		{
			return;
		}
		try
		{
			ContentImporter val = new ContentImporter(_siteUri);
			_sourceMigrationItems = val.AnalyzeContentPackage(ImportPackageUrl.Text);
			LoadContentMigrationItems();
			((Control)(object)this).ViewState.Add("ContentImportItems", JsonExtensions.ToJson((object)_sourceMigrationItems));
			IEnumerable<ContentMigrationItem> source = _sourceMigrationItems.Where((ContentMigrationItem contentItem) => (int)contentItem.ItemType != 9);
			ImportContentItemCount.InnerText = source.Count().ToString(CultureInfo.CurrentCulture);
			EnableDisableMasterPageRow();
			BuildMappingTable();
			ShowHideControl(ImportSelectContentPanel, show: false);
			ShowHideControl(MappingPanel, show: true);
		}
		catch (BpmException ex)
		{
			BpmException ex2 = ex;
			ShowImportResults(0, 1, ((Exception)(object)ex2).Message);
		}
	}

	private void EnableDisableMasterPageRow()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		ShowHideControl(MasterPageSelectRow, show: false);
		if (_sourceMigrationItems == null || _sourceMigrationItems.Count == 0)
		{
			return;
		}
		foreach (ContentMigrationItem sourceMigrationItem in _sourceMigrationItems)
		{
			if ((int)sourceMigrationItem.ItemType == 7)
			{
				ShowHideControl(MasterPageSelectRow, show: true);
			}
		}
	}

	private void BuildMappingTable()
	{
		if (_sourceMigrationItems == null || _sourceMigrationItems.Count == 0)
		{
			return;
		}
		TableRow tableRow = new TableRow();
		tableRow.Cells.Add(new TableCell
		{
			Text = WebControlsResources.GetString("Migrate.MappingSourceLocationHeader")
		});
		tableRow.Cells.Add(new TableCell());
		tableRow.Cells.Add(new TableCell
		{
			Text = WebControlsResources.GetString("Migrate.MappingDestinationLocationHeader")
		});
		MappingTable.Rows.Add(tableRow);
		bool shadedRow = true;
		foreach (string key in _sourceListsToItems.Keys)
		{
			if (!IsImportPathDatasourceLibrary(key))
			{
				AddListRowToTable(_sourceListsToItems[key][0].ItemPath, shadedRow);
				shadedRow = !shadedRow;
			}
		}
		foreach (string key2 in _sourceListsToItems.Keys)
		{
			if (IsImportPathDatasourceLibrary(key2))
			{
				AddListRowToTable(_sourceListsToItems[key2][0].ItemPath, shadedRow);
				shadedRow = !shadedRow;
				AddDatastoreMappingToTable(key2, ref shadedRow);
			}
		}
		if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)(object)this, "DestinationListIds"))
		{
			List<string> list = SrcListUrlToDestUrl.Values.Select((DropDownList destList) => destList.ClientID).ToList();
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "DestinationListIds", string.Format(CultureInfo.InvariantCulture, "var ppsDestListIds = {0};", new object[1] { JsonExtensions.ToJson((object)list) }));
		}
		if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)(object)this, "DatasourceChoices"))
		{
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "DatasourceChoices", string.Format(CultureInfo.InvariantCulture, "var ppsDatasourceChoices = {0};", new object[1] { JsonExtensions.ToJson((object)_datastoresInDestinationLists) }));
		}
		EnableImportButton();
	}

	private bool IsImportPathDatasourceLibrary(string importItemPath)
	{
		if (_sourceListsToItems.ContainsKey(importItemPath))
		{
			foreach (ContentMigrationItem item in _sourceListsToItems[importItemPath])
			{
				if (item.IsDatasourceItem)
				{
					return true;
				}
			}
		}
		return false;
	}

	private string GetListImage(string importItemPath)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		if (_sourceListsToItems.ContainsKey(importItemPath))
		{
			List<ContentMigrationItem> list = _sourceListsToItems[importItemPath];
			if (list.Count > 0)
			{
				ContentItemType itemType = list[0].ItemType;
				switch ((int)itemType)
				{
				case 5:
					return "/_layouts/images/iBICenterDataConnectionsLib.png";
				case 7:
					return "/_layouts/images/itdl.png";
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 6:
					return "/_layouts/images/ippscontentlist.png";
				}
			}
		}
		return "/_layouts/images/itgen.gif";
	}

	private void AddListRowToTable(string importItemPath, bool shadedRow)
	{
		TableRow tableRow = new TableRow();
		tableRow.CssClass = (shadedRow ? "ms-bimigrate-listrow ms-bimigrate-shadedrow" : "ms-bimigrate-listrow");
		TableRow tableRow2 = tableRow;
		TableCell tableCell = new TableCell();
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Src = GetListImage(importItemPath);
		HtmlImage child = htmlImage;
		tableCell.Controls.Add(child);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
		htmlGenericControl.InnerText = importItemPath;
		HtmlGenericControl child2 = htmlGenericControl;
		tableCell.Controls.Add(child2);
		tableRow2.Cells.Add(tableCell);
		TableCell tableCell2 = new TableCell();
		tableCell2.Controls.Add(new HtmlImage
		{
			Src = _arrowUrl
		});
		tableRow2.Cells.Add(tableCell2);
		TableCell tableCell3 = new TableCell();
		DropDownList dropDownList = new DropDownList();
		dropDownList.Items.Add(WebControlsResources.GetString("Migration.MappingSelectDestinationList"));
		foreach (DestinationList item2 in _allListsInDestinationWeb)
		{
			if (DestinationListSupportsItems(item2, _sourceListsToItems[importItemPath]))
			{
				ListItem item = new ListItem(item2.Url);
				dropDownList.Items.Add(item);
				if (string.Equals(item2.Url, importItemPath, StringComparison.OrdinalIgnoreCase))
				{
					dropDownList.SelectedIndex = dropDownList.Items.Count - 1;
				}
			}
		}
		dropDownList.Attributes.Add("onchange", "OnDestinationSelected(this);");
		tableCell3.Controls.Add(dropDownList);
		SrcListUrlToDestUrl.Add(importItemPath, dropDownList);
		tableRow2.Cells.Add(tableCell3);
		MappingTable.Rows.Add(tableRow2);
	}

	private static bool DestinationListSupportsItems(DestinationList destList, IEnumerable<ContentMigrationItem> contentItems)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		HashSet<SPContentTypeId> hashSet = new HashSet<SPContentTypeId>();
		foreach (ContentMigrationItem contentItem in contentItems)
		{
			if (!hashSet.Contains(contentItem.ContentTypeId))
			{
				hashSet.Add(contentItem.ContentTypeId);
			}
		}
		foreach (SPContentTypeId item in hashSet)
		{
			if (!IsContentTypeSupportedInList(item, destList.ContentTypes))
			{
				return false;
			}
		}
		return true;
	}

	private void AddDatastoreMappingToTable(string sourceDsPath, ref bool shadedRow)
	{
		List<ContentMigrationItem> list = _sourceListsToItems[sourceDsPath];
		Dictionary<string, ContentMigrationItem> dictionary = new Dictionary<string, ContentMigrationItem>();
		foreach (ContentMigrationItem item2 in list)
		{
			if (dictionary.ContainsKey(item2.RelativeUrl))
			{
				continue;
			}
			dictionary.Add(item2.RelativeUrl, item2);
			TableRow tableRow = new TableRow();
			tableRow.CssClass = (shadedRow ? "ms-bimigrate-datastorerow ms-bimigrate-shadedrow" : "ms-bimigrate-datastorerow");
			TableRow tableRow2 = tableRow;
			TableCell tableCell = new TableCell();
			HtmlImage htmlImage = new HtmlImage();
			htmlImage.Src = "/_layouts/images/fcodatasource.png";
			HtmlImage child = htmlImage;
			tableCell.Controls.Add(child);
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
			htmlGenericControl.InnerText = item2.ItemName;
			HtmlGenericControl child2 = htmlGenericControl;
			tableCell.Controls.Add(child2);
			tableRow2.Cells.Add(tableCell);
			TableCell tableCell2 = new TableCell();
			tableCell2.Controls.Add(new HtmlImage
			{
				Src = _arrowUrl
			});
			tableRow2.Cells.Add(tableCell2);
			TableCell tableCell3 = new TableCell();
			HtmlSelect htmlSelect = new HtmlSelect();
			htmlSelect.ID = SrcListUrlToDestUrl[sourceDsPath].ClientID + "_DSChoices" + dictionary.Count;
			htmlSelect.ClientIDMode = ClientIDMode.Static;
			HtmlSelect htmlSelect2 = htmlSelect;
			htmlSelect2.Items.Add(WebControlsResources.GetString("Migration.MappingDatastoreNoChange"));
			if (_datastoresInDestinationLists.ContainsKey(sourceDsPath))
			{
				foreach (DatasourceMappingChoice item3 in _datastoresInDestinationLists[sourceDsPath])
				{
					ListItem item = new ListItem(item3.Name, item3.Url);
					htmlSelect2.Items.Add(item);
				}
			}
			htmlSelect2.Attributes.Add("onchange", "OnDatasourceSelected(this);");
			tableCell3.Controls.Add(htmlSelect2);
			HiddenField hiddenField = new HiddenField();
			hiddenField.ClientIDMode = ClientIDMode.Static;
			hiddenField.ID = htmlSelect2.ClientID + "_SelectedDS";
			HiddenField hiddenField2 = hiddenField;
			SrcDsUrlToDestDsUrl.Add(item2.RelativeUrl, hiddenField2);
			tableCell3.Controls.Add(hiddenField2);
			tableRow2.Cells.Add(tableCell3);
			MappingTable.Rows.Add(tableRow2);
			shadedRow = !shadedRow;
		}
	}

	private void EnableImportButton()
	{
		if (!SrcListUrlToDestUrl.Values.Any((DropDownList destList) => destList.SelectedIndex == 0))
		{
			ImportContentButton.Attributes.Remove("disabled");
			ImportContentButton.Enabled = true;
		}
	}

	protected void OnClickImport(object sender, EventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0076: Expected O, but got Unknown
		ContentImporter val = new ContentImporter(_siteUri);
		string text = ImportPackageUrl.Text;
		string text2 = ((MasterPageSelect.Items.Count == 0) ? null : MasterPageSelect.SelectedValue);
		int successCount = 0;
		int failedCount = 1;
		string errMessage = string.Empty;
		try
		{
			SQMRecorder.RecordImportOperationType((MigrationInterfaceType)0);
			ImportResults val2 = val.ImportContent(text, GetListMapInfo(), GetDatastoreMapInfo(), text2);
			successCount = val2.SuccessCount;
			failedCount = val2.FailedCount;
		}
		catch (BpmException ex)
		{
			BpmException ex2 = ex;
			errMessage = ((Exception)(object)ex2).Message;
		}
		ShowImportResults(successCount, failedCount, errMessage);
	}

	private void ShowImportResults(int successCount, int failedCount, string errMessage)
	{
		ImportSuccessItems.InnerHtml = "<img src=\"/_layouts/15/PPSWebParts/GreenCheck16.png\"/>" + string.Format(CultureInfo.CurrentCulture, WebControlsResources.GetString("Migration.ImportSuccessItems"), new object[1] { successCount });
		ImportFailedItems.InnerHtml = "<img src=\"/_layouts/15/PPSWebParts/RedX16.png\"/>" + string.Format(CultureInfo.CurrentCulture, WebControlsResources.GetString("Migration.ImportFailedItems"), new object[1] { failedCount });
		if (failedCount == 0)
		{
			ShowHideControl(ImportFailedItems, show: false);
		}
		else
		{
			ImportErrorMessage.InnerText = errMessage;
		}
		ShowHideControl(ImportSelectContentPanel, show: false);
		ShowHideControl(MappingPanel, show: false);
		ShowHideControl(ImportingContentPanel, show: false);
		ShowHideControl(ImportResultsPanel, show: true);
	}

	private Dictionary<string, string> GetListMapInfo()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string key in SrcListUrlToDestUrl.Keys)
		{
			DropDownList dropDownList = SrcListUrlToDestUrl[key];
			foreach (ContentMigrationItem item in _sourceListsToItems[key])
			{
				if (!dictionary.ContainsKey(item.ItemPath))
				{
					dictionary.Add(item.ItemPath, dropDownList.SelectedItem.Text);
				}
			}
		}
		return dictionary;
	}

	private Dictionary<string, string> GetDatastoreMapInfo()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string key in SrcDsUrlToDestDsUrl.Keys)
		{
			HiddenField hiddenField = SrcDsUrlToDestDsUrl[key];
			if (!string.IsNullOrEmpty(hiddenField.Value))
			{
				dictionary.Add(key, hiddenField.Value);
			}
		}
		return dictionary;
	}
}
