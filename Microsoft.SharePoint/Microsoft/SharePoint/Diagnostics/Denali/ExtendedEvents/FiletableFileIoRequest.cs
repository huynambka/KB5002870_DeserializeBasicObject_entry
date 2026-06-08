using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200281E RID: 10270
	internal sealed class FiletableFileIoRequest : SqlDenaliExtendedEvent
	{
		// Token: 0x170074A4 RID: 29860
		// (get) Token: 0x06018339 RID: 99129 RVA: 0x009218FF File Offset: 0x0091FAFF
		// (set) Token: 0x0601833A RID: 99130 RVA: 0x00921907 File Offset: 0x0091FB07
		public uint CorrelationProcessId { get; set; }

		// Token: 0x170074A5 RID: 29861
		// (get) Token: 0x0601833B RID: 99131 RVA: 0x00921910 File Offset: 0x0091FB10
		// (set) Token: 0x0601833C RID: 99132 RVA: 0x00921918 File Offset: 0x0091FB18
		public uint CorrelationThreadId { get; set; }

		// Token: 0x170074A6 RID: 29862
		// (get) Token: 0x0601833D RID: 99133 RVA: 0x00921921 File Offset: 0x0091FB21
		// (set) Token: 0x0601833E RID: 99134 RVA: 0x00921929 File Offset: 0x0091FB29
		public uint CorrelationHandleId { get; set; }

		// Token: 0x170074A7 RID: 29863
		// (get) Token: 0x0601833F RID: 99135 RVA: 0x00921932 File Offset: 0x0091FB32
		// (set) Token: 0x06018340 RID: 99136 RVA: 0x0092193A File Offset: 0x0091FB3A
		public uint CorrelationIrpId { get; set; }

		// Token: 0x170074A8 RID: 29864
		// (get) Token: 0x06018341 RID: 99137 RVA: 0x00921943 File Offset: 0x0091FB43
		// (set) Token: 0x06018342 RID: 99138 RVA: 0x0092194B File Offset: 0x0091FB4B
		public uint CorrelationRequestId { get; set; }

		// Token: 0x170074A9 RID: 29865
		// (get) Token: 0x06018343 RID: 99139 RVA: 0x00921954 File Offset: 0x0091FB54
		// (set) Token: 0x06018344 RID: 99140 RVA: 0x0092195C File Offset: 0x0091FB5C
		public uint FileContext { get; set; }

		// Token: 0x170074AA RID: 29866
		// (get) Token: 0x06018345 RID: 99141 RVA: 0x00921965 File Offset: 0x0091FB65
		// (set) Token: 0x06018346 RID: 99142 RVA: 0x0092196D File Offset: 0x0091FB6D
		public ulong Duration { get; set; }

		// Token: 0x170074AB RID: 29867
		// (get) Token: 0x06018347 RID: 99143 RVA: 0x00921976 File Offset: 0x0091FB76
		// (set) Token: 0x06018348 RID: 99144 RVA: 0x0092197E File Offset: 0x0091FB7E
		public DateTime StartTimestamp { get; set; }

		// Token: 0x170074AC RID: 29868
		// (get) Token: 0x06018349 RID: 99145 RVA: 0x00921987 File Offset: 0x0091FB87
		// (set) Token: 0x0601834A RID: 99146 RVA: 0x0092198F File Offset: 0x0091FB8F
		public DateTime EndTimestamp { get; set; }

		// Token: 0x170074AD RID: 29869
		// (get) Token: 0x0601834B RID: 99147 RVA: 0x00921998 File Offset: 0x0091FB98
		// (set) Token: 0x0601834C RID: 99148 RVA: 0x009219A0 File Offset: 0x0091FBA0
		public FilestreamFiletableNsoCpCommand CommandType { get; set; }

		// Token: 0x170074AE RID: 29870
		// (get) Token: 0x0601834D RID: 99149 RVA: 0x009219A9 File Offset: 0x0091FBA9
		// (set) Token: 0x0601834E RID: 99150 RVA: 0x009219B1 File Offset: 0x0091FBB1
		public uint NsoHeaderRevision { get; set; }

		// Token: 0x170074AF RID: 29871
		// (get) Token: 0x0601834F RID: 99151 RVA: 0x009219BA File Offset: 0x0091FBBA
		// (set) Token: 0x06018350 RID: 99152 RVA: 0x009219C2 File Offset: 0x0091FBC2
		public ulong NsoHeaderCommunicationToken { get; set; }

		// Token: 0x170074B0 RID: 29872
		// (get) Token: 0x06018351 RID: 99153 RVA: 0x009219CB File Offset: 0x0091FBCB
		// (set) Token: 0x06018352 RID: 99154 RVA: 0x009219D3 File Offset: 0x0091FBD3
		public uint NsoHeaderInstance { get; set; }

		// Token: 0x170074B1 RID: 29873
		// (get) Token: 0x06018353 RID: 99155 RVA: 0x009219DC File Offset: 0x0091FBDC
		// (set) Token: 0x06018354 RID: 99156 RVA: 0x009219E4 File Offset: 0x0091FBE4
		public uint NsoHeaderUnmarshalHeaderOnly { get; set; }

		// Token: 0x170074B2 RID: 29874
		// (get) Token: 0x06018355 RID: 99157 RVA: 0x009219ED File Offset: 0x0091FBED
		// (set) Token: 0x06018356 RID: 99158 RVA: 0x009219F5 File Offset: 0x0091FBF5
		public int Hresult { get; set; }

		// Token: 0x170074B3 RID: 29875
		// (get) Token: 0x06018357 RID: 99159 RVA: 0x009219FE File Offset: 0x0091FBFE
		// (set) Token: 0x06018358 RID: 99160 RVA: 0x00921A06 File Offset: 0x0091FC06
		public byte[] RequestData { get; set; }

		// Token: 0x170074B4 RID: 29876
		// (get) Token: 0x06018359 RID: 99161 RVA: 0x00921A0F File Offset: 0x0091FC0F
		// (set) Token: 0x0601835A RID: 99162 RVA: 0x00921A17 File Offset: 0x0091FC17
		public string RequestString { get; set; }

		// Token: 0x170074B5 RID: 29877
		// (get) Token: 0x0601835B RID: 99163 RVA: 0x00921A20 File Offset: 0x0091FC20
		public override string EventName
		{
			get
			{
				return "filestream.filetable_file_io_request";
			}
		}

		// Token: 0x0601835C RID: 99164 RVA: 0x00921A28 File Offset: 0x0091FC28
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
				this.Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.RequestData = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 16:
				this.RequestString = value;
				return;
			default:
				return;
			}
		}
	}
}
