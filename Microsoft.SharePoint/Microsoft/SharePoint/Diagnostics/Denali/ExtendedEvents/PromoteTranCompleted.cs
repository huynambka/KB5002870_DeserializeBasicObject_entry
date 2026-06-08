using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029E6 RID: 10726
	internal sealed class PromoteTranCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x170080D1 RID: 32977
		// (get) Token: 0x06019D5B RID: 105819 RVA: 0x0093DA67 File Offset: 0x0093BC67
		// (set) Token: 0x06019D5C RID: 105820 RVA: 0x0093DA6F File Offset: 0x0093BC6F
		public int ErrorNumber { get; set; }

		// Token: 0x170080D2 RID: 32978
		// (get) Token: 0x06019D5D RID: 105821 RVA: 0x0093DA78 File Offset: 0x0093BC78
		// (set) Token: 0x06019D5E RID: 105822 RVA: 0x0093DA80 File Offset: 0x0093BC80
		public bool Success { get; set; }

		// Token: 0x170080D3 RID: 32979
		// (get) Token: 0x06019D5F RID: 105823 RVA: 0x0093DA89 File Offset: 0x0093BC89
		// (set) Token: 0x06019D60 RID: 105824 RVA: 0x0093DA91 File Offset: 0x0093BC91
		public byte[] DtcTrasactionToken { get; set; }

		// Token: 0x170080D4 RID: 32980
		// (get) Token: 0x06019D61 RID: 105825 RVA: 0x0093DA9A File Offset: 0x0093BC9A
		public override string EventName
		{
			get
			{
				return "sqlserver.promote_tran_completed";
			}
		}

		// Token: 0x06019D62 RID: 105826 RVA: 0x0093DAA4 File Offset: 0x0093BCA4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DtcTrasactionToken = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
