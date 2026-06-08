using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.WebControls;

[ToolboxData("<{0}:DiscoveryGlobalControl runat=server></{0}:DiscoveryGlobalControl>")]
public class DiscoveryGlobalControl : UserControl
{
	private const string KQLKeyName = "kqlterm";

	internal const string ShowSaveButtonViewStateKey = "discoveryGlobalShowSave";

	internal const string ShowDomainViewStateKey = "discoveryGlobalShowDomain";

	internal const string ShowFilteringViewStateKey = "discoveryGlobalShowFiltering";

	private const string SavedSearchListItemIdViewStateKey = "discoveryGlobalSavedItemId";

	private const string SaveFailureScriptFormat = "if(typeof g_discoverySavingWaitScreen != 'undefined' && g_discoverySavingWaitScreen != null) {{ g_discoverySavingWaitScreen.close(SP.UI.DialogResult.OK); g_discoverySavingWaitScreen = null;}} alert('{0}');";

	internal const string WaitScreenTextScriptFormat = "if(typeof Discovery_Waitscreen_Text === 'undefined') var Discovery_Waitscreen_Text = '{0}'; var Discovery_Waitscreen_LRO_Text = '{1}';";

	internal const string SaveNotificationScriptFormat = "if(typeof g_discoverySavingWaitScreen != 'undefined' && g_discoverySavingWaitScreen != null) {{ g_discoverySavingWaitScreen.close(SP.UI.DialogResult.OK); g_discoverySavingWaitScreen = null;}} var savedNotif = addNotification('{0}', true); setTimeout(function(){{ removeNotification(savedNotif); }}, 3000);";

	protected internal Button DiscoverySaveButton;

	protected internal Button DiscoveryExportButton;

	protected internal HiddenField Discovery_SPRefinements_Hidden;

	protected internal HiddenField Discovery_EXRefinements_Hidden;

	protected internal HiddenField Discovery_Deduplication_Hidden;

	protected internal HiddenField Discovery_Stemming_Hidden;

	private DiscoveryTypeOption discoveryType;

	private SavedSearch _currentSearch;

	public DiscoveryTypeOption DiscoveryType
	{
		get
		{
			return discoveryType;
		}
		set
		{
			discoveryType = value;
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue(false)]
	[Localizable(false)]
	public bool ShowSaveButton
	{
		get
		{
			object obj = ViewState["discoveryGlobalShowSave"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["discoveryGlobalShowSave"] = value;
		}
	}

	private int SavedSearchListItemId
	{
		get
		{
			object obj = ViewState["discoveryGlobalSavedItemId"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["discoveryGlobalSavedItemId"] = value;
		}
	}

	private SavedSearch CurrentSearch
	{
		get
		{
			if (_currentSearch == null)
			{
				_currentSearch = SavedSearch.Current;
				if (((SPItem)_currentSearch.Item).ID == 0 && SavedSearchListItemId != 0 && Case.Current != null && Case.Current.SavedSearchesList != null)
				{
					try
					{
						SPListItem itemById = Case.Current.SavedSearchesList.GetItemById(SavedSearchListItemId);
						_currentSearch = new SavedSearch(itemById);
					}
					catch (ArgumentException ex)
					{
						ULS.SendExceptionTag(1880156u, ULSCat.msoulscat_DLC_Discovery, ex, "Error while fetching the discovery SavedSearch for item with ID {0}", SavedSearchListItemId.ToString(CultureInfo.InvariantCulture));
					}
				}
			}
			return _currentSearch;
		}
	}

	private RefinementScriptWebPart SPRefiner => (RefinementScriptWebPart)DiscoveryHelper.FindControlRecursive(Page.Controls, "SPRefinement");

	private RefinementScriptWebPart EXRefiner => (RefinementScriptWebPart)DiscoveryHelper.FindControlRecursive(Page.Controls, "EXRefinement");

	private TextBox QueryTextbox => (TextBox)DiscoveryHelper.FindControlRecursive(Page.Controls, "Discovery_Search_Textarea");

	protected ClientPeoplePicker AuthorFilter => (ClientPeoplePicker)DiscoveryHelper.FindControlRecursive(Page.Controls, "Discovery_People_Picker");

	private DateTimeControl StartDateFilter => (DateTimeControl)DiscoveryHelper.FindControlRecursive(Page.Controls, "Discovery_Start_Date");

	private DateTimeControl EndDateFilter => (DateTimeControl)DiscoveryHelper.FindControlRecursive(Page.Controls, "Discovery_End_Date");

	private DataProviderScriptWebPart SPDataProvider => (DataProviderScriptWebPart)DiscoveryHelper.FindControlRecursive(Page.Controls, "SPDataProvider");

	private DiscoveryQueriesWebControl SourceSelectionControl => (DiscoveryQueriesWebControl)DiscoveryHelper.FindControlRecursive(Page.Controls, "DiscoverySourceStatistics");

	protected TextBox NameBox => (TextBox)DiscoveryHelper.FindControlRecursive(Page.Controls, "Discovery_Query_Name");

	protected ContentBySearchWebPart SpResultPart => (ContentBySearchWebPart)DiscoveryHelper.FindControlRecursive(Page.Controls, "SPResultList");

	protected ContentBySearchWebPart ExResultPart => (ContentBySearchWebPart)DiscoveryHelper.FindControlRecursive(Page.Controls, "EXResultList");

	internal static string WaitScreenRegistrationScript => string.Format(CultureInfo.InvariantCulture, "if(typeof Discovery_Waitscreen_Text === 'undefined') var Discovery_Waitscreen_Text = '{0}'; var Discovery_Waitscreen_LRO_Text = '{1}';", new object[2]
	{
		SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryWaitingDialogText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)),
		SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryWaitingDialogLROText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID))
	});

	internal static string SaveNotificationScript => string.Format(CultureInfo.InvariantCulture, "if(typeof g_discoverySavingWaitScreen != 'undefined' && g_discoverySavingWaitScreen != null) {{ g_discoverySavingWaitScreen.close(SP.UI.DialogResult.OK); g_discoverySavingWaitScreen = null;}} var savedNotif = addNotification('{0}', true); setTimeout(function(){{ removeNotification(savedNotif); }}, 3000);", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySearchQuerySavedNotificationText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)) });

	private void PrepareSorts()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		ComplexResultSort[] array = (ComplexResultSort[])(object)new ComplexResultSort[3];
		ComplexResultSort val = new ComplexResultSort();
		val.name = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryRelevanceSort;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		val.sorts = new List<ResultSort>();
		array[0] = val;
		val = new ComplexResultSort();
		val.name = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryDateOldestSort;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		val.sorts = new List<ResultSort>();
		val.sorts.Add(new ResultSort("Write", (SortDirection)0));
		array[1] = val;
		val = new ComplexResultSort();
		val.name = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryDateNewestSort;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		val.sorts = new List<ResultSort>();
		val.sorts.Add(new ResultSort("Write", (SortDirection)1));
		array[2] = val;
		((ResultScriptWebPart)SpResultPart).AvailableSorts = array;
		List<ResultSort> list = new List<ResultSort>();
		list.Add(new ResultSort("Write", (SortDirection)1));
		SPDataProvider.FallbackSort = list;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		if (Page.IsPostBack)
		{
			return;
		}
		if (SPContext.Current.ListItem != null)
		{
			DiscoveryQueriesWebControl discoveryQueriesWebControl = (DiscoveryQueriesWebControl)DiscoveryHelper.FindControlRecursive(Page.Controls, "DiscoverySourceStatistics");
			if (discoveryQueriesWebControl != null)
			{
				discoveryQueriesWebControl.ItemId = ((SPItem)SPContext.Current.ListItem).ID;
			}
		}
		ScriptApplicationManager current = ScriptApplicationManager.GetCurrent(Page);
		QueryGroup val = current.QueryGroups["Discovery_Sharepoint"];
		QueryGroup val2 = current.QueryGroups["Discovery_Exchange"];
		((ScriptWebPart)val.DataProvider).BeforeSerializeToClient += new BeforeSerializeToClientEventHandler(DataProvider_BeforeSerializeToClient);
		((ScriptWebPart)val2.DataProvider).BeforeSerializeToClient += new BeforeSerializeToClientEventHandler(DataProvider_BeforeSerializeToClient);
		DiscoveryHelper.ConfigureSearchResultParts(SpResultPart, val.DataProvider, ExResultPart, val2.DataProvider);
		base.OnInit(e);
	}

	internal void DataProvider_BeforeSerializeToClient(object sender, BeforeSerializeToClientEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (SPContext.Current.ListItem == null)
		{
			return;
		}
		DataProviderScriptWebPart val = (DataProviderScriptWebPart)sender;
		val.InitialQueryState.k = CurrentSearch.Query;
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		if (val.QueryGroupName == "Discovery_Sharepoint")
		{
			if (CurrentSearch.SPRefinements != null)
			{
				val.InitialQueryState.r = javaScriptSerializer.Deserialize<List<RefinementCategory>>(CurrentSearch.SPRefinements);
			}
			if (!string.IsNullOrEmpty(CurrentSearch.SPFilters))
			{
				val.Properties["Discovery_Properties"] = CurrentSearch.SPFilters;
			}
		}
		else if (val.QueryGroupName == "Discovery_Exchange")
		{
			if (CurrentSearch.EXRefinements != null)
			{
				val.InitialQueryState.r = javaScriptSerializer.Deserialize<List<RefinementCategory>>(CurrentSearch.EXRefinements);
			}
			if (!string.IsNullOrEmpty(CurrentSearch.EXFilters))
			{
				val.Properties["Discovery_Properties"] = CurrentSearch.EXFilters;
			}
		}
		val.UpdateAjaxNavigate = false;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (Page.IsPostBack)
		{
			return;
		}
		ScriptLink.RegisterOnDemand(Page, "SearchUI.js", false);
		DiscoveryHelper.PrepareDiscoverGlobalRefiners(SPRefiner, EXRefiner);
		PrepareSorts();
		DiscoverySaveButton.Visible = ShowSaveButton;
		if (SPContext.Current.ListItem != null)
		{
			SavedSearch current = SavedSearch.Current;
			QueryTextbox.Text = current.Query;
			if (current.DateStartFilter != DateTime.MinValue)
			{
				StartDateFilter.SelectedDate = current.DateStartFilter;
			}
			if (current.DateEndFilter != DateTime.MinValue)
			{
				EndDateFilter.SelectedDate = current.DateEndFilter;
			}
			if (current.AuthorFilter != null)
			{
				AuthorFilter.Validate();
				if (AuthorFilter.IsValid)
				{
					AuthorFilter.AllEntities.Clear();
					AuthorFilter.AddEntities(current.AuthorFilter);
				}
			}
			NameBox.Text = current.Name;
			Discovery_Deduplication_Hidden.Value = current.Deduplication.ToString();
			Discovery_Stemming_Hidden.Value = current.Stemming.ToString();
		}
		if (!string.IsNullOrEmpty(Page.Request.QueryString["kqlterm"]))
		{
			QueryTextbox.Text = Page.Request.QueryString["kqlterm"];
		}
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!Page.IsPostBack)
		{
			if (SPContext.Current.ListItem != null)
			{
				string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(CurrentSearch.Name));
				SPPageContentManager.RegisterStartupScript(Page, GetType(), "titleSet", string.Format(CultureInfo.InvariantCulture, "document.getElementById('Discovery_Title').innerHTML = '{0}';", new object[1] { text }));
			}
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "positionSet", string.Format(CultureInfo.InvariantCulture, "document.getElementById('contentBox').style.marginLeft = '60px';"));
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "dialogText", WaitScreenRegistrationScript);
			Uri uri = new Uri(SPUtility.ConcatUrls(SPContext.Current.Web.Url, "_vti_bin/DiscoveryInternalService.asmx"));
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "webServiceUrl", string.Format(CultureInfo.InvariantCulture, "var Discovery_WebServiceUrl = \"{0}\";", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(uri.AbsoluteUri) }));
		}
	}

	protected void CancelButton_Click(object sender, EventArgs e)
	{
		CloseFormOnReturn();
	}

	protected void ExportButton_Click(object sender, EventArgs e)
	{
		string failureMessage = null;
		if (TrySaveQuery(out failureMessage))
		{
			SPUtility.Redirect("ExportPage.aspx?selectedItems=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)CurrentSearch.Item).ID.ToString(CultureInfo.InvariantCulture)), (SPRedirectFlags)5, HttpContext.Current);
		}
		else if (!string.IsNullOrEmpty(failureMessage))
		{
			NotifyUserOfSaveFailure(failureMessage);
		}
	}

	private void NotifyUserOfSaveFailure(string saveFailureMessage)
	{
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "DiscoveryGlobalControlSaveFailureNotification", string.Format(CultureInfo.InvariantCulture, "if(typeof g_discoverySavingWaitScreen != 'undefined' && g_discoverySavingWaitScreen != null) {{ g_discoverySavingWaitScreen.close(SP.UI.DialogResult.OK); g_discoverySavingWaitScreen = null;}} alert('{0}');", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(saveFailureMessage) }));
	}

	protected void SaveButton_Click(object sender, EventArgs e)
	{
		string failureMessage = null;
		if (TrySaveQuery(out failureMessage))
		{
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "DiscoveryGlobalControlSaveNotification", SaveNotificationScript);
		}
		else if (!string.IsNullOrEmpty(failureMessage))
		{
			NotifyUserOfSaveFailure(failureMessage);
		}
	}

	private bool TrySaveQuery(out string failureMessage)
	{
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected O, but got Unknown
		failureMessage = null;
		bool flag = !string.IsNullOrWhiteSpace(NameBox.Text) && StartDateFilter.IsValid && EndDateFilter.IsValid && AuthorFilter.IsValid;
		if (!flag)
		{
			return flag;
		}
		try
		{
			CurrentSearch.SourceManagement = SourceSelectionControl.SourceManagement;
			CurrentSearch.SourceIds.Clear();
			if (DiscoveryType != DiscoveryTypeOption.DlpType)
			{
				CurrentSearch.SourceGroupIds.Clear();
			}
			CurrentSearch.SearchEverythingOptions = SearchEverythingOptions.None;
			switch (CurrentSearch.SourceManagement)
			{
			case SourceManagementType.Source:
				foreach (int selectedSource in SourceSelectionControl.SelectedSources)
				{
					CurrentSearch.SourceIds.Add(selectedSource);
				}
				break;
			case SourceManagementType.SourceGroup:
				foreach (int selectedSource2 in SourceSelectionControl.SelectedSources)
				{
					CurrentSearch.SourceGroupIds.Add(selectedSource2);
				}
				break;
			case SourceManagementType.SearchEverything:
				foreach (int selectedSource3 in SourceSelectionControl.SelectedSources)
				{
					CurrentSearch.SearchEverythingOptions |= (SearchEverythingOptions)selectedSource3;
				}
				break;
			}
			CurrentSearch.Name = NameBox.Text;
			CurrentSearch.TotalSize = SourceSelectionControl.TotalSize;
			CurrentSearch.ItemCount = SourceSelectionControl.TotalCount;
			if (bool.TryParse(Discovery_Stemming_Hidden.Value, out var result))
			{
				CurrentSearch.Stemming = result;
			}
			if (bool.TryParse(Discovery_Deduplication_Hidden.Value, out result))
			{
				CurrentSearch.Deduplication = result;
			}
			CurrentSearch.Query = QueryTextbox.Text;
			if (AuthorFilter.ResolvedEntities.Count > 0)
			{
				List<PickerEntity> list = new List<PickerEntity>();
				for (int i = 0; i < AuthorFilter.ResolvedEntities.Count; i++)
				{
					list.Add((PickerEntity)AuthorFilter.ResolvedEntities[i]);
				}
				CurrentSearch.AuthorFilter = list;
			}
			else
			{
				CurrentSearch.AuthorFilter = null;
			}
			CurrentSearch.DateStartFilter = (StartDateFilter.IsDateEmpty ? DateTime.MinValue : StartDateFilter.SelectedDate);
			CurrentSearch.DateEndFilter = (EndDateFilter.IsDateEmpty ? DateTime.MinValue : EndDateFilter.SelectedDate);
			CurrentSearch.SPRefinements = Discovery_SPRefinements_Hidden.Value;
			CurrentSearch.EXRefinements = Discovery_EXRefinements_Hidden.Value;
			CurrentSearch.Update();
			SavedSearchListItemId = ((SPItem)CurrentSearch.Item).ID;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2483664u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "DiscoveryHelper.TrySaveQuery: Failed when saving the query with {0}", ex);
			flag = false;
			failureMessage = ex.Message;
		}
		return flag;
	}

	private void CloseFormOnReturn()
	{
		SPWeb web = SPContext.Current.Web;
		string url = web.Url;
		if (DiscoveryType == DiscoveryTypeOption.DlpType)
		{
			url = EcmCommonUrls.GetUrl(web, EcmCommonUrls.Id.DlpQueryMainPage);
		}
		SPUtility.Redirect(url, (SPRedirectFlags)17, Context);
	}
}
