using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Extended.Administration.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class GridColumn
{
	private string _columnName;

	private string _columnHeader;

	private SPMenuField _menuField;

	private string _sortExpression;

	private HorizontalAlign _columnHAlign = HorizontalAlign.Left;

	private bool _isSortable = true;

	private HyperLinkField _hyperLinkField;

	public string ColumnName => _columnName;

	public string ColumnHeader => _columnHeader;

	public SPMenuField MenuField => _menuField;

	public string SortExpression => _sortExpression;

	public HorizontalAlign ColumnHAlign => _columnHAlign;

	public bool isSortable
	{
		get
		{
			return _isSortable;
		}
		set
		{
			_isSortable = value;
		}
	}

	public HyperLinkField SPHyperLinkField
	{
		get
		{
			return _hyperLinkField;
		}
		set
		{
			_hyperLinkField = value;
		}
	}

	public GridColumn(string columnName, string columnHeader, string sortExpression, HorizontalAlign columnHAlign)
	{
		_columnName = columnName;
		_columnHeader = columnHeader;
		_sortExpression = sortExpression;
		_columnHAlign = columnHAlign;
	}

	public GridColumn(SPMenuField menuField)
	{
		_menuField = menuField;
	}

	public GridColumn(HyperLinkField hyperLink)
	{
		_hyperLinkField = hyperLink;
	}
}
