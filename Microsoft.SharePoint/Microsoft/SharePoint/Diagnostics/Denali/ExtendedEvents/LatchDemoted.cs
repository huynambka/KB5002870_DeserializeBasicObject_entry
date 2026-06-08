using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002987 RID: 10631
	internal sealed class LatchDemoted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007DCA RID: 32202
		// (get) Token: 0x060196EE RID: 104174 RVA: 0x00936975 File Offset: 0x00934B75
		// (set) Token: 0x060196EF RID: 104175 RVA: 0x0093697D File Offset: 0x00934B7D
		public string Address { get; set; }

		// Token: 0x17007DCB RID: 32203
		// (get) Token: 0x060196F0 RID: 104176 RVA: 0x00936986 File Offset: 0x00934B86
		// (set) Token: 0x060196F1 RID: 104177 RVA: 0x0093698E File Offset: 0x00934B8E
		public SqlserverLatchClass Class { get; set; }

		// Token: 0x17007DCC RID: 32204
		// (get) Token: 0x060196F2 RID: 104178 RVA: 0x00936997 File Offset: 0x00934B97
		// (set) Token: 0x060196F3 RID: 104179 RVA: 0x0093699F File Offset: 0x00934B9F
		public uint KeepCount { get; set; }

		// Token: 0x17007DCD RID: 32205
		// (get) Token: 0x060196F4 RID: 104180 RVA: 0x009369A8 File Offset: 0x00934BA8
		// (set) Token: 0x060196F5 RID: 104181 RVA: 0x009369B0 File Offset: 0x00934BB0
		public uint SharedCount { get; set; }

		// Token: 0x17007DCE RID: 32206
		// (get) Token: 0x060196F6 RID: 104182 RVA: 0x009369B9 File Offset: 0x00934BB9
		// (set) Token: 0x060196F7 RID: 104183 RVA: 0x009369C1 File Offset: 0x00934BC1
		public uint UpdateCount { get; set; }

		// Token: 0x17007DCF RID: 32207
		// (get) Token: 0x060196F8 RID: 104184 RVA: 0x009369CA File Offset: 0x00934BCA
		// (set) Token: 0x060196F9 RID: 104185 RVA: 0x009369D2 File Offset: 0x00934BD2
		public uint ExclusiveCount { get; set; }

		// Token: 0x17007DD0 RID: 32208
		// (get) Token: 0x060196FA RID: 104186 RVA: 0x009369DB File Offset: 0x00934BDB
		// (set) Token: 0x060196FB RID: 104187 RVA: 0x009369E3 File Offset: 0x00934BE3
		public uint DestroyCount { get; set; }

		// Token: 0x17007DD1 RID: 32209
		// (get) Token: 0x060196FC RID: 104188 RVA: 0x009369EC File Offset: 0x00934BEC
		// (set) Token: 0x060196FD RID: 104189 RVA: 0x009369F4 File Offset: 0x00934BF4
		public bool HasWaiters { get; set; }

		// Token: 0x17007DD2 RID: 32210
		// (get) Token: 0x060196FE RID: 104190 RVA: 0x009369FD File Offset: 0x00934BFD
		// (set) Token: 0x060196FF RID: 104191 RVA: 0x00936A05 File Offset: 0x00934C05
		public bool IsSuperlatch { get; set; }

		// Token: 0x17007DD3 RID: 32211
		// (get) Token: 0x06019700 RID: 104192 RVA: 0x00936A0E File Offset: 0x00934C0E
		// (set) Token: 0x06019701 RID: 104193 RVA: 0x00936A16 File Offset: 0x00934C16
		public bool IsPoisoned { get; set; }

		// Token: 0x17007DD4 RID: 32212
		// (get) Token: 0x06019702 RID: 104194 RVA: 0x00936A1F File Offset: 0x00934C1F
		// (set) Token: 0x06019703 RID: 104195 RVA: 0x00936A27 File Offset: 0x00934C27
		public uint DatabaseId { get; set; }

		// Token: 0x17007DD5 RID: 32213
		// (get) Token: 0x06019704 RID: 104196 RVA: 0x00936A30 File Offset: 0x00934C30
		// (set) Token: 0x06019705 RID: 104197 RVA: 0x00936A38 File Offset: 0x00934C38
		public ushort FileId { get; set; }

		// Token: 0x17007DD6 RID: 32214
		// (get) Token: 0x06019706 RID: 104198 RVA: 0x00936A41 File Offset: 0x00934C41
		// (set) Token: 0x06019707 RID: 104199 RVA: 0x00936A49 File Offset: 0x00934C49
		public uint PageId { get; set; }

		// Token: 0x17007DD7 RID: 32215
		// (get) Token: 0x06019708 RID: 104200 RVA: 0x00936A52 File Offset: 0x00934C52
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_demoted";
			}
		}

		// Token: 0x06019709 RID: 104201 RVA: 0x00936A5C File Offset: 0x00934C5C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
				return;
			case 1:
				this.Class = (SqlserverLatchClass)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.KeepCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.SharedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.UpdateCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ExclusiveCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.DestroyCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.HasWaiters = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.IsSuperlatch = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.IsPoisoned = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
