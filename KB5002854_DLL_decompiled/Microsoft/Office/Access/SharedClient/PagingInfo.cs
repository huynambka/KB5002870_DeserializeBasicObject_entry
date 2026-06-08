using System;
using System.Runtime.Serialization;
using Microsoft.Office.Access.Services.Data;

namespace Microsoft.Office.Access.SharedClient;

[DataContract]
[Imported]
public class PagingInfo
{
	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public int FirstRow { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public int RowKey { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public int PageSize { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool UseCache { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public CacheCommands CacheCommands { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string SortExpression { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string DefaultFormSortExpression { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public FilterInfo Filter { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public int TotalRows { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool RetrieveExactRowCount { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string SessionId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string CacheId { get; set; }

	public PagingInfo(int firstRow, int pageSize, int totalRows, bool useCache)
	{
		FirstRow = firstRow;
		PageSize = pageSize;
		TotalRows = totalRows;
		UseCache = useCache;
	}

	public PagingInfo()
	{
		UseCache = true;
	}
}
