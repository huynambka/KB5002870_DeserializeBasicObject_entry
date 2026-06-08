using System;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProjectWorkspacesPart : PWAPart
{
	private XmlGrid Grid;

	private PWSWebPartViewType _PWSViewType;

	private int _ItemsPerPage = 100;

	protected XmlGridSortColumn _SortCol;

	[WebBrowsable(false)]
	public PWSWebPartViewType PWSViewType
	{
		get
		{
			return _PWSViewType;
		}
		set
		{
			_PWSViewType = value;
			((WebPart)this).SaveProperties = EnablePersonalization;
		}
	}

	[DefaultValue(100)]
	[Personalizable(PersonalizationScope.User)]
	[Resources("WEBPARTS_DHTMLVIEWPART_ITEMS_PER_PAGE_TEXT", "WEBPARTS_PWATOOLPART_PROP_PANE_TITLE_TEXT", "WEBPARTS_DHTMLVIEWPART_ITEMS_PER_PAGE_ALT")]
	[WebBrowsable(true)]
	public int ItemsPerPage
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnDataBinding(EventArgs e)
	{
		QueryViewData();
		base.PWA_OnDataBinding(e);
	}

	protected override void InitUITemplate()
	{
		base.InitUITemplate();
		Grid = TemplateContainer.FindControl("Grid") as XmlGrid;
		if (Grid != null)
		{
			InitGrid();
		}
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

	private void InitGrid()
	{
		Grid.HeaderStyle.Height = new Unit(22);
		Grid.PagerStyle.Mode = PagerMode.NumericPages;
		Grid.AllowSorting = true;
		Grid.PageSize = _ItemsPerPage;
		Grid.SortCommand += GridSortChange;
		Grid.GridStructure = GetGridStruct();
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.KeyColumn = "PROJ_UID";
		xmlGridStructure.FixedLayout = true;
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("PROJ_NAME", PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_PROJECT_NAME_COLUMN_NAME"), "PROJ_NAME", editable: false, PjContext);
		XmlGridDateColumn value = new XmlGridDateColumn("CREATED_DATE", PJUtility.GetLocalizedString("WEBPARTS_PROJECTWORKSPACESPART_CREATED_DATE_COL_HEAD"), "CREATED_DATE", editable: false, PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("RES_NAME", PJUtility.GetLocalizedString("WEBPARTS_PROJECTWORKSPACESPART_OWNER_NAME_COL_HEAD"), "RES_NAME", editable: false, PjContext);
		xmlGridLinkColumn.Url = "{7}";
		xmlGridLinkColumn.Target = "_blank";
		xmlGridLinkColumn.Tooltip = PJUtility.FormatString(PJUtility.GetLocalizedString("WEBPARTS_PROJECTWORKSPACESPART_GRID_LINK_TOOLTIP"), "{2}");
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		if (_SortCol != XmlGridSortColumn.Empty)
		{
			xmlGridStructure.AddSortColumn(_SortCol);
		}
		else
		{
			xmlGridStructure.AddSortColumn("PROJ_NAME", ListSortDirection.Ascending);
		}
		return xmlGridStructure;
	}

	private void QueryViewData()
	{
		DataSet dataSource = PjContext.PSI.PWAWebService.ProjectGetDataForPWSWebPart(PWSViewType);
		Grid.DataSource = dataSource;
	}
}
