using System.Security.Permissions;
using Microsoft.Office.Server.Search.Extended.Administration.Common;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class ExtendedSearchSort
{
	private string _sortColumn;

	private SortDirection _sortDirection;

	internal string SortColumn
	{
		get
		{
			return _sortColumn;
		}
		set
		{
			_sortColumn = value;
		}
	}

	internal SortDirection SortDirection
	{
		get
		{
			return _sortDirection;
		}
		set
		{
			_sortDirection = value;
		}
	}

	internal ExtendedSearchSort(string sortcolumn, SortDirection sortdirection)
	{
		SortColumn = sortcolumn;
		SortDirection = sortdirection;
	}
}
