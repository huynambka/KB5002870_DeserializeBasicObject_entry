using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028C5 RID: 10437
	internal sealed class ConnectivityRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007972 RID: 31090
		// (get) Token: 0x06018D7C RID: 101756 RVA: 0x0092CA13 File Offset: 0x0092AC13
		// (set) Token: 0x06018D7D RID: 101757 RVA: 0x0092CA1B File Offset: 0x0092AC1B
		public uint Id { get; set; }

		// Token: 0x17007973 RID: 31091
		// (get) Token: 0x06018D7E RID: 101758 RVA: 0x0092CA24 File Offset: 0x0092AC24
		// (set) Token: 0x06018D7F RID: 101759 RVA: 0x0092CA2C File Offset: 0x0092AC2C
		public ulong Timestamp { get; set; }

		// Token: 0x17007974 RID: 31092
		// (get) Token: 0x06018D80 RID: 101760 RVA: 0x0092CA35 File Offset: 0x0092AC35
		// (set) Token: 0x06018D81 RID: 101761 RVA: 0x0092CA3D File Offset: 0x0092AC3D
		public SqlserverConnectivityRecordType Type { get; set; }

		// Token: 0x17007975 RID: 31093
		// (get) Token: 0x06018D82 RID: 101762 RVA: 0x0092CA46 File Offset: 0x0092AC46
		// (set) Token: 0x06018D83 RID: 101763 RVA: 0x0092CA4E File Offset: 0x0092AC4E
		public SqlserverConnectivityRecordSource Source { get; set; }

		// Token: 0x17007976 RID: 31094
		// (get) Token: 0x06018D84 RID: 101764 RVA: 0x0092CA57 File Offset: 0x0092AC57
		// (set) Token: 0x06018D85 RID: 101765 RVA: 0x0092CA5F File Offset: 0x0092AC5F
		public ushort SessionId { get; set; }

		// Token: 0x17007977 RID: 31095
		// (get) Token: 0x06018D86 RID: 101766 RVA: 0x0092CA68 File Offset: 0x0092AC68
		// (set) Token: 0x06018D87 RID: 101767 RVA: 0x0092CA70 File Offset: 0x0092AC70
		public uint OsError { get; set; }

		// Token: 0x17007978 RID: 31096
		// (get) Token: 0x06018D88 RID: 101768 RVA: 0x0092CA79 File Offset: 0x0092AC79
		// (set) Token: 0x06018D89 RID: 101769 RVA: 0x0092CA81 File Offset: 0x0092AC81
		public uint SniError { get; set; }

		// Token: 0x17007979 RID: 31097
		// (get) Token: 0x06018D8A RID: 101770 RVA: 0x0092CA8A File Offset: 0x0092AC8A
		// (set) Token: 0x06018D8B RID: 101771 RVA: 0x0092CA92 File Offset: 0x0092AC92
		public uint SniConsumerError { get; set; }

		// Token: 0x1700797A RID: 31098
		// (get) Token: 0x06018D8C RID: 101772 RVA: 0x0092CA9B File Offset: 0x0092AC9B
		// (set) Token: 0x06018D8D RID: 101773 RVA: 0x0092CAA3 File Offset: 0x0092ACA3
		public int SniProvider { get; set; }

		// Token: 0x1700797B RID: 31099
		// (get) Token: 0x06018D8E RID: 101774 RVA: 0x0092CAAC File Offset: 0x0092ACAC
		// (set) Token: 0x06018D8F RID: 101775 RVA: 0x0092CAB4 File Offset: 0x0092ACB4
		public uint State { get; set; }

		// Token: 0x1700797C RID: 31100
		// (get) Token: 0x06018D90 RID: 101776 RVA: 0x0092CABD File Offset: 0x0092ACBD
		// (set) Token: 0x06018D91 RID: 101777 RVA: 0x0092CAC5 File Offset: 0x0092ACC5
		public ushort LocalPort { get; set; }

		// Token: 0x1700797D RID: 31101
		// (get) Token: 0x06018D92 RID: 101778 RVA: 0x0092CACE File Offset: 0x0092ACCE
		// (set) Token: 0x06018D93 RID: 101779 RVA: 0x0092CAD6 File Offset: 0x0092ACD6
		public ushort RemotePort { get; set; }

		// Token: 0x1700797E RID: 31102
		// (get) Token: 0x06018D94 RID: 101780 RVA: 0x0092CADF File Offset: 0x0092ACDF
		// (set) Token: 0x06018D95 RID: 101781 RVA: 0x0092CAE7 File Offset: 0x0092ACE7
		public uint TdsInputBufferError { get; set; }

		// Token: 0x1700797F RID: 31103
		// (get) Token: 0x06018D96 RID: 101782 RVA: 0x0092CAF0 File Offset: 0x0092ACF0
		// (set) Token: 0x06018D97 RID: 101783 RVA: 0x0092CAF8 File Offset: 0x0092ACF8
		public uint TdsOutputBufferError { get; set; }

		// Token: 0x17007980 RID: 31104
		// (get) Token: 0x06018D98 RID: 101784 RVA: 0x0092CB01 File Offset: 0x0092AD01
		// (set) Token: 0x06018D99 RID: 101785 RVA: 0x0092CB09 File Offset: 0x0092AD09
		public uint TdsInputBufferBytes { get; set; }

		// Token: 0x17007981 RID: 31105
		// (get) Token: 0x06018D9A RID: 101786 RVA: 0x0092CB12 File Offset: 0x0092AD12
		// (set) Token: 0x06018D9B RID: 101787 RVA: 0x0092CB1A File Offset: 0x0092AD1A
		public SqlserverConnectivityRecordTdsFlag TdsFlags { get; set; }

		// Token: 0x17007982 RID: 31106
		// (get) Token: 0x06018D9C RID: 101788 RVA: 0x0092CB23 File Offset: 0x0092AD23
		// (set) Token: 0x06018D9D RID: 101789 RVA: 0x0092CB2B File Offset: 0x0092AD2B
		public uint TotalLoginTimeMs { get; set; }

		// Token: 0x17007983 RID: 31107
		// (get) Token: 0x06018D9E RID: 101790 RVA: 0x0092CB34 File Offset: 0x0092AD34
		// (set) Token: 0x06018D9F RID: 101791 RVA: 0x0092CB3C File Offset: 0x0092AD3C
		public uint LoginTaskEnqueuedMs { get; set; }

		// Token: 0x17007984 RID: 31108
		// (get) Token: 0x06018DA0 RID: 101792 RVA: 0x0092CB45 File Offset: 0x0092AD45
		// (set) Token: 0x06018DA1 RID: 101793 RVA: 0x0092CB4D File Offset: 0x0092AD4D
		public uint NetworkWritesMs { get; set; }

		// Token: 0x17007985 RID: 31109
		// (get) Token: 0x06018DA2 RID: 101794 RVA: 0x0092CB56 File Offset: 0x0092AD56
		// (set) Token: 0x06018DA3 RID: 101795 RVA: 0x0092CB5E File Offset: 0x0092AD5E
		public uint NetworkReadsMs { get; set; }

		// Token: 0x17007986 RID: 31110
		// (get) Token: 0x06018DA4 RID: 101796 RVA: 0x0092CB67 File Offset: 0x0092AD67
		// (set) Token: 0x06018DA5 RID: 101797 RVA: 0x0092CB6F File Offset: 0x0092AD6F
		public uint SslProcessingMs { get; set; }

		// Token: 0x17007987 RID: 31111
		// (get) Token: 0x06018DA6 RID: 101798 RVA: 0x0092CB78 File Offset: 0x0092AD78
		// (set) Token: 0x06018DA7 RID: 101799 RVA: 0x0092CB80 File Offset: 0x0092AD80
		public uint SspiProcessingMs { get; set; }

		// Token: 0x17007988 RID: 31112
		// (get) Token: 0x06018DA8 RID: 101800 RVA: 0x0092CB89 File Offset: 0x0092AD89
		// (set) Token: 0x06018DA9 RID: 101801 RVA: 0x0092CB91 File Offset: 0x0092AD91
		public uint LoginTriggerAndResourceGovernorProcessingMs { get; set; }

		// Token: 0x17007989 RID: 31113
		// (get) Token: 0x06018DAA RID: 101802 RVA: 0x0092CB9A File Offset: 0x0092AD9A
		// (set) Token: 0x06018DAB RID: 101803 RVA: 0x0092CBA2 File Offset: 0x0092ADA2
		public Guid ConnectionId { get; set; }

		// Token: 0x1700798A RID: 31114
		// (get) Token: 0x06018DAC RID: 101804 RVA: 0x0092CBAB File Offset: 0x0092ADAB
		// (set) Token: 0x06018DAD RID: 101805 RVA: 0x0092CBB3 File Offset: 0x0092ADB3
		public Guid ConnectionPeerId { get; set; }

		// Token: 0x1700798B RID: 31115
		// (get) Token: 0x06018DAE RID: 101806 RVA: 0x0092CBBC File Offset: 0x0092ADBC
		// (set) Token: 0x06018DAF RID: 101807 RVA: 0x0092CBC4 File Offset: 0x0092ADC4
		public string LocalHost { get; set; }

		// Token: 0x1700798C RID: 31116
		// (get) Token: 0x06018DB0 RID: 101808 RVA: 0x0092CBCD File Offset: 0x0092ADCD
		// (set) Token: 0x06018DB1 RID: 101809 RVA: 0x0092CBD5 File Offset: 0x0092ADD5
		public string RemoteHost { get; set; }

		// Token: 0x1700798D RID: 31117
		// (get) Token: 0x06018DB2 RID: 101810 RVA: 0x0092CBDE File Offset: 0x0092ADDE
		// (set) Token: 0x06018DB3 RID: 101811 RVA: 0x0092CBE6 File Offset: 0x0092ADE6
		public long[] CallStack { get; set; }

		// Token: 0x1700798E RID: 31118
		// (get) Token: 0x06018DB4 RID: 101812 RVA: 0x0092CBEF File Offset: 0x0092ADEF
		public override string EventName
		{
			get
			{
				return "sqlserver.connectivity_ring_buffer_recorded";
			}
		}

		// Token: 0x06018DB5 RID: 101813 RVA: 0x0092CBF8 File Offset: 0x0092ADF8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Type = (SqlserverConnectivityRecordType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Source = (SqlserverConnectivityRecordSource)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SessionId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.OsError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.SniError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.SniConsumerError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.SniProvider = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.State = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.LocalPort = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.RemotePort = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.TdsInputBufferError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.TdsOutputBufferError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.TdsInputBufferBytes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.TdsFlags = (SqlserverConnectivityRecordTdsFlag)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.TotalLoginTimeMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.LoginTaskEnqueuedMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.NetworkWritesMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 19:
				this.NetworkReadsMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 20:
				this.SslProcessingMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 21:
				this.SspiProcessingMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 22:
				this.LoginTriggerAndResourceGovernorProcessingMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 23:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 24:
				this.ConnectionPeerId = Guid.Parse(value);
				return;
			case 25:
				this.LocalHost = value;
				return;
			case 26:
				this.RemoteHost = value;
				return;
			case 27:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
