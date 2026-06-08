using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AC8 RID: 10952
	internal sealed class AssertFired : SqlExtendedEvent
	{
		// Token: 0x1700843A RID: 33850
		// (get) Token: 0x0601A4D0 RID: 107728 RVA: 0x0094573D File Offset: 0x0094393D
		// (set) Token: 0x0601A4D1 RID: 107729 RVA: 0x00945745 File Offset: 0x00943945
		public SqlosAssertType AssertType { get; set; }

		// Token: 0x1700843B RID: 33851
		// (get) Token: 0x0601A4D2 RID: 107730 RVA: 0x0094574E File Offset: 0x0094394E
		// (set) Token: 0x0601A4D3 RID: 107731 RVA: 0x00945756 File Offset: 0x00943956
		public uint LineNumber { get; set; }

		// Token: 0x1700843C RID: 33852
		// (get) Token: 0x0601A4D4 RID: 107732 RVA: 0x0094575F File Offset: 0x0094395F
		// (set) Token: 0x0601A4D5 RID: 107733 RVA: 0x00945767 File Offset: 0x00943967
		public string Expression { get; set; }

		// Token: 0x1700843D RID: 33853
		// (get) Token: 0x0601A4D6 RID: 107734 RVA: 0x00945770 File Offset: 0x00943970
		// (set) Token: 0x0601A4D7 RID: 107735 RVA: 0x00945778 File Offset: 0x00943978
		public string FilePath { get; set; }

		// Token: 0x1700843E RID: 33854
		// (get) Token: 0x0601A4D8 RID: 107736 RVA: 0x00945781 File Offset: 0x00943981
		// (set) Token: 0x0601A4D9 RID: 107737 RVA: 0x00945789 File Offset: 0x00943989
		public string Description { get; set; }

		// Token: 0x1700843F RID: 33855
		// (get) Token: 0x0601A4DA RID: 107738 RVA: 0x00945792 File Offset: 0x00943992
		public override string EventName
		{
			get
			{
				return "sqlos.assert_fired";
			}
		}

		// Token: 0x0601A4DB RID: 107739 RVA: 0x0094579C File Offset: 0x0094399C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AssertType = (SqlosAssertType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LineNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Expression = value;
				return;
			case 3:
				this.FilePath = value;
				return;
			case 4:
				this.Description = value;
				return;
			default:
				return;
			}
		}
	}
}
