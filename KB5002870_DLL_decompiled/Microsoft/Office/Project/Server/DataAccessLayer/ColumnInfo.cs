using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ColumnInfo
{
	private string _columnName;

	private ValidationType _columnValidationType;

	public string ColumnName => _columnName;

	public ValidationType ColumnValidationType => _columnValidationType;

	public ColumnInfo(string columnName, ValidationType columnValidationType)
	{
		_columnName = columnName;
		_columnValidationType = columnValidationType;
	}
}
