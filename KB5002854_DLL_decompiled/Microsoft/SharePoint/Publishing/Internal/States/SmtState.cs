using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.States;

[Obfuscation(Exclude = true, Feature = "all", StripAfterObfuscation = true, ApplyToMembers = true)]
internal class SmtState
{
	private string stateName = "Unknown";

	private string[] nextPossible;

	private bool enablemenu = true;

	private ParameterCollection querysettings;

	private SMObjectList objectList;

	private string selectionFormatMask;

	private bool hideHeaderFormatMask;

	protected Collection<ToolBarDropDownItem> actionItems = new Collection<ToolBarDropDownItem>();

	protected string objectlistSelectionMode = "SMItem";

	private bool isrtl;

	public string Name => stateName;

	public string[] NextPossible => nextPossible;

	public virtual bool EnableMenu
	{
		get
		{
			return enablemenu;
		}
		set
		{
			enablemenu = value;
		}
	}

	internal ParameterCollection QueryStringSettings
	{
		get
		{
			if (querysettings == null)
			{
				querysettings = new ParameterCollection();
			}
			return querysettings;
		}
	}

	internal SMObjectList CachedObjectListControl
	{
		get
		{
			return objectList;
		}
		set
		{
			objectList = value;
		}
	}

	protected string SelectionFormatMask
	{
		get
		{
			return selectionFormatMask;
		}
		set
		{
			selectionFormatMask = value;
		}
	}

	protected bool HideSelectAllFormatMask
	{
		set
		{
			hideHeaderFormatMask = value;
		}
	}

	internal Collection<ToolBarDropDownItem> ActionItems => actionItems;

	private bool AllowsDocumentOperations
	{
		get
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(CachedObjectListControl.SiteContext, CachedObjectListControl.SmtContext);
			if (!objectSerializer.AllowsDocumentOperations && !CachedObjectListControl.IsReportsViewSelected)
			{
				return CachedObjectListControl.Purpose.Equals("ViewRelated");
			}
			return true;
		}
	}

	private bool AllowsVersionOperations
	{
		get
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(CachedObjectListControl.SiteContext, CachedObjectListControl.SmtContext);
			return objectSerializer.AllowsVersioning;
		}
	}

	private bool AllowsModerationOperations
	{
		get
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(CachedObjectListControl.SiteContext, CachedObjectListControl.SmtContext);
			if (!objectSerializer.IsModerated && !CachedObjectListControl.IsReportsViewSelected)
			{
				return CachedObjectListControl.Purpose.Equals("ViewRelated");
			}
			return true;
		}
	}

	private bool IsWorkflowEnabled
	{
		get
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(CachedObjectListControl.SiteContext, CachedObjectListControl.SmtContext);
			return objectSerializer.IsWorkflowEnabled;
		}
	}

	internal bool IsUIRightToLeft
	{
		get
		{
			return isrtl;
		}
		set
		{
			isrtl = value;
		}
	}

	public void Initialize(string stateName, string[] nextPossible)
	{
		this.stateName = stateName;
		this.nextPossible = nextPossible;
		QueryStringSettings.Add(new QueryStringParameter("sort", TypeCode.String, "sort"));
		QueryStringSettings.Add(new QueryStringParameter("dir", TypeCode.String, "dir"));
		QueryStringSettings.Add(new QueryStringParameter("pgsz", TypeCode.Int32, "pgsz"));
		QueryStringSettings.Add(new QueryStringParameter("pgidx", TypeCode.Int32, "pgidx"));
		QueryStringSettings.Add(new QueryStringParameter("lvn", TypeCode.String, "lvn"));
	}

	public virtual void Execute()
	{
	}

	internal bool EnsureCachedObjectList(Toolbar toolbar)
	{
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		return null != CachedObjectListControl;
	}

	public virtual void Configure(SMObjectList objectlist)
	{
		if (objectlist == null)
		{
			return;
		}
		CachedObjectListControl = objectlist;
		CommonUtilities.ConfirmNotNull(objectlist.Page, "objectList.Page");
		objectlist.DataSource.SortExpression = objectlist.SortExpression;
		objectlist.DataSource.SortDirection = objectlist.SortDirection;
		objectlist.DataSource.IsConfigured = true;
		((GridView)(object)objectlist.ObjectGridView).PageSize = objectlist.PageSize;
		if (!objectlist.Page.IsPostBack)
		{
			QueryStringSettings.UpdateValues(HttpContext.Current, objectlist);
			IOrderedDictionary values = QueryStringSettings.GetValues(HttpContext.Current, objectlist);
			int num = 0;
			try
			{
				num = Convert.ToInt32(values["pgsz"], CultureInfo.InvariantCulture);
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(946305121u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtState.Configure: Invalid page size in query parm: {0} because '{1}'", num, ex.Message);
				num = -1;
			}
			catch (OverflowException ex2)
			{
				ULS.SendTraceTag(946305122u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtState.Configure: Invalid page size in query parm: {0} because '{1}'", num, ex2.Message);
				num = -1;
			}
			if (num > 0)
			{
				objectlist.PageSize = num;
				((GridView)(object)objectlist.ObjectGridView).PageSize = objectlist.PageSize;
			}
			try
			{
				num = Convert.ToInt32(values["pgidx"], CultureInfo.InvariantCulture);
			}
			catch (FormatException ex3)
			{
				ULS.SendTraceTag(946305123u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtState.Configure: Invalid page index in query parm: {0} because '{1}'", num, ex3.Message);
				num = -1;
			}
			catch (OverflowException ex4)
			{
				ULS.SendTraceTag(946305124u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtState.Configure: Invalid page index in query parm: {0} because '{1}'", num, ex4.Message);
				num = -1;
			}
			if (num > 0)
			{
				objectlist.PageIndex = num;
			}
			if (!string.IsNullOrEmpty(values["sort"] as string))
			{
				string sortExpression = values["sort"] as string;
				objectlist.SortExpression = sortExpression;
				objectlist.DataSource.SortExpression = objectlist.SortExpression;
			}
			if (!string.IsNullOrEmpty(values["dir"] as string))
			{
				string strA = values["dir"] as string;
				if (string.Compare(strA, "ASC", StringComparison.OrdinalIgnoreCase) == 0)
				{
					objectlist.SortDirection = "ASC";
					objectlist.DataSource.SortDirection = "ASC";
				}
				else if (string.Compare(strA, "DESC", StringComparison.OrdinalIgnoreCase) == 0)
				{
					objectlist.SortDirection = "DESC";
					objectlist.DataSource.SortDirection = "DESC";
				}
			}
			if (!string.IsNullOrEmpty(values["lvn"] as string))
			{
				string text = values["lvn"] as string;
				objectlist.ListViewName = SPHttpUtility.HtmlEncode(text);
			}
		}
		objectlist.IsConfigured = true;
	}

	private static void AddToQueryDictionary(ToolbarViewSelectionDropdown viewsdd)
	{
		if (viewsdd == null)
		{
			return;
		}
		Dictionary<string, ListItem> smtReports = SiteManagerUtils.GetSmtReports();
		if (smtReports == null)
		{
			return;
		}
		foreach (string key in smtReports.Keys)
		{
			viewsdd.AddQueryView(key, smtReports[key]);
		}
	}

	protected static void AddBoundField(GridView grid, string internalname, string externalname, SmtColumnDefinitionCollection columns)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected I4, but got Unknown
		CommonUtilities.ConfirmNotNull(grid, "grid");
		BoundField boundField = new BoundField();
		boundField.HeaderText = externalname;
		boundField.DataField = internalname;
		boundField.HtmlEncode = false;
		if (columns.IsSortable(externalname))
		{
			boundField.SortExpression = internalname;
		}
		SPFieldType columnType = columns.GetColumnType(externalname);
		switch (columnType - 1)
		{
		default:
			switch (columnType - 9)
			{
			case 0:
			case 1:
				break;
			default:
				goto end_IL_0041;
			}
			goto case 0;
		case 0:
		case 4:
			boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
			break;
		case 1:
			boundField.HtmlEncode = true;
			break;
		case 2:
		case 3:
			break;
			end_IL_0041:
			break;
		}
		boundField.NullDisplayText = string.Empty;
		boundField.ReadOnly = false;
		boundField.ShowHeader = true;
		boundField.FooterText = string.Empty;
		grid.Columns.Add(boundField);
	}

	protected virtual void HandleErrors(SMObjectList objlist, Exception ex)
	{
		objlist.DataSource.ErrorInfoMessage = ex.Message;
		ConfigureForErrorHandling(objlist);
	}

	protected static string NewListViewName(SMObjectList objlist)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (objlist == null)
		{
			return string.Empty;
		}
		SPList contextList = GetContextList(objlist);
		if (contextList == null)
		{
			return string.Empty;
		}
		string listViewName = objlist.ListViewName;
		if (!string.IsNullOrEmpty(listViewName) && contextList.Views != null)
		{
			foreach (SPView item in (SPBaseCollection)contextList.Views)
			{
				SPView val = item;
				if (string.Compare(val.Title, listViewName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return val.Title;
				}
			}
		}
		return contextList.DefaultView.Title;
	}

	protected static SPList GetContextList(SMObjectList objlist)
	{
		CommonUtilities.ConfirmNotNull(objlist, "objlist");
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(objlist.SiteContext, objlist.SmtContext);
		SPList result = null;
		if (objectSerializer.Type == "SPFolder" || objectSerializer.Type == "SPList")
		{
			if (objectSerializer.Type == "SPFolder")
			{
				SPFolder folder = objectSerializer.Folder;
				if (Guid.Empty != folder.ContainingDocumentLibrary)
				{
					result = objectSerializer.Web.Lists[folder.ContainingDocumentLibrary];
				}
				else
				{
					try
					{
						_ = folder.ParentListId;
						result = folder.ParentWeb.Lists[folder.ParentListId];
					}
					catch (SPException)
					{
						result = null;
					}
				}
			}
			else
			{
				result = objectSerializer.List;
			}
		}
		return result;
	}

	public void ConfigureForErrorHandling(SMObjectList objectlist)
	{
		ULS.SendTraceTag(913275193u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtState.ConfigureErrorHandling");
		if (objectlist != null)
		{
			initToolbarForErrorHandling(objectlist.ObjectToolbar);
			InitGridViewForErrorHandling((GridView)(object)objectlist.ObjectGridView);
			objectlist.DataSource.ViewName = "ErrorInfoView";
		}
	}

	protected virtual void InitGridViewForErrorHandling(GridView grid)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Invalid comparison between Unknown and I4
		if (grid == null)
		{
			return;
		}
		grid.Columns.Clear();
		grid.AutoGenerateColumns = false;
		grid.AllowSorting = false;
		grid.AllowPaging = false;
		SMObjectList sMObjectList = ((CachedObjectListControl == null) ? (grid.Parent as SMObjectList) : CachedObjectListControl);
		if (sMObjectList == null)
		{
			return;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(sMObjectList.SiteContext, sMObjectList.SmtContext);
		if (objectSerializer == null)
		{
			return;
		}
		SmtErrorReportingColumnDefinitionCollection smtErrorReportingColumnDefinitionCollection = new SmtErrorReportingColumnDefinitionCollection();
		sMObjectList.DataSource.ColumnDefinitions = smtErrorReportingColumnDefinitionCollection;
		for (int i = sMObjectList.DataSource.ColumnDefinitions.MandatoryColumnCount; i < sMObjectList.DataSource.ColumnDefinitions.Count; i = checked(i + 1))
		{
			string text = sMObjectList.DataSource.ColumnDefinitions[i];
			string internalName = sMObjectList.DataSource.ColumnDefinitions.GetInternalName(text);
			BoundField boundField = new BoundField();
			boundField.HeaderText = text;
			boundField.DataField = internalName;
			boundField.SortExpression = internalName;
			boundField.NullDisplayText = string.Empty;
			boundField.ReadOnly = false;
			boundField.ShowHeader = true;
			boundField.FooterText = string.Empty;
			boundField.HtmlEncode = false;
			if ((int)smtErrorReportingColumnDefinitionCollection.GetColumnType(text) == 2)
			{
				boundField.HtmlEncode = true;
			}
			grid.Columns.Add(boundField);
		}
		for (int j = 1; j < grid.Columns.Count; j = checked(j + 1))
		{
			if (grid.Columns[j].HeaderText.Equals(Resources.GetString("SmtOLContainerTypeId")))
			{
				grid.Columns[j].Visible = false;
			}
			else if (grid.Columns[j].HeaderText.Equals("Category"))
			{
				grid.Columns[j].Visible = false;
			}
			else if (grid.Columns[j].HeaderText.Equals("EncodedID"))
			{
				grid.Columns[j].Visible = false;
			}
		}
		sMObjectList.IsConfigured = true;
	}

	private void initToolbarForErrorHandling(Toolbar toolbar)
	{
		if (toolbar == null || toolbar.Initialized)
		{
			return;
		}
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		SMObjectList cachedObjectListControl = CachedObjectListControl;
		if (cachedObjectListControl != null)
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(cachedObjectListControl.SiteContext, cachedObjectListControl.SmtContext);
			bool flag = false;
			if (objectSerializer.Type == "SPWeb" && objectSerializer.Web != null && objectSerializer.Web.IsRootWeb)
			{
				flag = true;
			}
			if (objectSerializer.Type == "Area" && objectSerializer.Area != null && objectSerializer.Area.Web.IsRootWeb)
			{
				flag = true;
			}
			if (!flag)
			{
				AddButton(toolbar, "Up");
			}
			if (string.IsNullOrEmpty(cachedObjectListControl.SourceParameter))
			{
				cachedObjectListControl.SourceParameter = cachedObjectListControl.SmtContextManager.BuildSourceQuery(cachedObjectListControl.SmtContext, smtContextExpanded: true);
			}
			AddButton(toolbar, "ViewSelection");
			toolbar.Visible = cachedObjectListControl.Visible;
			toolbar.Initialized = true;
		}
	}

	protected virtual int AddButton(Toolbar toolbar, string operation)
	{
		return AddButton(toolbar, operation, null);
	}

	protected virtual int AddButton(Toolbar toolbar, string operation, string script)
	{
		int result = -1;
		switch (operation)
		{
		case "NewItem":
			result = AddNewButton(toolbar, script);
			break;
		case "NewItemFolder":
			result = AddNewListItemDropdownButton(toolbar, script);
			break;
		case "NewContainer":
			result = AddNewContainerButton(toolbar, script);
			break;
		case "Up":
			result = AddUpButton(toolbar, script);
			break;
		case "DeleteItems":
			result = AddDeleteListItemsButton(toolbar, script);
			break;
		case "UpLoadFile":
			result = AddUpLoadButton(toolbar, script);
			break;
		case "ViewRelated":
			result = AddViewRelatedButton(toolbar, script);
			break;
		case "ViewSelection":
			result = AddViewSelectionButton(toolbar, script);
			break;
		case "SmtAction":
			result = AddActionButton(toolbar, script);
			break;
		case "Settings":
			result = AddSettingsButton(toolbar, script);
			break;
		}
		return result;
	}

	protected virtual int AddViewSelectionButton(Toolbar toolbar, string script)
	{
		ToolbarViewSelectionDropdown toolbarViewSelectionDropdown = CreateToolbarSelectionButton(toolbar, script);
		toolbarViewSelectionDropdown.EnableViewState = false;
		return toolbar.Add(toolbarViewSelectionDropdown);
	}

	protected virtual ToolbarViewSelectionDropdown CreateToolbarSelectionButton(Control toolbar, string script)
	{
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		SMObjectList cachedObjectListControl = CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(script))
		{
			script = string.Empty;
		}
		string smtContext = cachedObjectListControl.SmtContext;
		string currentView = cachedObjectListControl.CurrentView;
		string text = Resources.GetString("SmtViews");
		string accessKey = Resources.GetString("SmtOLViewMenuAccessKey");
		string width = "120px";
		ToolbarViewSelectionDropdown toolbarViewSelectionDropdown = new ToolbarViewSelectionDropdown(cachedObjectListControl.ID + "ViewSelection", currentView, text, accessKey, CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/blank.gif"), text, null, width, displayState: true, enabledState: true, smtContext, null, cachedObjectListControl);
		toolbarViewSelectionDropdown.CurrentView = cachedObjectListControl.CurrentView;
		if (cachedObjectListControl.Purpose.Equals("Structure") || cachedObjectListControl.Purpose.Equals("QueryResults"))
		{
			AddToQueryDictionary(toolbarViewSelectionDropdown);
		}
		toolbarViewSelectionDropdown.SourceParameter = cachedObjectListControl.SmtContextManager.BuildSourceQuery(cachedObjectListControl.SmtContext, smtContextExpanded: false);
		return toolbarViewSelectionDropdown;
	}

	protected virtual int AddActionButton(Toolbar toolbar, string script)
	{
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		SMObjectList cachedObjectListControl = CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return 0;
		}
		if (string.IsNullOrEmpty(script))
		{
			script = string.Empty;
		}
		string smtContext = cachedObjectListControl.SmtContext;
		string menuText = Resources.GetString("SmtActionTitle");
		string text = Resources.GetString("SmtActionTitle");
		string accessKey = Resources.GetString("SmtOLActionMenuAccessKey");
		string width = "120px";
		ToolbarActionDropdown toolbarActionDropdown = new ToolbarActionDropdown(cachedObjectListControl.ID + "Action", menuText, text, accessKey, null, text, null, width, displayState: true, enabledState: true, smtContext, cachedObjectListControl.UniqueID, objectlistSelectionMode);
		toolbarActionDropdown.EnableViewState = false;
		toolbarActionDropdown.IncludeModerationOperations = AllowsModerationOperations;
		toolbarActionDropdown.IncludeDocumentOperations = AllowsDocumentOperations;
		toolbarActionDropdown.IncludeVersionOperations = AllowsVersionOperations;
		toolbarActionDropdown.IsWorkflowEnabled = IsWorkflowEnabled;
		foreach (ToolBarDropDownItem actionItem in ActionItems)
		{
			toolbarActionDropdown.AddActionItem(actionItem);
		}
		ActionItems.Clear();
		toolbarActionDropdown.NavigateRelativeUrl = cachedObjectListControl.SmtContextManager.BuildRelativeUrl(cachedObjectListControl.SmtContext, smtContextExpanded: false);
		toolbarActionDropdown.NavigateRelativeUrl = SPHttpUtility.UrlKeyValueDecode(toolbarActionDropdown.NavigateRelativeUrl);
		toolbarActionDropdown.SourceParameter = cachedObjectListControl.SmtContextManager.BuildSourceQuery(cachedObjectListControl.SmtContext, smtContextExpanded: true);
		return toolbar.Add(toolbarActionDropdown);
	}

	protected virtual int AddSettingsButton(Toolbar toolbar, string script)
	{
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		SMObjectList cachedObjectListControl = CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return 0;
		}
		if (string.IsNullOrEmpty(script))
		{
			script = string.Empty;
		}
		string smtContext = cachedObjectListControl.SmtContext;
		string menuText = Resources.GetString("SmtSettingsTitle");
		string text = Resources.GetString("SmtSettingsTitle");
		string empty = string.Empty;
		string width = "120px";
		ToolbarSettingsDropdown toolbarSettingsDropdown = new ToolbarSettingsDropdown(cachedObjectListControl.ID + "Settings", menuText, text, empty, null, text, null, width, displayState: true, enabledState: true, smtContext, cachedObjectListControl.UniqueID);
		toolbarSettingsDropdown.SourceParameter = cachedObjectListControl.SmtContextManager.BuildSourceQuery(cachedObjectListControl.SmtContext, smtContextExpanded: true);
		toolbarSettingsDropdown.LinkUrl = cachedObjectListControl.SmtContextManager.BuildRelativeUrl(cachedObjectListControl.SmtContext, smtContextExpanded: true);
		return toolbar.Add(toolbarSettingsDropdown);
	}

	protected virtual int AddUpButton(Toolbar toolbar, string script)
	{
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		SMObjectList cachedObjectListControl = CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return -1;
		}
		if (string.IsNullOrEmpty(script))
		{
			script = cachedObjectListControl.Page.ClientScript.GetPostBackEventReference(cachedObjectListControl, "Up" + cachedObjectListControl.CtlIdSeparator + cachedObjectListControl.SmtContext);
		}
		string menuText = Resources.GetString("SMUpCmd");
		string text = Resources.GetString("SMUpCmd");
		string accessKey = Resources.GetString("SmtOLUpButtonAccessKey");
		string width = "120px";
		ToolbarButton toolbarButton = new ToolbarButton(cachedObjectListControl.ID + "UpToParentButton", menuText, text, accessKey, CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/upfolder.gif"), text, null, width, displayState: true, enabledState: true, ToolbarButton.TriState.None);
		toolbarButton.AttachEvent("onclick", script);
		return toolbar.Add(toolbarButton);
	}

	protected virtual int AddUpLoadButton(Toolbar toolbar, string script)
	{
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		SMObjectList cachedObjectListControl = CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return -1;
		}
		if (string.IsNullOrEmpty(script))
		{
			script = string.Empty;
		}
		string smtContext = cachedObjectListControl.SmtContext;
		string menuText = Resources.GetString("SMNewCmd");
		string empty = string.Empty;
		string accessKey = Resources.GetString("SmtOLNewMenuAccessKey");
		string width = "120px";
		ToolbarDropdown toolbarDropdown = new ToolbarUploadDropdown(cachedObjectListControl.ID + "UploadFileNewFolder", menuText, empty, accessKey, null, empty, null, width, displayState: true, enabledState: true, smtContext, null);
		toolbarDropdown.SourceParameter = cachedObjectListControl.SmtContextManager.BuildSourceQuery(cachedObjectListControl.SmtContext, smtContextExpanded: true, useRelativeUrl: false);
		return toolbar.Add(toolbarDropdown);
	}

	protected virtual int AddNewButton(Toolbar toolbar, string script)
	{
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		SMObjectList cachedObjectListControl = CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return -1;
		}
		if (string.IsNullOrEmpty(script))
		{
			script = cachedObjectListControl.Page.ClientScript.GetPostBackEventReference(cachedObjectListControl, "NewItem");
		}
		string menuText = Resources.GetString("SMNewCmd");
		string empty = string.Empty;
		string accessKey = Resources.GetString("SmtOLNewMenuAccessKey");
		string width = "120px";
		ToolbarButton toolbarButton = new ToolbarButton("NewItem", menuText, empty, accessKey, "", empty, null, width, displayState: true, enabledState: true, ToolbarButton.TriState.None);
		toolbarButton.AttachEvent("onclick", script);
		return toolbar.Add(toolbarButton);
	}

	protected virtual int AddNewListItemDropdownButton(Toolbar toolbar, string script)
	{
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		SMObjectList cachedObjectListControl = CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return -1;
		}
		if (string.IsNullOrEmpty(script))
		{
			script = cachedObjectListControl.Page.ClientScript.GetPostBackEventReference(cachedObjectListControl, "NewItem");
		}
		string menuText = Resources.GetString("SMNewCmd");
		string empty = string.Empty;
		string accessKey = Resources.GetString("SmtOLNewMenuAccessKey");
		string width = "120px";
		ToolbarDropdown toolbarDropdown = new ToolbarNewListItemDropdown("NewItem", menuText, empty, accessKey, null, empty, null, width, displayState: true, enabledState: false, cachedObjectListControl.SmtContext, null);
		toolbarDropdown.SourceParameter = cachedObjectListControl.SmtContextManager.BuildSourceQuery(cachedObjectListControl.SmtContext, smtContextExpanded: true);
		return toolbar.Add(toolbarDropdown);
	}

	protected virtual int AddNewContainerButton(Toolbar toolbar, string script)
	{
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		SMObjectList cachedObjectListControl = CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return -1;
		}
		script = null;
		string menuText = Resources.GetString("SMNewCmd");
		string empty = string.Empty;
		string accessKey = Resources.GetString("SmtOLNewMenuAccessKey");
		string width = "120px";
		ToolbarDropdown toolbarDropdown = null;
		toolbarDropdown = new ToolbarSiteDropdown("NewContainer", menuText, empty, accessKey, "", empty, null, width, displayState: true, enabledState: false, cachedObjectListControl.SmtContext, null);
		toolbarDropdown.SourceParameter = cachedObjectListControl.SmtContextManager.BuildSourceQuery(cachedObjectListControl.SmtContext, smtContextExpanded: true);
		return toolbar.Add(toolbarDropdown);
	}

	protected virtual int AddDeleteListItemsButton(Toolbar toolbar, string script)
	{
		if (!(toolbar.Parent is SMObjectList sMObjectList))
		{
			return -1;
		}
		if (string.IsNullOrEmpty(script))
		{
			script = "SmtDelete(null, '" + objectlistSelectionMode + "')";
		}
		string menuText = Resources.GetString("SmtDeleteTitle");
		string empty = string.Empty;
		string accessKey = Resources.GetString("SmtDeleteTitle").Substring(0, 1);
		string width = "120px";
		string id = sMObjectList.ID + "Delete";
		ToolbarButton toolbarButton = new ToolbarButton(id, menuText, empty, accessKey, SMObjectList.IconDisabled, empty, null, width, displayState: true, enabledState: false, ToolbarButton.TriState.None);
		toolbarButton.AttachEvent("onclick", script);
		return toolbar.Add(toolbarButton);
	}

	protected virtual int AddViewRelatedButton(Toolbar toolbar, string script)
	{
		if (CachedObjectListControl == null)
		{
			CachedObjectListControl = toolbar.Parent as SMObjectList;
		}
		SMObjectList cachedObjectListControl = CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return -1;
		}
		if (string.IsNullOrEmpty(script))
		{
			script = "ToggleViewRelatedMode();\n" + cachedObjectListControl.Page.ClientScript.GetPostBackEventReference(cachedObjectListControl, "");
		}
		string id = cachedObjectListControl.ID + "ViewRelated";
		string menuText = (cachedObjectListControl.IsParentPageInRelatedMode ? Resources.GetString("HideViewRelated") : Resources.GetString("ShowViewRelated"));
		string empty = string.Empty;
		string accessKey = Resources.GetString("SmtOLRelatedResourcesButtonAccessKey");
		string width = "120px";
		ToolbarButton toolbarButton = new ToolbarButton(id, menuText, empty, accessKey, null, empty, null, width, displayState: true, enabledState: true, ToolbarButton.TriState.None);
		toolbarButton.AttachEvent("onclick", script);
		return toolbar.Add(toolbarButton);
	}

	protected virtual void InitGridView(GridView grid)
	{
		if (!(grid.Parent is SMObjectList sMObjectList))
		{
			return;
		}
		ArrayList arrayList = new ArrayList();
		arrayList.Add("EncodedID");
		grid.Columns.Clear();
		grid.AutoGenerateColumns = false;
		grid.AllowSorting = true;
		grid.AllowPaging = true;
		if (sMObjectList.PageSize > SMObjectList.MaxPageSize)
		{
			grid.AllowPaging = false;
		}
		foreach (string item in arrayList)
		{
			if (item.Equals("EncodedID") && "AssetPicker" != sMObjectList.Purpose)
			{
				bool flag = sMObjectList.IsParentPageInRelatedMode && sMObjectList.SecondaryPurpose == "SmtViewRelatedSource";
				SmtButtonField smtButtonField = new SmtButtonField(flag, sMObjectList);
				smtButtonField.DataField = item;
				smtButtonField.HtmlEncode = false;
				if (!string.IsNullOrEmpty(SelectionFormatMask))
				{
					smtButtonField.DataFormatString = SelectionFormatMask;
				}
				if (hideHeaderFormatMask)
				{
					smtButtonField.HeaderText = string.Empty;
				}
				if (flag)
				{
					smtButtonField.CtlParams.Add(new ControlParameter("CheckedRadioButton", sMObjectList.ID, "ViewRelatedMasterPivot"));
				}
				smtButtonField.SortExpression = "";
				smtButtonField.HtmlEncode = false;
				grid.Columns.Add(smtButtonField);
				continue;
			}
			BoundField boundField = new BoundField();
			boundField.HeaderText = item;
			boundField.DataField = item;
			boundField.NullDisplayText = string.Empty;
			boundField.ReadOnly = false;
			boundField.ShowHeader = true;
			boundField.FooterText = string.Empty;
			boundField.SortExpression = item;
			boundField.HtmlEncode = false;
			if (item.Equals("EncodedID"))
			{
				boundField.SortExpression = "";
				if (!string.IsNullOrEmpty(SelectionFormatMask))
				{
					boundField.DataFormatString = SelectionFormatMask;
				}
				if (hideHeaderFormatMask)
				{
					boundField.HeaderText = string.Empty;
					boundField.HeaderStyle.CssClass = "ms-assetpicker-hide";
					boundField.ItemStyle.CssClass = "ms-assetpicker-hide";
				}
			}
			if (item.Equals("Category"))
			{
				boundField.Visible = false;
			}
			else if (item.Equals("TypeId"))
			{
				boundField.Visible = false;
			}
			boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
			grid.Columns.Add(boundField);
		}
	}

	protected virtual void InitGridViewStyle(GridView grid)
	{
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected I4, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected I4, but got Unknown
		CommonUtilities.ConfirmNotNull(grid, "grid");
		SMObjectList sMObjectList = ((CachedObjectListControl == null) ? (grid.Parent as SMObjectList) : CachedObjectListControl);
		if (sMObjectList == null)
		{
			return;
		}
		grid.AutoGenerateSelectButton = false;
		grid.EnableSortingAndPagingCallbacks = false;
		grid.CellSpacing = 0;
		grid.CellPadding = 1;
		grid.GridLines = GridLines.None;
		grid.BorderWidth = new Unit(0.0, UnitType.Pixel);
		grid.BorderStyle = BorderStyle.None;
		grid.Width = new Unit(100.0, UnitType.Percentage);
		grid.Visible = sMObjectList.Visible;
		PagerSettings pagerSettings = grid.PagerSettings;
		pagerSettings.Mode = PagerButtons.NextPreviousFirstLast;
		pagerSettings.Position = PagerPosition.Top;
		pagerSettings.NextPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plplay1.gif");
		pagerSettings.NextPageText = Resources.GetString("SmtNextPageText");
		pagerSettings.PreviousPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plplayr1.gif");
		pagerSettings.PreviousPageText = Resources.GetString("SmtPrevPageText");
		pagerSettings.FirstPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plprev1.gif");
		pagerSettings.FirstPageText = Resources.GetString("SmtFirstPageText");
		pagerSettings.LastPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plnext1.gif");
		pagerSettings.LastPageText = Resources.GetString("SmtLastPageText");
		grid.ShowHeader = true;
		grid.HeaderStyle.CssClass = sMObjectList.HeaderCssClass;
		grid.HeaderStyle.Wrap = false;
		grid.RowStyle.CssClass = sMObjectList.DetailCssClass;
		grid.AlternatingRowStyle.BackColor = Color.FromArgb(Convert.ToInt32("f9f9fc", 16));
		grid.AlternatingRowStyle.CssClass = sMObjectList.DetailCssClass;
		grid.ShowFooter = false;
		foreach (DataControlField column in grid.Columns)
		{
			if (column is BoundField boundField)
			{
				boundField.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
				boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
				if (boundField.DataField.Equals("EncodedID"))
				{
					boundField.ItemStyle.Width = new Unit(5.0, UnitType.Pixel);
					boundField.HeaderStyle.Width = new Unit(5.0, UnitType.Pixel);
				}
				SPFieldType columnType = sMObjectList.DataSource.ColumnDefinitions.GetColumnType(boundField.HeaderText);
				SPFieldType val = columnType;
				switch (val - 1)
				{
				default:
					switch (val - 19)
					{
					case 1:
						break;
					case 0:
						goto IL_036f;
					default:
						goto IL_0388;
					}
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
				case 8:
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
				case 0:
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
				case 9:
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
				case 4:
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
				case 6:
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
				case 3:
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
				case 11:
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
				case 5:
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
				case 1:
				case 2:
				case 7:
				case 10:
					goto IL_0388;
					IL_0388:
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
					IL_036f:
					boundField.ItemStyle.HorizontalAlign = ((!IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
					break;
				}
			}
			if (column is TemplateField templateField)
			{
				templateField.ItemStyle.Width = new Unit(50.0, UnitType.Pixel);
				templateField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
			}
		}
	}
}
