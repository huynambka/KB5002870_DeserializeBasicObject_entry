using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.InfoPath.Server.Controls.WebUI;

internal class BrowserFormToolPart : ToolPart
{
	private UpdateRegion _upOverall;

	private Label _instructionsOverall;

	private LiteralControl _overallBlankLine;

	private Label _errorOverall;

	private UpdateRegion _upLists;

	private Label _errorLists;

	private System.Web.UI.WebControls.DropDownList _lists;

	private UpdateRegion _upContentTypes;

	private Label _contentTypesTitle;

	private LiteralControl _contentTypesLineBreak;

	private Label _errorContentTypes;

	private System.Web.UI.WebControls.DropDownList _contentTypes;

	private UpdateRegion _upListReadOnly;

	private System.Web.UI.WebControls.CheckBox _listReadOnly;

	private UpdateRegion _upShowFormRibbon;

	private System.Web.UI.WebControls.CheckBox _showFormRibbon;

	private UpdateRegion _upSendDataOnPostback;

	private System.Web.UI.WebControls.CheckBox _sendDataOnPostback;

	private UpdateRegion _upViews;

	private Label _viewsInstructions;

	private LiteralControl _viewsBlankLine;

	private Label _viewsTitle;

	private System.Web.UI.WebControls.DropDownList _views;

	private UpdateRegion _upOnAfterSubmit;

	private Label _onAfterSubmitInstructions;

	private LiteralControl _onAfterSubmitBlankLine;

	private Label _onAfterSubmitTitle;

	private System.Web.UI.WebControls.DropDownList _onAfterSubmit;

	private SPWeb _web;

	public BrowserFormToolPart()
	{
		((Part)(object)this).Title = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartTitle);
	}

	protected override void CreateChildControls()
	{
		((Control)this).CreateChildControls();
		bool useUpdatePanel = false;
		if (((Control)(object)this).Page != null)
		{
			ScriptManager current = ScriptManager.GetCurrent(((Control)(object)this).Page);
			if (current == null)
			{
				current = new ScriptManager();
				((Control)(object)this).Controls.Add(current);
			}
			useUpdatePanel = !SPUtility.CheckForCustomToolpane(((Control)(object)this).Page.Request.Url.AbsolutePath);
		}
		BrowserFormWebPart browserFormWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart as BrowserFormWebPart;
		bool flag = false;
		if (browserFormWebPart != null)
		{
			flag = browserFormWebPart.IsListItemForm;
		}
		_web = SPControl.GetContextWeb(((Control)(object)this).Context);
		if (!flag)
		{
			_upOverall = new UpdateRegion(useUpdatePanel);
			_upOverall.UpdateMode = UpdatePanelUpdateMode.Always;
			_upOverall.ID = "_IP_toolpart__upOverall";
			((Control)(object)this).Controls.Add(_upOverall);
			_instructionsOverall = new Label();
			_instructionsOverall.ID = "_IP_toolpart__instructionsOverall";
			_instructionsOverall.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartInstructions));
			_upOverall.ContentTemplateContainer.Controls.Add(_instructionsOverall);
			_overallBlankLine = new LiteralControl("<br/><br/>");
			_upOverall.ContentTemplateContainer.Controls.Add(_overallBlankLine);
			_errorOverall = new Label();
			_errorOverall.ID = "_IP_toolpart__errorOverall";
			_errorOverall.Style.Add(HtmlTextWriterStyle.Color, "#ff0000");
			_errorOverall.Text = SPHttpUtility.NoEncode(string.Empty);
			_upOverall.ContentTemplateContainer.Controls.Add(_errorOverall);
			_upLists = new UpdateRegion(useUpdatePanel);
			_upLists.UpdateMode = UpdatePanelUpdateMode.Always;
			_upLists.ID = "_IP_toolpart__upLists";
			((Control)(object)this).Controls.Add(_upLists);
			_errorLists = new Label();
			_errorLists.ID = "_IP_toolpart__errorLists";
			_errorLists.Style.Add(HtmlTextWriterStyle.Color, "#ff0000");
			_upLists.ContentTemplateContainer.Controls.Add(_errorLists);
			_lists = new System.Web.UI.WebControls.DropDownList();
			_lists.ID = "_IP_toolpart__lists";
			_lists.Width = Unit.Percentage(100.0);
			_lists.AutoPostBack = true;
			_lists.SelectedIndexChanged += ListSelectionChanged;
			_upLists.ContentTemplateContainer.Controls.Add(_lists);
			_upContentTypes = new UpdateRegion(useUpdatePanel);
			_upContentTypes.UpdateMode = UpdatePanelUpdateMode.Always;
			_upContentTypes.ID = "_IP_toolpart__upContentTypes";
			((Control)(object)this).Controls.Add(_upContentTypes);
			_contentTypesTitle = new Label();
			_contentTypesTitle.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormWebPartContentType));
			_contentTypesTitle.ID = "_IP_toolpart__contentTypesTitle";
			_contentTypesTitle.Enabled = false;
			_upContentTypes.ContentTemplateContainer.Controls.Add(_contentTypesTitle);
			_contentTypesLineBreak = new LiteralControl("<br/>");
			_upContentTypes.ContentTemplateContainer.Controls.Add(_contentTypesLineBreak);
			_errorContentTypes = new Label();
			_errorContentTypes.ID = "_IP_toolpart__errorContentTypes";
			_errorContentTypes.Style.Add(HtmlTextWriterStyle.Color, "#ff0000");
			_errorContentTypes.Style.Add(HtmlTextWriterStyle.PaddingTop, "12px;");
			_upContentTypes.ContentTemplateContainer.Controls.Add(_errorContentTypes);
			_contentTypes = new System.Web.UI.WebControls.DropDownList();
			_contentTypes.ID = "_IP_toolpart__ct";
			_contentTypes.Width = Unit.Percentage(100.0);
			_contentTypes.AutoPostBack = true;
			_contentTypes.SelectedIndexChanged += ContentTypeSelectionChanged;
			_contentTypes.Enabled = false;
			_upContentTypes.ContentTemplateContainer.Controls.Add(_contentTypes);
			_upListReadOnly = new UpdateRegion(useUpdatePanel);
			_upListReadOnly.UpdateMode = UpdatePanelUpdateMode.Always;
			((Control)(object)this).Controls.Add(_upListReadOnly);
			_listReadOnly = new System.Web.UI.WebControls.CheckBox();
			_listReadOnly.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormWebPartEditList));
			_listReadOnly.ID = "_IP_toolpart__listEditing";
			_listReadOnly.Enabled = false;
			_upListReadOnly.ContentTemplateContainer.Controls.Add(_listReadOnly);
		}
		_upShowFormRibbon = new UpdateRegion(useUpdatePanel);
		_upShowFormRibbon.UpdateMode = UpdatePanelUpdateMode.Always;
		((Control)(object)this).Controls.Add(_upShowFormRibbon);
		_showFormRibbon = new System.Web.UI.WebControls.CheckBox();
		_showFormRibbon.ID = "_IP_toolpart__show_ribbon";
		_showFormRibbon.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormWebPartShowRibbon));
		_showFormRibbon.Enabled = false;
		_upShowFormRibbon.ContentTemplateContainer.Controls.Add(_showFormRibbon);
		_upSendDataOnPostback = new UpdateRegion(useUpdatePanel);
		_upSendDataOnPostback.UpdateMode = UpdatePanelUpdateMode.Always;
		((Control)(object)this).Controls.Add(_upSendDataOnPostback);
		_sendDataOnPostback = new System.Web.UI.WebControls.CheckBox();
		_sendDataOnPostback.ID = "_IP_toolpart__always_send_data";
		_sendDataOnPostback.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormWebPartSendDataOnPostback));
		_sendDataOnPostback.Enabled = false;
		_upSendDataOnPostback.ContentTemplateContainer.Controls.Add(_sendDataOnPostback);
		_upViews = new UpdateRegion(useUpdatePanel);
		_upViews.UpdateMode = UpdatePanelUpdateMode.Always;
		((Control)(object)this).Controls.Add(_upViews);
		_viewsInstructions = new Label();
		_viewsInstructions.ID = "_IP_toolpart__viewsInstructions";
		_viewsInstructions.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartViewsInstructions));
		_viewsInstructions.Enabled = false;
		_upViews.ContentTemplateContainer.Controls.Add(_viewsInstructions);
		_viewsBlankLine = new LiteralControl("<br/><br/>");
		_upViews.ContentTemplateContainer.Controls.Add(_viewsBlankLine);
		_viewsTitle = new Label();
		_viewsTitle.ID = "_IP_toolpart__viewsTitle";
		_viewsTitle.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartViews));
		_viewsTitle.Enabled = false;
		_upViews.ContentTemplateContainer.Controls.Add(_viewsTitle);
		_views = new System.Web.UI.WebControls.DropDownList();
		_views.ID = "_IP_toolpart__views";
		_views.Width = Unit.Percentage(100.0);
		_upViews.ContentTemplateContainer.Controls.Add(_views);
		if (!flag)
		{
			_upOnAfterSubmit = new UpdateRegion(useUpdatePanel);
			_upOnAfterSubmit.UpdateMode = UpdatePanelUpdateMode.Always;
			((Control)(object)this).Controls.Add(_upOnAfterSubmit);
			_onAfterSubmitInstructions = new Label();
			_onAfterSubmitInstructions.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSubmitInstructions));
			_onAfterSubmitInstructions.Enabled = false;
			_upOnAfterSubmit.ContentTemplateContainer.Controls.Add(_onAfterSubmitInstructions);
			_onAfterSubmitBlankLine = new LiteralControl("<br/><br/>");
			_upOnAfterSubmit.ContentTemplateContainer.Controls.Add(_onAfterSubmitBlankLine);
			_onAfterSubmitTitle = new Label();
			_onAfterSubmitTitle.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSubmit));
			_onAfterSubmitTitle.Enabled = false;
			_upOnAfterSubmit.ContentTemplateContainer.Controls.Add(_onAfterSubmitTitle);
			_onAfterSubmit = new System.Web.UI.WebControls.DropDownList();
			_onAfterSubmit.Width = Unit.Percentage(100.0);
			_onAfterSubmit.Items.Add(SPHttpUtility.NoEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSubmitCloseForm)));
			_onAfterSubmit.Items.Add(SPHttpUtility.NoEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSubmitNewForm)));
			_onAfterSubmit.Items.Add(SPHttpUtility.NoEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSubmitKeepOpen)));
			_onAfterSubmit.SelectedIndex = 2;
			_onAfterSubmit.Enabled = false;
			_upOnAfterSubmit.ContentTemplateContainer.Controls.Add(_onAfterSubmit);
		}
		((EditorPart)(object)this).SyncChanges();
	}

	private void ListSelectionChanged(object sender, EventArgs e)
	{
		_errorLists.Text = SPHttpUtility.NoEncode(string.Empty);
		if (_lists.SelectedIndex == 0)
		{
			DisableUIForNoListSelected(string.Empty);
		}
		else
		{
			SPList sPList = GetSPList();
			PopulateContentTypes(sPList, string.Empty, string.Empty);
		}
		_lists.Focus();
	}

	private void DisableUIForNoListSelected(string listError)
	{
		_contentTypes.Items.Clear();
		_contentTypesTitle.Enabled = false;
		_contentTypes.Enabled = false;
		DisableUIForNoContentTypeSelected(string.Empty);
		_errorLists.Text = SPHttpUtility.HtmlEncode(listError);
	}

	private void DisableUIForNoContentTypeSelected(string contentTypeError)
	{
		_views.Items.Clear();
		_viewsInstructions.Enabled = false;
		_viewsTitle.Enabled = false;
		_views.Enabled = false;
		_onAfterSubmit.SelectedIndex = 2;
		_onAfterSubmit.Enabled = false;
		_onAfterSubmitInstructions.Enabled = false;
		_onAfterSubmitTitle.Enabled = false;
		_listReadOnly.Enabled = false;
		_listReadOnly.Checked = false;
		_showFormRibbon.Enabled = false;
		_sendDataOnPostback.Enabled = false;
		_errorLists.Text = SPHttpUtility.NoEncode(string.Empty);
		_errorContentTypes.Text = SPHttpUtility.HtmlEncode(contentTypeError);
	}

	private void PopulateLists(string listName, string selectedListId, string selectedContentTypeId, string selectedView)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		SPListCollection lists = _web.Lists;
		SPList val = null;
		_lists.Items.Clear();
		foreach (SPList item2 in (SPBaseCollection)lists)
		{
			SPList val2 = item2;
			if (val2.Hidden || string.IsNullOrEmpty(val2.Title))
			{
				continue;
			}
			SPContentTypeCollection contentTypes = val2.ContentTypes;
			foreach (SPContentType item3 in (SPBaseCollection)contentTypes)
			{
				SPContentType ct = item3;
				if (IsValidContentType(ct))
				{
					System.Web.UI.WebControls.ListItem listItem = new System.Web.UI.WebControls.ListItem(SPHttpUtility.NoEncode(val2.Title), val2.ID.ToString());
					if (val2.ID.ToString() == selectedListId)
					{
						listItem.Selected = true;
						val = val2;
					}
					_lists.Items.Add(listItem);
					break;
				}
			}
		}
		if (_lists.Items.Count == 0)
		{
			DisableUIForNoListSelected(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartListNoneFound));
			_lists.Enabled = false;
			return;
		}
		System.Web.UI.WebControls.ListItem item = new System.Web.UI.WebControls.ListItem(SPHttpUtility.NoEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartListSelect)), string.Empty);
		_lists.Items.Insert(0, item);
		_lists.Enabled = true;
		if (val != null)
		{
			PopulateContentTypes(val, selectedContentTypeId, selectedView);
		}
		else if (!string.IsNullOrEmpty(selectedListId))
		{
			DisableUIForNoListSelected(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartNoContentTypesFound), new object[1] { listName }));
		}
		else
		{
			DisableUIForNoListSelected(string.Empty);
		}
	}

	private void ContentTypeSelectionChanged(object sender, EventArgs e)
	{
		_errorContentTypes.Text = SPHttpUtility.NoEncode(string.Empty);
		SPList sPList = GetSPList();
		SPContentType sPContentType = GetSPContentType(sPList);
		PopulateViewList(sPList, sPContentType, string.Empty);
		_contentTypes.Focus();
	}

	internal static bool IsValidContentType(SPContentType ct)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		string oldSoutionName;
		if (!(ct.ParentList is SPDocumentLibrary))
		{
			return ListItemSolution.IsListInfoPathEnabled(ct.ParentList, ct.Id, out oldSoutionName);
		}
		return ct.DocumentTemplateUrl.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase);
	}

	private void PopulateContentTypes(SPList list, string selectedContentTypeId, string selectedView)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		_contentTypes.Items.Clear();
		SPContentType val = null;
		_errorContentTypes.Text = SPHttpUtility.NoEncode(string.Empty);
		if (list != null)
		{
			if (!(list is SPDocumentLibrary))
			{
				_listReadOnly.Enabled = true;
			}
			else
			{
				_listReadOnly.Enabled = false;
				_listReadOnly.Checked = false;
			}
			val = BrowserFormWebPart.GetContentType(list, selectedContentTypeId);
			if (!string.IsNullOrEmpty(selectedContentTypeId) && val == null)
			{
				_errorContentTypes.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSelectedContentTypeNotFound));
			}
			foreach (SPContentType item2 in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val2 = item2;
				if (IsValidContentType(val2))
				{
					ULS.SendTraceTag(1819964979u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormToolPart: Content type {0} ({1}) added to list", val2.Name, val2.DocumentTemplateUrl);
					System.Web.UI.WebControls.ListItem item = new System.Web.UI.WebControls.ListItem(SPHttpUtility.NoEncode(val2.Name), ((object)val2.Id/*cast due to .constrained prefix*/).ToString());
					_contentTypes.Items.Add(item);
					if (val2 == val || val == null)
					{
						_contentTypes.SelectedIndex = _contentTypes.Items.Count - 1;
						val = val2;
					}
				}
				if (!list.AllowContentTypes || !list.ContentTypesEnabled)
				{
					break;
				}
			}
		}
		if (_contentTypes.Items.Count > 0)
		{
			ULS.SendTraceTag(1819964980u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormToolPart: {0} content types founds", _contentTypes.Items.Count);
			_contentTypesTitle.Enabled = true;
			_contentTypes.Enabled = true;
			PopulateViewList(list, val, selectedView);
			return;
		}
		ULS.SendTraceTag(1819964981u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormToolPart: No content types found");
		string listError;
		if (list == null)
		{
			string text = string.Empty;
			if (_lists.SelectedItem != null && _lists.SelectedIndex > 0)
			{
				text = _lists.SelectedItem.Text;
			}
			listError = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSelectedListNotFound), new object[1] { text });
		}
		else
		{
			listError = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartNoContentTypesFound), new object[1] { list.Title });
		}
		DisableUIForNoListSelected(listError);
	}

	private SPList GetSPList()
	{
		SPList result = null;
		if (!string.IsNullOrEmpty(_lists.SelectedValue))
		{
			Guid guid = new Guid(_lists.SelectedValue);
			try
			{
				result = _web.Lists.GetList(guid, true);
			}
			catch (SPException)
			{
				result = null;
			}
			catch (ArgumentException)
			{
				result = null;
			}
		}
		return result;
	}

	private SPContentType GetSPContentType(SPList list)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		SPContentType result = null;
		if (list != null && !string.IsNullOrEmpty(_contentTypes.SelectedValue))
		{
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(_contentTypes.SelectedValue);
			result = list.ContentTypes[val];
		}
		return result;
	}

	private Solution GetSolution(SPList list, SPContentType ct, out bool nonBrowserEnabledForm)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		string url;
		if (!(ct.ParentList is SPDocumentLibrary))
		{
			string soutionName = ListItemSolution.SolutionName(list, ct.Id);
			url = ListItemSolution.SoutionFileUrl(ct, soutionName);
		}
		else
		{
			url = ct.DocumentTemplateUrl;
		}
		return GetSolutionByUrl(url, out nonBrowserEnabledForm);
	}

	private Solution GetSolutionByUrl(string url, out bool nonBrowserEnabledForm)
	{
		SPSite site = _web.Site;
		nonBrowserEnabledForm = false;
		try
		{
			FormInvocation formInvocation = new FormInvocation();
			bool isClientOnlyCrossServer = false;
			using (new GlobalStorageSingleContext())
			{
				if (formInvocation.TryCreateSolutionMetaInformationByUrl(site, url, out var solutionMetaInformation, out var _, out var _, out isClientOnlyCrossServer))
				{
					if (solutionMetaInformation != null && solutionMetaInformation.DeploymentModel == SolutionDeploymentModel.None)
					{
						nonBrowserEnabledForm = true;
						return null;
					}
					if (!isClientOnlyCrossServer)
					{
						SolutionIdentity solutionId = solutionMetaInformation.SolutionId;
						if (solutionId != null)
						{
							return SolutionCache.GetSolutionById(site, solutionId);
						}
					}
				}
			}
		}
		catch (InfoPathException)
		{
		}
		return null;
	}

	private void PopulateViewList(SPList list, SPContentType ct, string selectedView)
	{
		bool nonBrowserEnabledForm = false;
		_viewsInstructions.Enabled = true;
		_viewsTitle.Enabled = true;
		_views.Enabled = true;
		_views.Items.Clear();
		if (list != null && ct != null)
		{
			try
			{
				Solution solution = GetSolution(list, ct, out nonBrowserEnabledForm);
				if (!nonBrowserEnabledForm)
				{
					PopulateViewListBySolution(solution, selectedView);
					if (solution != null)
					{
						_onAfterSubmit.SelectedIndex = 2;
						if (solution.DataAdapters.MainSubmitAdapter != null)
						{
							_onAfterSubmit.Enabled = true;
							_onAfterSubmitInstructions.Enabled = true;
							_onAfterSubmitTitle.Enabled = true;
						}
						else
						{
							_onAfterSubmit.Enabled = false;
							_onAfterSubmitInstructions.Enabled = false;
							_onAfterSubmitTitle.Enabled = false;
						}
					}
				}
			}
			catch (InfoPathException)
			{
			}
		}
		if (nonBrowserEnabledForm)
		{
			DisableUIForNoContentTypeSelected(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSelectedContentTypeNotBrowserEnabled));
		}
		else if (_views.Items.Count == 0)
		{
			DisableUIForNoContentTypeSelected(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSelectedContentTypeError));
		}
	}

	private void PopulateViewList()
	{
		bool nonBrowserEnabledForm = false;
		_viewsInstructions.Enabled = true;
		_viewsTitle.Enabled = true;
		_views.Enabled = true;
		_views.Items.Clear();
		BrowserFormWebPart browserFormWebPart = (BrowserFormWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
		try
		{
			browserFormWebPart.GetFilenames(out var xsnLocation, out var _, out var _, out var _, out var _);
			Solution solutionByUrl = GetSolutionByUrl(xsnLocation, out nonBrowserEnabledForm);
			if (!nonBrowserEnabledForm)
			{
				PopulateViewListBySolution(solutionByUrl, browserFormWebPart.DefaultView);
			}
		}
		catch (InfoPathException)
		{
		}
		if (nonBrowserEnabledForm)
		{
			DisableUIForNoContentTypeSelected(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSelectedContentTypeNotBrowserEnabled));
		}
		else if (_views.Items.Count == 0)
		{
			DisableUIForNoContentTypeSelected(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSelectedContentTypeError));
		}
	}

	private void PopulateViewListBySolution(Solution solution, string selectedView)
	{
		bool flag = false;
		System.Web.UI.WebControls.ListItem listItem = null;
		string text = string.Empty;
		if (solution == null)
		{
			return;
		}
		_showFormRibbon.Enabled = solution.Toolbar.EnabledTop || solution.Toolbar.EnabledBottom;
		_sendDataOnPostback.Enabled = true;
		if (solution.Views == null)
		{
			return;
		}
		IEnumerator<Microsoft.Office.InfoPath.Server.SolutionLifetime.View> sortedAllViewsEnumerator = solution.Views.GetSortedAllViewsEnumerator();
		if (solution.Views.DefaultView != null)
		{
			text = solution.Views.DefaultView.Name;
		}
		while (sortedAllViewsEnumerator.MoveNext())
		{
			Microsoft.Office.InfoPath.Server.SolutionLifetime.View current = sortedAllViewsEnumerator.Current;
			System.Web.UI.WebControls.ListItem listItem2 = new System.Web.UI.WebControls.ListItem(SPHttpUtility.NoEncode(current.Caption), current.Name);
			if (current.Name == selectedView)
			{
				listItem2.Selected = true;
				flag = true;
			}
			if (current.Name == text)
			{
				listItem2.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartDefaultView), new object[1] { listItem2.Text }));
				listItem = listItem2;
			}
			_views.Items.Add(listItem2);
		}
		if (_views.Items.Count == 0 && solution.Views != null && solution.Views.DefaultView != null)
		{
			Microsoft.Office.InfoPath.Server.SolutionLifetime.View defaultView = solution.Views.DefaultView;
			_views.Items.Add(new System.Web.UI.WebControls.ListItem(SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartDefaultView), new object[1] { defaultView.Caption })), defaultView.Name));
			if (defaultView.Name == selectedView)
			{
				flag = true;
			}
		}
		else if (!flag && listItem != null)
		{
			listItem.Selected = true;
		}
	}

	public override void ApplyChanges()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1819964984u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormToolPart: Changes applying");
		((Control)(object)this).EnsureChildControls();
		BrowserFormWebPart browserFormWebPart = (BrowserFormWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
		browserFormWebPart.ResetForm(forceReset: true);
		if (browserFormWebPart.IsListItemForm)
		{
			browserFormWebPart.DefaultView = _views.SelectedValue;
			browserFormWebPart.ShowFormRibbon = _showFormRibbon.Checked;
			browserFormWebPart.SendDataOnPostback = _sendDataOnPostback.Checked;
			return;
		}
		if (_lists.SelectedIndex == 0)
		{
			browserFormWebPart.FormLocation = string.Empty;
			browserFormWebPart.ContentTypeId = string.Empty;
			return;
		}
		SPList sPList = GetSPList();
		SPContentType sPContentType = GetSPContentType(sPList);
		if (sPList != null && sPContentType != null && _views.Items.Count > 0)
		{
			browserFormWebPart.FormLocation = SPUrlUtility.CombineUrl(sPList.ParentWebUrl, sPList.RootFolder.Url);
			browserFormWebPart.ContentTypeId = ((object)sPContentType.Id/*cast due to .constrained prefix*/).ToString();
			browserFormWebPart.DefaultView = _views.SelectedValue;
			browserFormWebPart.ShowFormRibbon = _showFormRibbon.Checked;
			browserFormWebPart.SendDataOnPostback = _sendDataOnPostback.Checked;
			if (_listReadOnly.Checked)
			{
				browserFormWebPart.ListFormMode = ListFormMode.ReadOnly;
			}
			else
			{
				browserFormWebPart.ListFormMode = ListFormMode.Editable;
			}
			switch (_onAfterSubmit.SelectedIndex)
			{
			case 0:
				browserFormWebPart.SubmitBehavior = SubmitBehavior.Close;
				break;
			case 1:
				browserFormWebPart.SubmitBehavior = SubmitBehavior.OpenNew;
				break;
			case 2:
				browserFormWebPart.SubmitBehavior = SubmitBehavior.KeepOpen;
				break;
			}
		}
	}

	private static bool IsWebPartSetToNonListLocation(BrowserFormWebPart webPart, SPList list)
	{
		string text = webPart.FormLocation;
		if (FormServerPageQueryParameters.TryParseAndSplitUrl(text, out var location, out var parameters))
		{
			text = location;
			if (!string.IsNullOrEmpty(parameters["ID"]))
			{
				return true;
			}
		}
		if (text.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) || (text.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase) && list == null))
		{
			return true;
		}
		return false;
	}

	public override void SyncChanges()
	{
		string text = string.Empty;
		ULS.SendTraceTag(1819964985u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormToolPart: Changes syncing");
		((Control)(object)this).EnsureChildControls();
		BrowserFormWebPart browserFormWebPart = (BrowserFormWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
		if (browserFormWebPart.IsListItemForm)
		{
			PopulateViewList();
			_showFormRibbon.Checked = browserFormWebPart.ShowFormRibbon;
			_sendDataOnPostback.Checked = browserFormWebPart.SendDataOnPostback;
			return;
		}
		_errorLists.Text = SPHttpUtility.NoEncode(string.Empty);
		_listReadOnly.Checked = browserFormWebPart.ListFormMode == ListFormMode.ReadOnly;
		SPList list = null;
		if (!string.IsNullOrEmpty(browserFormWebPart.FormLocation))
		{
			try
			{
				FormInvocation.GetListFromLocation(browserFormWebPart.FormLocation, out var _, out var _, out var _, out list);
			}
			catch (FileNotFoundException)
			{
				text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSelectedListNotFound), new object[1] { browserFormWebPart.FormLocation });
			}
			catch (SPException)
			{
				text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartSelectedListNotFound), new object[1] { browserFormWebPart.FormLocation });
			}
			if (IsWebPartSetToNonListLocation(browserFormWebPart, list))
			{
				text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartCustomizedUsingSharePointDesigner);
			}
		}
		if (list != null)
		{
			PopulateLists(list.Title, list.ID.ToString(), browserFormWebPart.ContentTypeId, browserFormWebPart.DefaultView);
		}
		else
		{
			PopulateLists(string.Empty, string.Empty, string.Empty, string.Empty);
		}
		_showFormRibbon.Checked = browserFormWebPart.ShowFormRibbon;
		_sendDataOnPostback.Checked = browserFormWebPart.SendDataOnPostback;
		switch (browserFormWebPart.SubmitBehavior)
		{
		case SubmitBehavior.Close:
			_onAfterSubmit.SelectedIndex = 0;
			break;
		case SubmitBehavior.OpenNew:
			if (browserFormWebPart.UsesMasterDetailsConsumerWebPartConnection)
			{
				_onAfterSubmit.SelectedIndex = 2;
				_onAfterSubmit.Items[1].Enabled = false;
			}
			else
			{
				_onAfterSubmit.Items[1].Enabled = true;
				_onAfterSubmit.SelectedIndex = 1;
			}
			break;
		case SubmitBehavior.KeepOpen:
			_onAfterSubmit.SelectedIndex = 2;
			break;
		case SubmitBehavior.FormDefault:
			_onAfterSubmit.SelectedIndex = 2;
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			_errorLists.Text = SPHttpUtility.HtmlEncode(text);
		}
	}

	public override void CancelChanges()
	{
		ULS.SendTraceTag(1819965232u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormToolPart: Changes canceled");
	}

	private static void RenderHorizontalBreak(HtmlTextWriter output)
	{
		output.AddStyleAttribute(HtmlTextWriterStyle.PaddingTop, "6px");
		output.AddStyleAttribute(HtmlTextWriterStyle.PaddingBottom, "6px");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserDottedLine");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private static void RenderText(HtmlTextWriter output, string label)
	{
		output.RenderBeginTag(HtmlTextWriterTag.Label);
		output.Write(label);
		output.RenderEndTag();
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		((Control)(object)this).EnsureChildControls();
		BrowserFormWebPart browserFormWebPart = (BrowserFormWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
		output.AddStyleAttribute(HtmlTextWriterStyle.Width, "275px");
		output.AddStyleAttribute(HtmlTextWriterStyle.Height, "0px");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.RenderEndTag();
		output.AddStyleAttribute(HtmlTextWriterStyle.Padding, "4px");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (browserFormWebPart.IsListItemForm)
		{
			_upShowFormRibbon.RenderControl(output);
			RenderHorizontalBreak(output);
			_upSendDataOnPostback.RenderControl(output);
			RenderHorizontalBreak(output);
			_upViews.RenderControl(output);
			output.WriteBreak();
		}
		else
		{
			if (browserFormWebPart.UsesMasterDetailsConsumerWebPartConnection)
			{
				if (_onAfterSubmit.SelectedIndex == 1)
				{
					_onAfterSubmit.SelectedIndex = 2;
				}
				_onAfterSubmit.Items[1].Enabled = false;
				_lists.Enabled = false;
				_contentTypes.Enabled = false;
				_errorOverall.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormToolPartMasterDetailsError));
				_errorLists.Text = SPHttpUtility.NoEncode(string.Empty);
			}
			else
			{
				_onAfterSubmit.Items[1].Enabled = true;
				_errorOverall.Text = SPHttpUtility.NoEncode(string.Empty);
			}
			_upOverall.RenderControl(output);
			if (!string.IsNullOrEmpty(_errorOverall.Text))
			{
				output.WriteBreak();
			}
			RenderText(output, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormWebPartConnectToSharePoint));
			_upLists.RenderControl(output);
			output.WriteBreak();
			_upContentTypes.RenderControl(output);
			output.WriteBreak();
			_upListReadOnly.RenderControl(output);
			RenderHorizontalBreak(output);
			_upShowFormRibbon.RenderControl(output);
			RenderHorizontalBreak(output);
			_upSendDataOnPostback.RenderControl(output);
			RenderHorizontalBreak(output);
			_upViews.RenderControl(output);
			RenderHorizontalBreak(output);
			_upOnAfterSubmit.RenderControl(output);
		}
		output.RenderEndTag();
	}
}
