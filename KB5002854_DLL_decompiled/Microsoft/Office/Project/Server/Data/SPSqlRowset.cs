namespace Microsoft.Office.Project.Server.Data;

internal class SPSqlRowset
{
	private object[][] m_data;

	public int RowCount => m_data.Length;

	internal SPSqlRowset(object[][] rowset)
	{
		m_data = rowset;
	}

	public T GetValue<T>(int row, int column)
	{
		return (T)m_data[row][column];
	}

	public object[] GetRow(int row)
	{
		return m_data[row];
	}
}
