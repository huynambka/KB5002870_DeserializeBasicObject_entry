using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x02000291 RID: 657
	public static class LocalQueueCsvFields
	{
		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x001D6ACA File Offset: 0x001D4CCA
		public static IList<CsvFieldInfo> Fields
		{
			get
			{
				return LocalQueueCsvFields.fields;
			}
		}

		// Token: 0x04001609 RID: 5641
		public const string Timestamp = "Timestamp";

		// Token: 0x0400160A RID: 5642
		public const string ProcessId = "ProcessId";

		// Token: 0x0400160B RID: 5643
		public const string ProcessName = "ProcessName";

		// Token: 0x0400160C RID: 5644
		public const string Type = "Type";

		// Token: 0x0400160D RID: 5645
		public const string Data = "Data";

		// Token: 0x0400160E RID: 5646
		public const string Signature = "Signature";

		// Token: 0x0400160F RID: 5647
		public const string OrganizationId = "OrganizationId";

		// Token: 0x04001610 RID: 5648
		public const string Operation = "Operation";

		// Token: 0x04001611 RID: 5649
		public const int TimestampIndex = 0;

		// Token: 0x04001612 RID: 5650
		public const int ProcessIdIndex = 1;

		// Token: 0x04001613 RID: 5651
		public const int ProcessNameIndex = 2;

		// Token: 0x04001614 RID: 5652
		public const int TypeIndex = 3;

		// Token: 0x04001615 RID: 5653
		public const int OrganizationIdIndex = 4;

		// Token: 0x04001616 RID: 5654
		public const int OperationIndex = 5;

		// Token: 0x04001617 RID: 5655
		public const int DataIndex = 6;

		// Token: 0x04001618 RID: 5656
		public const int SignatureIndex = 7;

		// Token: 0x04001619 RID: 5657
		private static readonly IList<CsvFieldInfo> fields = new ReadOnlyCollection<CsvFieldInfo>(new CsvFieldInfo[]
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
	}
}
