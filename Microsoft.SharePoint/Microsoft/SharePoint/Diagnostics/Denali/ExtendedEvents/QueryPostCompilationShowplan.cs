using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029EE RID: 10734
	internal sealed class QueryPostCompilationShowplan : SqlDenaliExtendedEvent
	{
		// Token: 0x170080EF RID: 33007
		// (get) Token: 0x06019D9F RID: 105887 RVA: 0x0093DE99 File Offset: 0x0093C099
		// (set) Token: 0x06019DA0 RID: 105888 RVA: 0x0093DEA1 File Offset: 0x0093C0A1
		public uint SourceDatabaseId { get; set; }

		// Token: 0x170080F0 RID: 33008
		// (get) Token: 0x06019DA1 RID: 105889 RVA: 0x0093DEAA File Offset: 0x0093C0AA
		// (set) Token: 0x06019DA2 RID: 105890 RVA: 0x0093DEB2 File Offset: 0x0093C0B2
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x170080F1 RID: 33009
		// (get) Token: 0x06019DA3 RID: 105891 RVA: 0x0093DEBB File Offset: 0x0093C0BB
		// (set) Token: 0x06019DA4 RID: 105892 RVA: 0x0093DEC3 File Offset: 0x0093C0C3
		public int ObjectId { get; set; }

		// Token: 0x170080F2 RID: 33010
		// (get) Token: 0x06019DA5 RID: 105893 RVA: 0x0093DECC File Offset: 0x0093C0CC
		// (set) Token: 0x06019DA6 RID: 105894 RVA: 0x0093DED4 File Offset: 0x0093C0D4
		public ushort NestLevel { get; set; }

		// Token: 0x170080F3 RID: 33011
		// (get) Token: 0x06019DA7 RID: 105895 RVA: 0x0093DEDD File Offset: 0x0093C0DD
		// (set) Token: 0x06019DA8 RID: 105896 RVA: 0x0093DEE5 File Offset: 0x0093C0E5
		public int EstimatedRows { get; set; }

		// Token: 0x170080F4 RID: 33012
		// (get) Token: 0x06019DA9 RID: 105897 RVA: 0x0093DEEE File Offset: 0x0093C0EE
		// (set) Token: 0x06019DAA RID: 105898 RVA: 0x0093DEF6 File Offset: 0x0093C0F6
		public int EstimatedCost { get; set; }

		// Token: 0x170080F5 RID: 33013
		// (get) Token: 0x06019DAB RID: 105899 RVA: 0x0093DEFF File Offset: 0x0093C0FF
		// (set) Token: 0x06019DAC RID: 105900 RVA: 0x0093DF07 File Offset: 0x0093C107
		public ulong Duration { get; set; }

		// Token: 0x170080F6 RID: 33014
		// (get) Token: 0x06019DAD RID: 105901 RVA: 0x0093DF10 File Offset: 0x0093C110
		// (set) Token: 0x06019DAE RID: 105902 RVA: 0x0093DF18 File Offset: 0x0093C118
		public ulong CpuTime { get; set; }

		// Token: 0x170080F7 RID: 33015
		// (get) Token: 0x06019DAF RID: 105903 RVA: 0x0093DF21 File Offset: 0x0093C121
		// (set) Token: 0x06019DB0 RID: 105904 RVA: 0x0093DF29 File Offset: 0x0093C129
		public ulong RecompileCount { get; set; }

		// Token: 0x170080F8 RID: 33016
		// (get) Token: 0x06019DB1 RID: 105905 RVA: 0x0093DF32 File Offset: 0x0093C132
		// (set) Token: 0x06019DB2 RID: 105906 RVA: 0x0093DF3A File Offset: 0x0093C13A
		public int BeginOffset { get; set; }

		// Token: 0x170080F9 RID: 33017
		// (get) Token: 0x06019DB3 RID: 105907 RVA: 0x0093DF43 File Offset: 0x0093C143
		// (set) Token: 0x06019DB4 RID: 105908 RVA: 0x0093DF4B File Offset: 0x0093C14B
		public int EndOffset { get; set; }

		// Token: 0x170080FA RID: 33018
		// (get) Token: 0x06019DB5 RID: 105909 RVA: 0x0093DF54 File Offset: 0x0093C154
		// (set) Token: 0x06019DB6 RID: 105910 RVA: 0x0093DF5C File Offset: 0x0093C15C
		public byte[] PlanHandle { get; set; }

		// Token: 0x170080FB RID: 33019
		// (get) Token: 0x06019DB7 RID: 105911 RVA: 0x0093DF65 File Offset: 0x0093C165
		// (set) Token: 0x06019DB8 RID: 105912 RVA: 0x0093DF6D File Offset: 0x0093C16D
		public byte[] SqlHandle { get; set; }

		// Token: 0x170080FC RID: 33020
		// (get) Token: 0x06019DB9 RID: 105913 RVA: 0x0093DF76 File Offset: 0x0093C176
		// (set) Token: 0x06019DBA RID: 105914 RVA: 0x0093DF7E File Offset: 0x0093C17E
		public string ObjectName { get; set; }

		// Token: 0x170080FD RID: 33021
		// (get) Token: 0x06019DBB RID: 105915 RVA: 0x0093DF87 File Offset: 0x0093C187
		// (set) Token: 0x06019DBC RID: 105916 RVA: 0x0093DF8F File Offset: 0x0093C18F
		public string ShowplanXml { get; set; }

		// Token: 0x170080FE RID: 33022
		// (get) Token: 0x06019DBD RID: 105917 RVA: 0x0093DF98 File Offset: 0x0093C198
		// (set) Token: 0x06019DBE RID: 105918 RVA: 0x0093DFA0 File Offset: 0x0093C1A0
		public string DatabaseName { get; set; }

		// Token: 0x170080FF RID: 33023
		// (get) Token: 0x06019DBF RID: 105919 RVA: 0x0093DFA9 File Offset: 0x0093C1A9
		public override string EventName
		{
			get
			{
				return "sqlserver.query_post_compilation_showplan";
			}
		}

		// Token: 0x06019DC0 RID: 105920 RVA: 0x0093DFB0 File Offset: 0x0093C1B0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SourceDatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.NestLevel = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.EstimatedRows = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.EstimatedCost = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.RecompileCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.BeginOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.EndOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.PlanHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 12:
				this.SqlHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 13:
				this.ObjectName = value;
				return;
			case 14:
				this.ShowplanXml = value;
				return;
			case 15:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
