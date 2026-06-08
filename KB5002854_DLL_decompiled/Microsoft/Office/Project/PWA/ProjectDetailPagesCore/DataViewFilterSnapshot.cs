using System.Data;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class DataViewFilterSnapshot
{
	private string originalFilter;

	private string originalSort;

	internal static DataViewFilterSnapshot GetInstance(DataView view)
	{
		return new DataViewFilterSnapshot(view.RowFilter, view.Sort);
	}

	protected DataViewFilterSnapshot(string filter, string sort)
	{
		originalFilter = filter;
		originalSort = sort;
	}

	public void Restore(DataView view)
	{
		view.RowFilter = originalFilter;
		view.Sort = originalSort;
	}
}
