using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B94 RID: 11156
	internal sealed class FilestreamFileIoTrace : SqlExtendedEvent
	{
		// Token: 0x1700889F RID: 34975
		// (get) Token: 0x0601AE66 RID: 110182 RVA: 0x0094FB02 File Offset: 0x0094DD02
		// (set) Token: 0x0601AE67 RID: 110183 RVA: 0x0094FB0A File Offset: 0x0094DD0A
		public byte Verbosity { get; set; }

		// Token: 0x170088A0 RID: 34976
		// (get) Token: 0x0601AE68 RID: 110184 RVA: 0x0094FB13 File Offset: 0x0094DD13
		// (set) Token: 0x0601AE69 RID: 110185 RVA: 0x0094FB1B File Offset: 0x0094DD1B
		public uint Component { get; set; }

		// Token: 0x170088A1 RID: 34977
		// (get) Token: 0x0601AE6A RID: 110186 RVA: 0x0094FB24 File Offset: 0x0094DD24
		// (set) Token: 0x0601AE6B RID: 110187 RVA: 0x0094FB2C File Offset: 0x0094DD2C
		public Guid Location { get; set; }

		// Token: 0x170088A2 RID: 34978
		// (get) Token: 0x0601AE6C RID: 110188 RVA: 0x0094FB35 File Offset: 0x0094DD35
		// (set) Token: 0x0601AE6D RID: 110189 RVA: 0x0094FB3D File Offset: 0x0094DD3D
		public string Message { get; set; }

		// Token: 0x170088A3 RID: 34979
		// (get) Token: 0x0601AE6E RID: 110190 RVA: 0x0094FB46 File Offset: 0x0094DD46
		// (set) Token: 0x0601AE6F RID: 110191 RVA: 0x0094FB4E File Offset: 0x0094DD4E
		public string WorkitemDescription { get; set; }

		// Token: 0x170088A4 RID: 34980
		// (get) Token: 0x0601AE70 RID: 110192 RVA: 0x0094FB57 File Offset: 0x0094DD57
		// (set) Token: 0x0601AE71 RID: 110193 RVA: 0x0094FB5F File Offset: 0x0094DD5F
		public byte[] TransactionId { get; set; }

		// Token: 0x170088A5 RID: 34981
		// (get) Token: 0x0601AE72 RID: 110194 RVA: 0x0094FB68 File Offset: 0x0094DD68
		// (set) Token: 0x0601AE73 RID: 110195 RVA: 0x0094FB70 File Offset: 0x0094DD70
		public string CorrelationIds { get; set; }

		// Token: 0x170088A6 RID: 34982
		// (get) Token: 0x0601AE74 RID: 110196 RVA: 0x0094FB79 File Offset: 0x0094DD79
		// (set) Token: 0x0601AE75 RID: 110197 RVA: 0x0094FB81 File Offset: 0x0094DD81
		public string LogicalPath { get; set; }

		// Token: 0x170088A7 RID: 34983
		// (get) Token: 0x0601AE76 RID: 110198 RVA: 0x0094FB8A File Offset: 0x0094DD8A
		// (set) Token: 0x0601AE77 RID: 110199 RVA: 0x0094FB92 File Offset: 0x0094DD92
		public string PhysicalPath { get; set; }

		// Token: 0x170088A8 RID: 34984
		// (get) Token: 0x0601AE78 RID: 110200 RVA: 0x0094FB9B File Offset: 0x0094DD9B
		// (set) Token: 0x0601AE79 RID: 110201 RVA: 0x0094FBA3 File Offset: 0x0094DDA3
		public string OriginalPath { get; set; }

		// Token: 0x170088A9 RID: 34985
		// (get) Token: 0x0601AE7A RID: 110202 RVA: 0x0094FBAC File Offset: 0x0094DDAC
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_io_trace";
			}
		}

		// Token: 0x0601AE7B RID: 110203 RVA: 0x0094FBB4 File Offset: 0x0094DDB4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Verbosity = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Component = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Location = Guid.Parse(value);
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
