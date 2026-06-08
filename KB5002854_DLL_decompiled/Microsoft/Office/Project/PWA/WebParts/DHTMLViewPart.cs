using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class DHTMLViewPart : ViewPart
{
	public enum WebPartDurationFormat
	{
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_SECONDS")]
		Seconds = 1,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_MINUTES")]
		Minutes = 3,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_HOURS")]
		Hours = 5,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_DAYS")]
		Days = 7,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_WEEKS")]
		Weeks = 9,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_MONTHS")]
		Months = 11,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_QUARTERS")]
		Quarters = 13,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_YEARS")]
		Years = 15,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_DECADES")]
		Decades = 17
	}

	public enum WebPartWorkFormat
	{
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_SECONDS")]
		Seconds,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_MINUTES")]
		Minutes,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_HOURS")]
		Hours,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_DAYS")]
		Days,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_WEEKS")]
		Weeks,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_MONTHS")]
		Months,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_QUARTERS")]
		Quarters,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_YEARS")]
		Years,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_DECADES")]
		Decades
	}

	public enum WebPartDateFormat
	{
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_SHORTDATE")]
		ShortDate = 1,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_SHORTTIME")]
		ShortTime,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_SHORTDATETIME")]
		ShortDateTime,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_LONGDATE")]
		LongDate,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_LONGDATETIME")]
		LongDateTime,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_WEEKDAYMONTH")]
		WeekdayDayMonth,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_MONTHDAY")]
		MonthDay,
		[Resources("", "", "LIBRARY_DHTMLVIEWPART_ENUMTYPE_YEARMONTH")]
		YearMonth
	}

	protected int _ItemsPerPage = 30;

	protected string _GroupIndentWidth = "30px";

	protected DurationFormatType _DurationFormat = DurationFormatType.Days;

	protected WorkFormatType _WorkFormat = WorkFormatType.Days;

	protected DateFormatType _DateFormat = DateFormatType.ShortDate;

	protected XmlGridSortColumn _SortCol;

	public XmlGrid Grid { get; set; }

	[DefaultValue(30)]
	[Personalizable(PersonalizationScope.User)]
	[Resources("WEBPARTS_DHTMLVIEWPART_ITEMS_PER_PAGE_TEXT", "WEBPARTS_PWATOOLPART_PROP_PANE_TITLE_TEXT", "WEBPARTS_DHTMLVIEWPART_ITEMS_PER_PAGE_ALT")]
	[WebBrowsable(true)]
	public virtual int ItemsPerPage
	{
		get
		{
			return _ItemsPerPage;
		}
		set
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			if (value <= 0 || value > 999)
			{
				throw new WebPartPageUserException(PJUtility.GetLocalizedString("WEBPARTS_DHTMLVIEWPART_ITEMS_PER_PAGE_ERR"));
			}
			_ItemsPerPage = value;
			if (Grid != null)
			{
				Grid.PageSize = value;
			}
		}
	}

	[DefaultValue("30px")]
	[Personalizable(PersonalizationScope.User)]
	[Resources("WEBPARTS_DHTMLTOOLPART_GROUP_INDENT_WIDTH_TEXT", "WEBPARTS_PWATOOLPART_PROP_PANE_TITLE_TEXT", "WEBPARTS_DHTMLTOOLPART_GROUP_INDENT_WIDTH_TOOLTIP")]
	[WebBrowsable(true)]
	public virtual string GroupIndentWidth
	{
		get
		{
			return _GroupIndentWidth;
		}
		set
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				Unit groupIndentMargin = Unit.Parse(value, CultureInfo.InvariantCulture);
				if (Grid != null)
				{
					Grid.GridStructure.GroupIndentMargin = groupIndentMargin;
				}
				_GroupIndentWidth = groupIndentMargin.ToString();
			}
			catch (Exception ex)
			{
				throw new WebPartPageUserException(PJUtility.GetLocalizedString("WEBPARTS_DHTMLVIEWPART_GROUP_INDENT_WIDTH_ERR"), ex);
			}
		}
	}

	[DefaultValue(DurationFormatType.Days)]
	[Personalizable(PersonalizationScope.User)]
	[Resources("WEBPARTS_DHTMLTOOLPART_DURATION_FORMAT_TEXT", "WEBPARTS_PWATOOLPART_PROP_PANE_TITLE_TEXT", "WEBPARTS_DHTMLTOOLPART_DURATION_FORMAT_ALT")]
	[WebBrowsable(true)]
	public virtual WebPartDurationFormat DurationFormat
	{
		get
		{
			return (WebPartDurationFormat)_DurationFormat;
		}
		set
		{
			_DurationFormat = (DurationFormatType)value;
			if (Grid == null || Grid.GridStructure.Columns.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < Grid.GridStructure.Columns.Count; i++)
			{
				if (Grid.GridStructure.Columns[i] is XmlGridNumericColumn { DurationFormat: not DurationFormatType.Invalid } xmlGridNumericColumn)
				{
					xmlGridNumericColumn.DurationFormat = _DurationFormat;
				}
			}
		}
	}

	[DefaultValue(WorkFormatType.Days)]
	[Personalizable(PersonalizationScope.User)]
	[Resources("WEBPARTS_DHTMLVIEWPART_WORK_FORMAT_TEXT", "WEBPARTS_PWATOOLPART_PROP_PANE_TITLE_TEXT", "WEBPARTS_DHTMLVIEWPART_WORK_FORMAT_ALT")]
	[WebBrowsable(true)]
	public virtual WebPartWorkFormat WorkFormat
	{
		get
		{
			return (WebPartWorkFormat)_WorkFormat;
		}
		set
		{
			_WorkFormat = (WorkFormatType)value;
			if (Grid == null || Grid.GridStructure.Columns.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < Grid.GridStructure.Columns.Count; i++)
			{
				if (Grid.GridStructure.Columns[i] is XmlGridNumericColumn { WorkFormat: not WorkFormatType.Invalid } xmlGridNumericColumn)
				{
					xmlGridNumericColumn.WorkFormat = _WorkFormat;
				}
			}
		}
	}

	[DefaultValue(DateFormatType.ShortDate)]
	[Personalizable(PersonalizationScope.User)]
	[Resources("WEBPARTS_DHTMLTOOLPART_DATE_UNIT_TEXT", "WEBPARTS_PWATOOLPART_PROP_PANE_TITLE_TEXT", "WEBPARTS_DHTMLTOOLPART_DATE_UNIT_TOOLTIP")]
	[WebBrowsable(true)]
	public virtual WebPartDateFormat DateFormat
	{
		get
		{
			return (WebPartDateFormat)_DateFormat;
		}
		set
		{
			_DateFormat = (DateFormatType)value;
			if (Grid == null || Grid.GridStructure.Columns.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < Grid.GridStructure.Columns.Count; i++)
			{
				if (Grid.GridStructure.Columns[i] is XmlGridDateColumn xmlGridDateColumn)
				{
					xmlGridDateColumn.DateType = _DateFormat;
				}
			}
		}
	}

	[Browsable(false)]
	[DefaultValue(typeof(XmlGridSortColumn))]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public virtual XmlGridSortColumn SortCol
	{
		get
		{
			return _SortCol;
		}
		set
		{
			_SortCol = value;
		}
	}

	public override string GridClientId => Grid.ClientID;

	protected abstract void QueryViewData();

	protected virtual void PreGridInit()
	{
		Grid.GridStructure.GroupIndentMargin = Unit.Parse(_GroupIndentWidth, CultureInfo.InvariantCulture);
		Grid.AllowPaging = true;
		Grid.AllowSorting = true;
		Grid.PagerStyle.Mode = PagerMode.NumericPages;
		Grid.GridLines = GridLines.Both;
		Grid.IsDataCached = true;
		Grid.PageSize = _ItemsPerPage;
		Grid.SortCommand += GridSortChange;
	}

	protected virtual void InitGrid()
	{
		if (_ViewFields == null)
		{
			InitGridColumnsFromView();
		}
	}

	private void InitGridInternal()
	{
		Grid.GridStructure = new XmlGridStructure();
		PreGridInit();
		InitGrid();
	}

	protected virtual void InitGridColumnsFromView()
	{
		if (_ViewManager.Fields != null)
		{
			_ViewFields = new List<PWAViewReportField>(_ViewManager.Fields);
		}
		else
		{
			_ViewFields = new List<PWAViewReportField>();
		}
		foreach (PWAViewReportField viewField in _ViewFields)
		{
			if (!CreateGridColumn(viewField) && !string.IsNullOrEmpty(viewField.SQLName))
			{
				Grid.GridStructure.Columns.Add(_ViewManager.InitGridColumnFromViewField(viewField, _DurationFormat, _WorkFormat, _DateFormat));
			}
		}
		Grid.GridStructure.KeyColumn = KeyColumn;
		Grid.GridStructure.GroupDisplayColumn = GroupColumn;
		if (_SortCol != XmlGridSortColumn.Empty)
		{
			Grid.GridStructure.AddSortColumn(_SortCol);
		}
		else if (_ViewManager.SortBy != null)
		{
			Grid.GridStructure.AddSortColumn(_ViewManager.SortBy, (_ViewManager.SortByOrder != 0) ? ListSortDirection.Descending : ListSortDirection.Ascending);
		}
	}

	protected virtual bool CreateGridColumn(PWAViewReportField field)
	{
		return false;
	}

	private void btnPrint_ServerClick(object sender, CommandEventArgs e)
	{
		PrintGrid();
	}

	public virtual void PrintGrid()
	{
		Grid.GridRendering = new PrintGrid(((Part)(object)this).Title, PjContext);
	}

	private void GridSortChange(object source, DataGridSortCommandEventArgs e)
	{
		if (EnablePersonalization)
		{
			XmlGridSortColumn sortcol = default(XmlGridSortColumn);
			XmlGridColumn column = Grid.GridStructure.LookupColumnBySortExpression(e.SortExpression);
			if (Grid.GridStructure.IsSortedBy(column, ref sortcol))
			{
				sortcol.order = ((_SortCol.order == ListSortDirection.Ascending) ? ListSortDirection.Descending : ListSortDirection.Ascending);
			}
			else
			{
				sortcol.datasrc = e.SortExpression;
				sortcol.order = ListSortDirection.Ascending;
			}
			SortCol = sortcol;
			((WebPart)this).SaveProperties = true;
		}
	}

	public virtual string GetGridScript(string script)
	{
		return PJUtility.FormatString(script, Grid.ClientID);
	}

	protected override void InitUITemplate()
	{
		Grid = TemplateContainer.FindControl("Grid") as XmlGrid;
		base.InitUITemplate();
	}

	protected override void InitToolbar()
	{
		base.InitToolbar();
	}

	protected override void InitViewManager()
	{
		_ViewManager.InitViewReportInfo(_ViewID, PjContext.PageLCID);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnDataBinding(EventArgs e)
	{
		QueryViewData();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		InitGridInternal();
	}
}
