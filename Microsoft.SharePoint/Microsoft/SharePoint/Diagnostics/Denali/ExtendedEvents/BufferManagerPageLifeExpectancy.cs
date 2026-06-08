using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028AE RID: 10414
	internal sealed class BufferManagerPageLifeExpectancy : SqlDenaliExtendedEvent
	{
		// Token: 0x170078FE RID: 30974
		// (get) Token: 0x06018C7D RID: 101501 RVA: 0x0092B931 File Offset: 0x00929B31
		// (set) Token: 0x06018C7E RID: 101502 RVA: 0x0092B939 File Offset: 0x00929B39
		public ulong Count { get; set; }

		// Token: 0x170078FF RID: 30975
		// (get) Token: 0x06018C7F RID: 101503 RVA: 0x0092B942 File Offset: 0x00929B42
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_manager_page_life_expectancy";
			}
		}

		// Token: 0x06018C80 RID: 101504 RVA: 0x0092B94C File Offset: 0x00929B4C
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
