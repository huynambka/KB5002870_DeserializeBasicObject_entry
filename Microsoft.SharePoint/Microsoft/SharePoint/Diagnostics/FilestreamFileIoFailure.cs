using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B91 RID: 11153
	internal sealed class FilestreamFileIoFailure : SqlExtendedEvent
	{
		// Token: 0x17008884 RID: 34948
		// (get) Token: 0x0601AE2D RID: 110125 RVA: 0x0094F7A6 File Offset: 0x0094D9A6
		// (set) Token: 0x0601AE2E RID: 110126 RVA: 0x0094F7AE File Offset: 0x0094D9AE
		public uint Hresult { get; set; }

		// Token: 0x17008885 RID: 34949
		// (get) Token: 0x0601AE2F RID: 110127 RVA: 0x0094F7B7 File Offset: 0x0094D9B7
		// (set) Token: 0x0601AE30 RID: 110128 RVA: 0x0094F7BF File Offset: 0x0094D9BF
		public Guid Location { get; set; }

		// Token: 0x17008886 RID: 34950
		// (get) Token: 0x0601AE31 RID: 110129 RVA: 0x0094F7C8 File Offset: 0x0094D9C8
		// (set) Token: 0x0601AE32 RID: 110130 RVA: 0x0094F7D0 File Offset: 0x0094D9D0
		public string Description { get; set; }

		// Token: 0x17008887 RID: 34951
		// (get) Token: 0x0601AE33 RID: 110131 RVA: 0x0094F7D9 File Offset: 0x0094D9D9
		// (set) Token: 0x0601AE34 RID: 110132 RVA: 0x0094F7E1 File Offset: 0x0094D9E1
		public string Message { get; set; }

		// Token: 0x17008888 RID: 34952
		// (get) Token: 0x0601AE35 RID: 110133 RVA: 0x0094F7EA File Offset: 0x0094D9EA
		// (set) Token: 0x0601AE36 RID: 110134 RVA: 0x0094F7F2 File Offset: 0x0094D9F2
		public string WorkitemDescription { get; set; }

		// Token: 0x17008889 RID: 34953
		// (get) Token: 0x0601AE37 RID: 110135 RVA: 0x0094F7FB File Offset: 0x0094D9FB
		// (set) Token: 0x0601AE38 RID: 110136 RVA: 0x0094F803 File Offset: 0x0094DA03
		public byte[] TransactionId { get; set; }

		// Token: 0x1700888A RID: 34954
		// (get) Token: 0x0601AE39 RID: 110137 RVA: 0x0094F80C File Offset: 0x0094DA0C
		// (set) Token: 0x0601AE3A RID: 110138 RVA: 0x0094F814 File Offset: 0x0094DA14
		public string CorrelationIds { get; set; }

		// Token: 0x1700888B RID: 34955
		// (get) Token: 0x0601AE3B RID: 110139 RVA: 0x0094F81D File Offset: 0x0094DA1D
		// (set) Token: 0x0601AE3C RID: 110140 RVA: 0x0094F825 File Offset: 0x0094DA25
		public string LogicalPath { get; set; }

		// Token: 0x1700888C RID: 34956
		// (get) Token: 0x0601AE3D RID: 110141 RVA: 0x0094F82E File Offset: 0x0094DA2E
		// (set) Token: 0x0601AE3E RID: 110142 RVA: 0x0094F836 File Offset: 0x0094DA36
		public string PhysicalPath { get; set; }

		// Token: 0x1700888D RID: 34957
		// (get) Token: 0x0601AE3F RID: 110143 RVA: 0x0094F83F File Offset: 0x0094DA3F
		// (set) Token: 0x0601AE40 RID: 110144 RVA: 0x0094F847 File Offset: 0x0094DA47
		public string OriginalPath { get; set; }

		// Token: 0x1700888E RID: 34958
		// (get) Token: 0x0601AE41 RID: 110145 RVA: 0x0094F850 File Offset: 0x0094DA50
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_io_failure";
			}
		}

		// Token: 0x0601AE42 RID: 110146 RVA: 0x0094F858 File Offset: 0x0094DA58
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Hresult = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Location = Guid.Parse(value);
				return;
			case 2:
				this.Description = value;
				return;
			case 3:
				this.Message = value;
				return;
			case 4:
				this.WorkitemDescription = value;
				return;
			case 5:
				this.TransactionId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 6:
				this.CorrelationIds = value;
				return;
			case 7:
				this.LogicalPath = value;
				return;
			case 8:
				this.PhysicalPath = value;
				return;
			case 9:
				this.OriginalPath = value;
				return;
			default:
				return;
			}
		}
	}
}
