using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Office.Audit.Schema;

public static class LocalQueueCsvFields
{
	public const string Timestamp = "Timestamp";

	public const string ProcessId = "ProcessId";

	public const string ProcessName = "ProcessName";

	public const string Type = "Type";

	public const string Data = "Data";

	public const string Signature = "Signature";

	public const string OrganizationId = "OrganizationId";

	public const string Operation = "Operation";

	public const int TimestampIndex = 0;

	public const int ProcessIdIndex = 1;

	public const int ProcessNameIndex = 2;

	public const int TypeIndex = 3;

	public const int OrganizationIdIndex = 4;

	public const int OperationIndex = 5;

	public const int DataIndex = 6;

	public const int SignatureIndex = 7;

	private static readonly IList<CsvFieldInfo> fields = new ReadOnlyCollection<CsvFieldInfo>(new CsvFieldInfo[8]
	{
		new CsvFieldInfo(0, "Timestamp", typeof(DateTime)),
		new CsvFieldInfo(1, "ProcessId", typeof(int)),
		new CsvFieldInfo(2, "ProcessName", typeof(string)),
		new CsvFieldInfo(3, "Type", typeof(AuditLogRecordType)),
		new CsvFieldInfo(4, "OrganizationId", typeof(string)),
		new CsvFieldInfo(5, "Operation", typeof(string)),
		new CsvFieldInfo(6, "Data", typeof(string)),
		new CsvFieldInfo(7, "Signature", typeof(string))
	});

	public static IList<CsvFieldInfo> Fields => fields;
}
