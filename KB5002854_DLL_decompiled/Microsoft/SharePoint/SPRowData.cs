namespace Microsoft.SharePoint;

internal class SPRowData
{
	public object[] ObjectValues;

	public string[] ColumnNames;

	public ushort[] ColumnTypes;

	public ushort[] DataTypes;

	public int[] DataLengths;

	public virtual uint ColumnCount => (uint)ColumnNames.Length;

	public object[] Row
	{
		get
		{
			return ObjectValues;
		}
		set
		{
			ObjectValues = value;
		}
	}
}
