using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028CA RID: 10442
	internal sealed class CursorImplicitConversion : SqlDenaliExtendedEvent
	{
		// Token: 0x1700799D RID: 31133
		// (get) Token: 0x06018DD7 RID: 101847 RVA: 0x0092D069 File Offset: 0x0092B269
		// (set) Token: 0x06018DD8 RID: 101848 RVA: 0x0092D071 File Offset: 0x0092B271
		public SqlserverCursorType FinalCursorType { get; set; }

		// Token: 0x1700799E RID: 31134
		// (get) Token: 0x06018DD9 RID: 101849 RVA: 0x0092D07A File Offset: 0x0092B27A
		// (set) Token: 0x06018DDA RID: 101850 RVA: 0x0092D082 File Offset: 0x0092B282
		public int ProtocolExecutionId { get; set; }

		// Token: 0x1700799F RID: 31135
		// (get) Token: 0x06018DDB RID: 101851 RVA: 0x0092D08B File Offset: 0x0092B28B
		// (set) Token: 0x06018DDC RID: 101852 RVA: 0x0092D093 File Offset: 0x0092B293
		public SqlserverCursorType InitialCursorType { get; set; }

		// Token: 0x170079A0 RID: 31136
		// (get) Token: 0x06018DDD RID: 101853 RVA: 0x0092D09C File Offset: 0x0092B29C
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_implicit_conversion";
			}
		}

		// Token: 0x06018DDE RID: 101854 RVA: 0x0092D0A4 File Offset: 0x0092B2A4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FinalCursorType = (SqlserverCursorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ProtocolExecutionId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.InitialCursorType = (SqlserverCursorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
