namespace Microsoft.SharePoint.UserCode;

internal class SPAssemblyMetaDataTableLookup
{
	private SPAssemblyMetaDataTableId tableId;

	private long index;

	private SPAssemblyMetaDataTable table;

	public SPAssemblyMetaDataTableId TableId
	{
		get
		{
			return tableId;
		}
		set
		{
			tableId = value;
		}
	}

	public long Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}

	public SPAssemblyMetaDataTable Table => table;

	internal SPAssemblyMetaDataTableLookup(SPAssemblyMetaDataTable table)
	{
		this.table = table;
	}
}
