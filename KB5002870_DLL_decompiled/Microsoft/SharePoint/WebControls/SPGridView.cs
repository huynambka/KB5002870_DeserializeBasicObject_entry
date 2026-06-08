using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPGridView : GridView, ICallbackEventHandler, IPostBackEventHandler
{
	public const string CallbackArgumentPrefix = "__SPGridView__;";

	public const string PostbackArgumentPrefix = "__SPGridView__;";

	public const string PostbackSortCommand = "__Sort__;";

	public const string PostbackSortCommandAscending = "ASC;";

	public const string PostbackSortCommandDescending = "DESC;";

	public const string PostbackFilterCommand = "__Filter__;";

	public const string PostbackFilterCommandClear = "__ClearFilter__";

	private const string FilterMenuTemplateId = "SPGridViewFilterMenuTemplate";

	private static readonly string SortAscendingImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/sortup.gif";

	private static readonly string SortDescendingImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/sortdown.gif";

	private string previousGroupFieldValue;

	private SPMenuField groupMenu = new SPMenuField();

	private bool groupColumnWasAdded;

	protected int m_LowestDataItemIndex = -1;

	protected int m_HighestDataItemIndex = -1;

	private bool dataBoundHasBeenRaised;

	private bool firstHeaderRowHasBeenRendered;

	private string _eventArgument;

	private string callbackFilterDataFieldName;

	private string callbackFilterResults;

	[Category("Behavior")]
	[DefaultValue(false)]
	public bool AllowFiltering
	{
		get
		{
			object obj = ViewState["AllowFiltering"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["AllowFiltering"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue(false)]
	public string FilterDataFields
	{
		get
		{
			return ViewState["FilterDataFields"] as string;
		}
		set
		{
			ViewState["FilterDataFields"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue(false)]
	public bool FilteringIsCaseSensitive
	{
		get
		{
			object obj = ViewState["FilteringIsCaseSensitive"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["FilteringIsCaseSensitive"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public string FilteredDataSourcePropertyName
	{
		get
		{
			return ViewState["FilteredPropertyName"] as string;
		}
		set
		{
			ViewState["FilteredPropertyName"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue("{0}")]
	public string FilteredDataSourcePropertyFormat
	{
		get
		{
			if (ViewState["FilteredDataSourcePropertyFormat"] is string result)
			{
				return result;
			}
			return "{0}";
		}
		set
		{
			ViewState["FilteredDataSourcePropertyFormat"] = value;
		}
	}

	public string FilterFieldName
	{
		get
		{
			if (ViewState["FilterFieldName"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
	}

	public string FilterFieldValue
	{
		get
		{
			if (ViewState["FilterFieldValue"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
	}

	[Category("Behavior")]
	[DefaultValue(false)]
	public bool AllowGrouping
	{
		get
		{
			object obj = ViewState["AllowGrouping"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["AllowGrouping"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue(false)]
	public bool AllowGroupCollapse
	{
		get
		{
			object obj = ViewState["AllowGroupCollapse"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["AllowGroupCollapse"] = value;
		}
	}

	public string GroupField
	{
		get
		{
			return ViewState["GroupField"] as string;
		}
		set
		{
			ViewState["GroupField"] = value;
		}
	}

	public string GroupDisplayTextField
	{
		get
		{
			return ViewState["GroupDisplayTextField"] as string;
		}
		set
		{
			ViewState["GroupDisplayTextField"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue(true)]
	public bool DisplayGroupFieldName
	{
		get
		{
			object obj = ViewState["DisplayGroupFieldName"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return true;
		}
		set
		{
			ViewState["DisplayGroupFieldName"] = value;
		}
	}

	public string GroupFieldDisplayName
	{
		get
		{
			return ViewState["GroupFieldDisplayName"] as string;
		}
		set
		{
			ViewState["GroupFieldDisplayName"] = value;
		}
	}

	public string GroupImageUrlField
	{
		get
		{
			return ViewState["GroupImageUrlField"] as string;
		}
		set
		{
			ViewState["GroupImageUrlField"] = value;
		}
	}

	public string GroupImageDescriptionField
	{
		get
		{
			return ViewState["GroupImageDescriptionField"] as string;
		}
		set
		{
			ViewState["GroupImageDescriptionField"] = value;
		}
	}

	public string GroupDescriptionField
	{
		get
		{
			return ViewState["GroupDescriptionField"] as string;
		}
		set
		{
			ViewState["GroupDescriptionField"] = value;
		}
	}

	public string GroupColumnHeaderCssClass
	{
		get
		{
			return ViewState["GroupColumnHeaderCssClass"] as string;
		}
		set
		{
			ViewState["GroupColumnHeaderCssClass"] = value;
		}
	}

	public SPMenuField GroupMenu
	{
		get
		{
			return groupMenu;
		}
		set
		{
			groupMenu = value;
		}
	}

	public int LowestDataItemIndex => m_LowestDataItemIndex;

	public int HighestDataItemIndex => m_HighestDataItemIndex;

	public bool DataBoundHasBeenRaised
	{
		get
		{
			return dataBoundHasBeenRaised;
		}
		set
		{
			dataBoundHasBeenRaised = value;
		}
	}

	public string SortDirectionImageUrl
	{
		get
		{
			if (string.IsNullOrEmpty(SortExpression))
			{
				return string.Empty;
			}
			if (SortDirection == SortDirection.Ascending)
			{
				return SortAscendingImageUrl;
			}
			return SortDescendingImageUrl;
		}
	}

	internal bool FirstHeaderRowHasBeenRendered
	{
		get
		{
			return firstHeaderRowHasBeenRendered;
		}
		set
		{
			firstHeaderRowHasBeenRendered = value;
		}
	}

	public int PreviousPageIndex
	{
		get
		{
			if (ViewState["PreviousPageIndex"] == null)
			{
				return -1;
			}
			return (int)ViewState["PreviousPageIndex"];
		}
		internal set
		{
			ViewState["PreviousPageIndex"] = value;
		}
	}

	public override int PageIndex
	{
		get
		{
			return base.PageIndex;
		}
		set
		{
			int pageIndex = PageIndex;
			DataKeyArray dataKeys = DataKeys;
			base.PageIndex = value;
			if (pageIndex != PageIndex)
			{
				PreviousPageIndex = pageIndex;
				if (dataKeys == null || dataKeys.Count <= 0)
				{
					PreviousPageFirstRowDataKey = null;
					PreviousPageLastRowDataKey = null;
				}
				else
				{
					PreviousPageFirstRowDataKey = (string)dataKeys[0].Value;
					PreviousPageLastRowDataKey = (string)dataKeys[dataKeys.Count - 1].Value;
				}
				CalculateIndexOfItemsToShow();
			}
		}
	}

	public string PreviousPageFirstRowDataKey
	{
		get
		{
			if (ViewState["PreviousPageFirstRowDataKey"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		internal set
		{
			ViewState["PreviousPageFirstRowDataKey"] = value;
		}
	}

	public string PreviousPageLastRowDataKey
	{
		get
		{
			if (ViewState["PreviousPageLastRowDataKey"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		internal set
		{
			ViewState["PreviousPageLastRowDataKey"] = value;
		}
	}

	internal DataSourceView DataSourceView => GetData();

	private void SetFilterFieldName(string value)
	{
		ViewState["FilterFieldName"] = value;
	}

	private void SetFilterFieldValue(string value)
	{
		ViewState["FilterFieldValue"] = value;
	}

	public SPGridView()
	{
		EmptyDataText = SPHttpUtility.HtmlEncode(SPResource.GetString("SMGenericEmptyMessage"));
		base.AlternatingRowStyle.CssClass = "ms-alternating";
		GridLines = GridLines.None;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadControlState(object savedState)
	{
		object[] array = (object[])savedState;
		base.LoadControlState(array[0]);
		m_LowestDataItemIndex = (int)array[1];
		m_HighestDataItemIndex = (int)array[2];
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveControlState()
	{
		return new object[3]
		{
			base.SaveControlState(),
			m_LowestDataItemIndex,
			m_HighestDataItemIndex
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override int CreateChildControls(IEnumerable dataSource, bool dataBinding)
	{
		int num = base.CreateChildControls(dataSource, dataBinding);
		int i = -1;
		bool flag = false;
		if (num > 0 && AllowSorting && !string.IsNullOrEmpty(SortExpression))
		{
			for (i = 0; i < Columns.Count; i++)
			{
				DataControlField dataControlField = Columns[i];
				if (dataControlField != null && !string.IsNullOrEmpty(dataControlField.SortExpression) && dataControlField.SortExpression.ToLower(CultureInfo.CurrentCulture) == SortExpression.ToLower(CultureInfo.CurrentCulture))
				{
					break;
				}
			}
			if (i == Columns.Count)
			{
				i = -1;
			}
		}
		if (AllowFiltering && !string.IsNullOrEmpty(FilterDataFields))
		{
			bool useAsync = true;
			base.Attributes.Add("callbackEventReference", SPHttpUtility.NoEncode(Page.ClientScript.GetCallbackEventReference(this, "'__SPGridView__;__CALLBACKARGUMENT__'", "SPGridView_FilterCallbackHandler", "'__CALLBACKCONTEXT__'", "SPGridView_FilterCallbackErrorHandler", useAsync)));
			base.Attributes.Add("postbackEventReference", SPHttpUtility.NoEncode(Page.ClientScript.GetPostBackEventReference(this, "__SPGridView__;__Filter__;__POSTBACKARGUMENT__")));
			string[] array = FilterDataFields.Split(',');
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = array[j].Trim();
			}
			int num2 = 0;
			int num3 = 0;
			if (AllowGrouping)
			{
				num2 = 1;
				num3 = -1;
			}
			for (int k = num2; k < Math.Min(Columns.Count, array.Length - num3); k++)
			{
				DataControlField dataControlField2 = Columns[k];
				string text = array[k + num3];
				if (dataControlField2 == null || string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (FindControl("SPGridViewFilterMenuTemplate") == null)
				{
					MenuTemplate menuTemplate = new MenuTemplate();
					menuTemplate.ID = "SPGridViewFilterMenuTemplate";
					menuTemplate.CompactMode = true;
					Controls.Add(menuTemplate);
					menuTemplate.Controls.Add(new MenuItemTemplate(SPResource.GetString("VersionsSortAscending"), "/" + SPUtility.ContextLayoutsFolder + "/" + Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/images/sortazlang.gif", Page.ClientScript.GetPostBackEventReference(this, "__SPGridView__;__Sort__;ASC;%FIELDNAME%")));
					menuTemplate.Controls.Add(new MenuItemTemplate(SPResource.GetString("VersionsSortDescending"), "/" + SPUtility.ContextLayoutsFolder + "/" + Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/images/sortzalang.gif", Page.ClientScript.GetPostBackEventReference(this, "__SPGridView__;__Sort__;DESC;%FIELDNAME%")));
					menuTemplate.Controls.Add(new MenuSeparatorTemplate());
					MenuItemTemplate menuItemTemplate = new MenuItemTemplate(SPResource.GetString("ClearFilterFromField", "%FIELDDISPLAYNAME%"), "/" + SPUtility.ContextLayoutsFolder + "/images/filteroffdisabled.gif", Page.ClientScript.GetPostBackEventReference(this, "__SPGridView__;__Filter__;__ClearFilter__"));
					menuItemTemplate.Attributes["clearFilterItem"] = "true";
					menuTemplate.Controls.Add(menuItemTemplate);
				}
				if (HeaderRow != null)
				{
					Menu menu = new Menu(dataControlField2.HeaderText);
					DataControlFieldHeaderCell dataControlFieldHeaderCell = (DataControlFieldHeaderCell)HeaderRow.Cells[k];
					for (int l = 0; l < dataControlFieldHeaderCell.Controls.Count; l++)
					{
						Control control = dataControlFieldHeaderCell.Controls[l];
						dataControlFieldHeaderCell.Controls.Remove(control);
						menu.Controls.Add(control);
					}
					dataControlFieldHeaderCell.Controls.Add(menu);
					dataControlFieldHeaderCell.CssClass = "ms-vh2";
					menu.SuppressBubbleIfPostback = true;
					menu.CancelOnclickEvent = false;
					menu.UseMaximumWidth = true;
					menu.TemplateId = "SPGridViewFilterMenuTemplate";
					menu.ID = SPUtility.GetUniqueControlId("SPGridViewMenu");
					menu.TokenNamesAndValues.Add("FIELDDISPLAYNAME", SPHttpUtility.NoEncode(dataControlField2.HeaderText));
					menu.TokenNamesAndValues.Add("FIELDNAME", SPHttpUtility.NoEncode(text));
					menu.ClientOnClickPreMenuOpen = "SPGridView_FilterPreMenuOpen('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "', '%TEMPLATECLIENTID%', '%MENUCLIENTID%', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "', event); ";
					if (i == k + num3)
					{
						menu.RightImageUrl = SortDirectionImageUrl;
						menu.ImageTextSpacing = new Unit("2px", CultureInfo.InvariantCulture);
						flag = true;
					}
				}
			}
		}
		if (i >= 0 && i < Columns.Count && !flag)
		{
			DataControlFieldHeaderCell dataControlFieldHeaderCell2 = (DataControlFieldHeaderCell)HeaderRow.Cells[i];
			Image image = new Image();
			image.ImageUrl = SortDirectionImageUrl;
			image.Style[HtmlTextWriterStyle.MarginLeft] = "2px";
			dataControlFieldHeaderCell2.Controls.Add(image);
		}
		return num;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs args)
	{
		Page.RegisterRequiresControlState(this);
		base.OnInit(args);
		PagerTemplate = new TemplateBuilder();
		if (AutoGenerateColumns)
		{
			throw new InvalidOperationException(SPResource.GetString("AutoGenerateColumnsIsNotAllowed"));
		}
		CssClass = "ms-listviewtable";
		BorderStyle = BorderStyle.None;
		GridLines = GridLines.None;
		Width = new Unit(100.0, UnitType.Percentage);
		if (base.SelectedRowStyle.CssClass.Length <= 0)
		{
			base.SelectedRowStyle.CssClass = "ms-selectednav";
			base.SelectedRowStyle.Font.Bold = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		ScriptLink.Register(this, Page, "spgridview.js", localizable: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		Render(writer, !base.DesignMode);
	}

	private void Render(HtmlTextWriter writer, bool renderPanel)
	{
		if (Page != null)
		{
			Page.VerifyRenderingInServerForm(this);
		}
		PrepareControlHierarchy();
		if (renderPanel)
		{
			string clientID = ClientID;
			if (clientID == null)
			{
				throw new HttpException(SPHttpUtility.HtmlEncode(SPResource.GetString("SPGridViewMustHaveClientId")));
			}
			StringBuilder stringBuilder = new StringBuilder("__gv", clientID.Length + 9);
			stringBuilder.Append(clientID);
			stringBuilder.Append("__div");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, SPHttpUtility.HtmlEncode(stringBuilder.ToString()), fEncode: false);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
		}
		RenderContents(writer);
		if (renderPanel)
		{
			writer.RenderEndTag();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override GridViewRow CreateRow(int rowIndex, int dataSourceIndex, DataControlRowType rowType, DataControlRowState rowState)
	{
		return new SPGridViewRow(rowIndex, dataSourceIndex, rowType, rowState, this, null);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnRowCreated(GridViewRowEventArgs args)
	{
		base.OnRowCreated(args);
		if (args.Row.RowType == DataControlRowType.Header)
		{
			args.Row.CssClass = "ms-viewheadertr";
		}
		else if (args.Row.RowType == DataControlRowType.DataRow)
		{
			if (AllowGrouping)
			{
				object propertyValue = DataBinder.GetPropertyValue(args.Row.DataItem, GroupField);
				string text = string.Empty;
				if (propertyValue != null)
				{
					text = propertyValue.ToString();
				}
				string valueToEncode = text;
				string valueToEncode2 = GroupField;
				if (!string.IsNullOrEmpty(GroupDisplayTextField))
				{
					propertyValue = DataBinder.GetPropertyValue(args.Row.DataItem, GroupDisplayTextField);
					valueToEncode = ((propertyValue == null) ? string.Empty : propertyValue.ToString());
					valueToEncode2 = GroupDisplayTextField;
				}
				if ((previousGroupFieldValue == null || text != previousGroupFieldValue) && args.Row is SPGridViewRow sPGridViewRow)
				{
					if (DisplayGroupFieldName)
					{
						if (!string.IsNullOrEmpty(GroupFieldDisplayName))
						{
							sPGridViewRow.HeaderText = SPHttpUtility.NoEncode(GroupFieldDisplayName);
						}
						else
						{
							sPGridViewRow.HeaderText = SPHttpUtility.NoEncode(valueToEncode2);
						}
						sPGridViewRow.HeaderText = sPGridViewRow.HeaderText + " : " + SPHttpUtility.NoEncode(valueToEncode);
					}
					else
					{
						sPGridViewRow.HeaderText = SPHttpUtility.NoEncode(valueToEncode);
					}
					if (!string.IsNullOrEmpty(GroupImageUrlField))
					{
						propertyValue = DataBinder.GetPropertyValue(args.Row.DataItem, GroupImageUrlField);
						sPGridViewRow.HeaderImageUrl = ((propertyValue != null) ? propertyValue.ToString() : string.Empty);
					}
					if (!string.IsNullOrEmpty(GroupImageDescriptionField))
					{
						propertyValue = DataBinder.GetPropertyValue(args.Row.DataItem, GroupImageDescriptionField);
						sPGridViewRow.HeaderImageDescription = ((propertyValue != null) ? propertyValue.ToString() : string.Empty);
					}
					if (!string.IsNullOrEmpty(GroupDescriptionField))
					{
						propertyValue = DataBinder.GetPropertyValue(args.Row.DataItem, GroupDescriptionField);
						sPGridViewRow.HeaderDescription = ((propertyValue != null) ? propertyValue.ToString() : string.Empty);
					}
					previousGroupFieldValue = text;
				}
				TableCell tableCell = args.Row.Cells[0];
				if (tableCell.Controls[0] is Menu menu)
				{
					menu.Visible = false;
				}
				Literal literal = new Literal();
				literal.Text = "<img src='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif' width='20' height='1' alt='' />";
				tableCell.Controls.Add(literal);
				tableCell.Width = new Unit("20px", CultureInfo.InvariantCulture);
			}
			else if (groupColumnWasAdded)
			{
				args.Row.Cells.RemoveAt(0);
			}
		}
		ULS.SendTraceTag(943224693u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPGridView.OnRowCreated() - Row.RowType={0}, .RowState={1}, .RowIndex={2}, .DataItemIndex={3}", args.Row.RowType.ToString(), args.Row.RowState.ToString(), args.Row.RowIndex.ToString(CultureInfo.InvariantCulture), args.Row.DataItemIndex.ToString(CultureInfo.InvariantCulture));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnDataBinding(EventArgs arguments)
	{
		base.OnDataBinding(arguments);
		if (AllowGrouping && !groupColumnWasAdded)
		{
			groupColumnWasAdded = true;
			Columns.Insert(0, GroupMenu);
			if (!string.IsNullOrEmpty(GroupColumnHeaderCssClass))
			{
				Columns[0].HeaderStyle.CssClass = GroupColumnHeaderCssClass;
			}
			base.RequiresDataBinding = false;
		}
		foreach (DataControlField column in Columns)
		{
			if (string.IsNullOrEmpty(column.ItemStyle.CssClass))
			{
				column.ItemStyle.CssClass = "ms-vb2";
			}
			if (string.IsNullOrEmpty(column.HeaderStyle.CssClass))
			{
				column.HeaderStyle.CssClass = "ms-vh2";
			}
			ULS.SendTraceTag(943224694u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPGridView.OnDataBinding() - Column \"{0}\", type = {0}", column.HeaderText, column.GetType().ToString());
		}
		base.EmptyDataRowStyle.CssClass = "ms-vb2";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnDataBound(EventArgs args)
	{
		DataBoundHasBeenRaised = true;
		CalculateIndexOfItemsToShow();
		base.OnDataBound(args);
		ULS.SendTraceTag(943224695u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "{0}", "SPGridView.OnDataBound() - DataBound event has been raised");
	}

	private void CalculateIndexOfItemsToShow()
	{
		if (Rows.Count > 0)
		{
			m_LowestDataItemIndex = PageIndex * PageSize;
			m_HighestDataItemIndex = m_LowestDataItemIndex + Rows.Count - 1;
		}
		else
		{
			m_LowestDataItemIndex = -1;
			m_LowestDataItemIndex = -1;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RaiseCallbackEvent(string eventArgument)
	{
		_eventArgument = eventArgument;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GetCallbackResult()
	{
		return InvokeCallbackEvent(_eventArgument);
	}

	protected string InvokeCallbackEvent(string eventArgument)
	{
		string valueAfterPrefix = SPStringUtility.GetValueAfterPrefix(eventArgument, "__SPGridView__;");
		if (valueAfterPrefix == null)
		{
			base.RaiseCallbackEvent(eventArgument);
			return base.GetCallbackResult();
		}
		callbackFilterDataFieldName = valueAfterPrefix;
		if (string.IsNullOrEmpty(callbackFilterDataFieldName))
		{
			return "SPGridView's RaiseCallbackEvent method was passed an empty data field name.";
		}
		DataSourceView data = GetData();
		DataSourceSelectArguments dataSourceSelectArguments = new DataSourceSelectArguments();
		dataSourceSelectArguments.MaximumRows = 0;
		dataSourceSelectArguments.RetrieveTotalRowCount = false;
		dataSourceSelectArguments.StartRowIndex = 0;
		callbackFilterResults = null;
		data.Select(dataSourceSelectArguments, OnDataSourceViewSelectCallback);
		return callbackFilterResults;
	}

	private void OnDataSourceViewSelectCallback(IEnumerable data)
	{
		SortedList<string, string> sortedList = new SortedList<string, string>();
		IEnumerator enumerator = data.GetEnumerator();
		while (enumerator.MoveNext())
		{
			object current = enumerator.Current;
			DataBinder.GetPropertyValue(current, callbackFilterDataFieldName);
			string propertyValue = DataBoundFieldHelpers.GetPropertyValue(current, callbackFilterDataFieldName, null, isDesignMode: false, htmlEncode: false);
			if (!sortedList.ContainsKey(propertyValue))
			{
				sortedList.Add(propertyValue, propertyValue);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> item in sortedList)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(";");
			}
			stringBuilder.Append(item.Value.Replace("%", "%25").Replace(";", "%3b"));
		}
		callbackFilterResults = stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RaisePostBackEvent(string eventArgument)
	{
		RaisePostBackEventInternal(eventArgument);
	}

	protected void RaisePostBackEventInternal(string eventArgument)
	{
		string valueAfterPrefix = SPStringUtility.GetValueAfterPrefix(eventArgument, "__SPGridView__;");
		if (valueAfterPrefix == null)
		{
			base.RaisePostBackEvent(eventArgument);
			return;
		}
		string valueAfterPrefix2 = SPStringUtility.GetValueAfterPrefix(valueAfterPrefix, "__Sort__;");
		if (valueAfterPrefix2 != null)
		{
			DoSortPostBackEventProcessing(valueAfterPrefix2);
			return;
		}
		valueAfterPrefix2 = SPStringUtility.GetValueAfterPrefix(valueAfterPrefix, "__Filter__;");
		if (valueAfterPrefix2 != null)
		{
			DoFilterPostBackEventProcessing(valueAfterPrefix2);
		}
	}

	protected void DoSortPostBackEventProcessing(string sortData)
	{
		SortDirection sortDirection = SortDirection.Ascending;
		string valueAfterPrefix = SPStringUtility.GetValueAfterPrefix(sortData, "ASC;");
		if (valueAfterPrefix != null)
		{
			sortDirection = SortDirection.Ascending;
		}
		else
		{
			valueAfterPrefix = SPStringUtility.GetValueAfterPrefix(sortData, "DESC;");
			if (valueAfterPrefix != null)
			{
				sortDirection = SortDirection.Descending;
			}
		}
		if (string.IsNullOrEmpty(valueAfterPrefix))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("InvalidSPGridViewCallbackParameterExceptionMessage"), new object[1] { sortData }));
		}
		Sort(valueAfterPrefix, sortDirection);
	}

	protected void DoFilterPostBackEventProcessing(string filterData)
	{
		string value;
		if (filterData == "__ClearFilter__")
		{
			value = string.Empty;
			SetFilterFieldName(string.Empty);
			SetFilterFieldValue(string.Empty);
		}
		else
		{
			string[] array = filterData.Split(';');
			string text = array[0];
			string text2 = array[1].Replace("%3b", ";").Replace("%25", "%");
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			SetFilterFieldName(text);
			SetFilterFieldValue(text2);
			value = string.Format(CultureInfo.CurrentUICulture, FilteredDataSourcePropertyFormat, new object[2] { text2, text });
		}
		base.Attributes.Add("filterFieldName", FilterFieldName);
		base.Attributes.Add("filterFieldValue", FilterFieldValue);
		if (!(Menu.FindControlByWalking(NamingContainer, DataSourceID) is DataSourceControl dataSourceControl))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, "ERROR: Couldn't find the specified data source control: {0}", new object[1] { DataSourceID }));
		}
		PropertyInfo[] properties = dataSourceControl.GetType().GetProperties();
		if (!string.IsNullOrEmpty(FilteredDataSourcePropertyName))
		{
			PropertyInfo propertyInfo = DataBoundFieldHelpers.GetPropertyInfo(properties, FilteredDataSourcePropertyName);
			if (propertyInfo == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, "ERROR: The data source does not contain a property with the name specified by the FilteredDataSourcePropertyName property: {0}", new object[1] { FilteredDataSourcePropertyName }));
			}
			propertyInfo.SetValue(dataSourceControl, value, null);
		}
		base.RequiresDataBinding = true;
	}
}
