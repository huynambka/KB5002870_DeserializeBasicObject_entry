using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002820 RID: 10272
	internal sealed class FiletableNsoError : SqlDenaliExtendedEvent
	{
		// Token: 0x170074CA RID: 29898
		// (get) Token: 0x06018387 RID: 99207 RVA: 0x00921EA8 File Offset: 0x009200A8
		// (set) Token: 0x06018388 RID: 99208 RVA: 0x00921EB0 File Offset: 0x009200B0
		public int Hresult { get; set; }

		// Token: 0x170074CB RID: 29899
		// (get) Token: 0x06018389 RID: 99209 RVA: 0x00921EB9 File Offset: 0x009200B9
		// (set) Token: 0x0601838A RID: 99210 RVA: 0x00921EC1 File Offset: 0x009200C1
		public uint LineNumber { get; set; }

		// Token: 0x170074CC RID: 29900
		// (get) Token: 0x0601838B RID: 99211 RVA: 0x00921ECA File Offset: 0x009200CA
		// (set) Token: 0x0601838C RID: 99212 RVA: 0x00921ED2 File Offset: 0x009200D2
		public string FileName { get; set; }

		// Token: 0x170074CD RID: 29901
		// (get) Token: 0x0601838D RID: 99213 RVA: 0x00921EDB File Offset: 0x009200DB
		// (set) Token: 0x0601838E RID: 99214 RVA: 0x00921EE3 File Offset: 0x009200E3
		public string FunctionName { get; set; }

		// Token: 0x170074CE RID: 29902
		// (get) Token: 0x0601838F RID: 99215 RVA: 0x00921EEC File Offset: 0x009200EC
		// (set) Token: 0x06018390 RID: 99216 RVA: 0x00921EF4 File Offset: 0x009200F4
		public string ErrorString { get; set; }

		// Token: 0x170074CF RID: 29903
		// (get) Token: 0x06018391 RID: 99217 RVA: 0x00921EFD File Offset: 0x009200FD
		public override string EventName
		{
			get
			{
				return "filestream.filetable_nso_error";
			}
		}

		// Token: 0x06018392 RID: 99218 RVA: 0x00921F04 File Offset: 0x00920104
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LineNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FileName = value;
				return;
			case 3:
				this.FunctionName = value;
				return;
			case 4:
				this.ErrorString = value;
				return;
			default:
				return;
			}
		}
	}
}
