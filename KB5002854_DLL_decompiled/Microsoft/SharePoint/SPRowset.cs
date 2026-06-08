using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPRowset
{
	public List<object[]> Rows = new List<object[]>();

	public string[] ColumnNames;

	public ushort[] ColumnTypes;

	public ushort[] DataTypes;

	public int[] DataLengths;

	public virtual uint ColumnCount => (uint)ColumnNames.Length;

	public virtual uint RowCount => (uint)Rows.Count;
}
