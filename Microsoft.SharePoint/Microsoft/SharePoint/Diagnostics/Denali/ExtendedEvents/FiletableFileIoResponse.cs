using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200281F RID: 10271
	internal sealed class FiletableFileIoResponse : SqlDenaliExtendedEvent
	{
		// Token: 0x170074B6 RID: 29878
		// (get) Token: 0x0601835E RID: 99166 RVA: 0x00921BAC File Offset: 0x0091FDAC
		// (set) Token: 0x0601835F RID: 99167 RVA: 0x00921BB4 File Offset: 0x0091FDB4
		public uint CorrelationProcessId { get; set; }

		// Token: 0x170074B7 RID: 29879
		// (get) Token: 0x06018360 RID: 99168 RVA: 0x00921BBD File Offset: 0x0091FDBD
		// (set) Token: 0x06018361 RID: 99169 RVA: 0x00921BC5 File Offset: 0x0091FDC5
		public uint CorrelationThreadId { get; set; }

		// Token: 0x170074B8 RID: 29880
		// (get) Token: 0x06018362 RID: 99170 RVA: 0x00921BCE File Offset: 0x0091FDCE
		// (set) Token: 0x06018363 RID: 99171 RVA: 0x00921BD6 File Offset: 0x0091FDD6
		public uint CorrelationHandleId { get; set; }

		// Token: 0x170074B9 RID: 29881
		// (get) Token: 0x06018364 RID: 99172 RVA: 0x00921BDF File Offset: 0x0091FDDF
		// (set) Token: 0x06018365 RID: 99173 RVA: 0x00921BE7 File Offset: 0x0091FDE7
		public uint CorrelationIrpId { get; set; }

		// Token: 0x170074BA RID: 29882
		// (get) Token: 0x06018366 RID: 99174 RVA: 0x00921BF0 File Offset: 0x0091FDF0
		// (set) Token: 0x06018367 RID: 99175 RVA: 0x00921BF8 File Offset: 0x0091FDF8
		public uint CorrelationRequestId { get; set; }

		// Token: 0x170074BB RID: 29883
		// (get) Token: 0x06018368 RID: 99176 RVA: 0x00921C01 File Offset: 0x0091FE01
		// (set) Token: 0x06018369 RID: 99177 RVA: 0x00921C09 File Offset: 0x0091FE09
		public uint FileContext { get; set; }

		// Token: 0x170074BC RID: 29884
		// (get) Token: 0x0601836A RID: 99178 RVA: 0x00921C12 File Offset: 0x0091FE12
		// (set) Token: 0x0601836B RID: 99179 RVA: 0x00921C1A File Offset: 0x0091FE1A
		public ulong Duration { get; set; }

		// Token: 0x170074BD RID: 29885
		// (get) Token: 0x0601836C RID: 99180 RVA: 0x00921C23 File Offset: 0x0091FE23
		// (set) Token: 0x0601836D RID: 99181 RVA: 0x00921C2B File Offset: 0x0091FE2B
		public DateTime StartTimestamp { get; set; }

		// Token: 0x170074BE RID: 29886
		// (get) Token: 0x0601836E RID: 99182 RVA: 0x00921C34 File Offset: 0x0091FE34
		// (set) Token: 0x0601836F RID: 99183 RVA: 0x00921C3C File Offset: 0x0091FE3C
		public DateTime EndTimestamp { get; set; }

		// Token: 0x170074BF RID: 29887
		// (get) Token: 0x06018370 RID: 99184 RVA: 0x00921C45 File Offset: 0x0091FE45
		// (set) Token: 0x06018371 RID: 99185 RVA: 0x00921C4D File Offset: 0x0091FE4D
		public FilestreamFiletableNsoCpCommand CommandType { get; set; }

		// Token: 0x170074C0 RID: 29888
		// (get) Token: 0x06018372 RID: 99186 RVA: 0x00921C56 File Offset: 0x0091FE56
		// (set) Token: 0x06018373 RID: 99187 RVA: 0x00921C5E File Offset: 0x0091FE5E
		public uint NsoHeaderRevision { get; set; }

		// Token: 0x170074C1 RID: 29889
		// (get) Token: 0x06018374 RID: 99188 RVA: 0x00921C67 File Offset: 0x0091FE67
		// (set) Token: 0x06018375 RID: 99189 RVA: 0x00921C6F File Offset: 0x0091FE6F
		public ulong NsoHeaderCommunicationToken { get; set; }

		// Token: 0x170074C2 RID: 29890
		// (get) Token: 0x06018376 RID: 99190 RVA: 0x00921C78 File Offset: 0x0091FE78
		// (set) Token: 0x06018377 RID: 99191 RVA: 0x00921C80 File Offset: 0x0091FE80
		public uint NsoHeaderInstance { get; set; }

		// Token: 0x170074C3 RID: 29891
		// (get) Token: 0x06018378 RID: 99192 RVA: 0x00921C89 File Offset: 0x0091FE89
		// (set) Token: 0x06018379 RID: 99193 RVA: 0x00921C91 File Offset: 0x0091FE91
		public uint NsoHeaderUnmarshalHeaderOnly { get; set; }

		// Token: 0x170074C4 RID: 29892
		// (get) Token: 0x0601837A RID: 99194 RVA: 0x00921C9A File Offset: 0x0091FE9A
		// (set) Token: 0x0601837B RID: 99195 RVA: 0x00921CA2 File Offset: 0x0091FEA2
		public int IostatusblockStatus { get; set; }

		// Token: 0x170074C5 RID: 29893
		// (get) Token: 0x0601837C RID: 99196 RVA: 0x00921CAB File Offset: 0x0091FEAB
		// (set) Token: 0x0601837D RID: 99197 RVA: 0x00921CB3 File Offset: 0x0091FEB3
		public ulong IostatusblockInformation { get; set; }

		// Token: 0x170074C6 RID: 29894
		// (get) Token: 0x0601837E RID: 99198 RVA: 0x00921CBC File Offset: 0x0091FEBC
		// (set) Token: 0x0601837F RID: 99199 RVA: 0x00921CC4 File Offset: 0x0091FEC4
		public bool SatisfiedRequest { get; set; }

		// Token: 0x170074C7 RID: 29895
		// (get) Token: 0x06018380 RID: 99200 RVA: 0x00921CCD File Offset: 0x0091FECD
		// (set) Token: 0x06018381 RID: 99201 RVA: 0x00921CD5 File Offset: 0x0091FED5
		public byte[] ResponseData { get; set; }

		// Token: 0x170074C8 RID: 29896
		// (get) Token: 0x06018382 RID: 99202 RVA: 0x00921CDE File Offset: 0x0091FEDE
		// (set) Token: 0x06018383 RID: 99203 RVA: 0x00921CE6 File Offset: 0x0091FEE6
		public string ResponseString { get; set; }

		// Token: 0x170074C9 RID: 29897
		// (get) Token: 0x06018384 RID: 99204 RVA: 0x00921CEF File Offset: 0x0091FEEF
		public override string EventName
		{
			get
			{
				return "filestream.filetable_file_io_response";
			}
		}

		// Token: 0x06018385 RID: 99205 RVA: 0x00921CF8 File Offset: 0x0091FEF8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CorrelationProcessId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CorrelationThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CorrelationHandleId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CorrelationIrpId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.CorrelationRequestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileContext = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.CommandType = (FilestreamFiletableNsoCpCommand)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.NsoHeaderRevision = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.NsoHeaderCommunicationToken = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.NsoHeaderInstance = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.NsoHeaderUnmarshalHeaderOnly = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.IostatusblockStatus = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.IostatusblockInformation = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.SatisfiedRequest = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.ResponseData = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 18:
				this.ResponseString = value;
				return;
			default:
				return;
			}
		}
	}
}
