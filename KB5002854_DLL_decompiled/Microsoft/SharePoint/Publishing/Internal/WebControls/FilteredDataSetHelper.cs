using System.Collections;
using System.Data;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal static class FilteredDataSetHelper
{
	public static DataView CreateFilteredDataView(DataTable table, string sortExpression, string filterExpression, IDictionary filterParameters)
	{
		CommonUtilities.ConfirmNotNull(table, "table");
		CommonUtilities.ConfirmNotNull(sortExpression, "sortExpression");
		CommonUtilities.ConfirmNotNull(filterExpression, "filterExpression");
		DataView dataView = new DataView(table);
		if (!string.IsNullOrEmpty(sortExpression))
		{
			string[] array = sortExpression.Split(' ');
			string text = array[0];
			string text2 = "ASC";
			if (array.GetLength(0) > 1)
			{
				text2 = array[1];
			}
			if (text.Equals(DeployPathJobDataSource.Column.Name.ToString()))
			{
				dataView.Sort = DeployPathJobDataSource.Column.PathName.ToString() + " " + text2 + "," + DeployPathJobDataSource.Column.IsJob.ToString() + " ASC," + DeployPathJobDataSource.Column.Name.ToString() + " " + text2;
			}
			else
			{
				dataView.Sort = DeployPathJobDataSource.Column.PathName.ToString() + " ASC," + DeployPathJobDataSource.Column.IsJob.ToString() + " ASC," + sortExpression;
			}
		}
		if (!string.IsNullOrEmpty(filterExpression))
		{
			bool flag = false;
			foreach (DictionaryEntry filterParameter in filterParameters)
			{
				if (filterParameter.Value == null)
				{
					flag = true;
					break;
				}
				filterExpression = filterExpression.Replace("@" + (string)filterParameter.Key, filterParameter.Value.ToString());
			}
			if (!flag)
			{
				dataView.RowFilter = filterExpression;
			}
		}
		return dataView;
	}
}
