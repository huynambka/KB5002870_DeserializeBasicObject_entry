using System;

namespace Microsoft.Office.Access.SharedClient;

[Imported]
public class Recordset
{
	[IntrinsicProperty]
	[PreserveCase]
	public object[][] Values { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public RecordStatus[] RecordStatuses { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public string[][][] Localized { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public PagingInfo Paging { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public FieldSchema[] Fields { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public FormatInfo[][] FormatInfos { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public FieldSchema[] RelatedFieldInfos { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public bool IsAnonymous { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public bool AnonymousCanRead { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public bool AnonymousCanInsert { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public object[] AutoSumValues { get; set; }
}
