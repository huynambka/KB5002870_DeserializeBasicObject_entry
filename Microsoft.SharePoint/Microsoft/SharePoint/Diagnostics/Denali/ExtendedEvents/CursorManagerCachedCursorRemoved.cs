using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028CC RID: 10444
	internal sealed class CursorManagerCachedCursorRemoved : SqlDenaliExtendedEvent
	{
		// Token: 0x170079A4 RID: 31140
		// (get) Token: 0x06018DE7 RID: 101863 RVA: 0x0092D175 File Offset: 0x0092B375
		// (set) Token: 0x06018DE8 RID: 101864 RVA: 0x0092D17D File Offset: 0x0092B37D
		public ulong Count { get; set; }

		// Token: 0x170079A5 RID: 31141
		// (get) Token: 0x06018DE9 RID: 101865 RVA: 0x0092D186 File Offset: 0x0092B386
		// (set) Token: 0x06018DEA RID: 101866 RVA: 0x0092D18E File Offset: 0x0092B38E
		public uint CursorType { get; set; }

		// Token: 0x170079A6 RID: 31142
		// (get) Token: 0x06018DEB RID: 101867 RVA: 0x0092D197 File Offset: 0x0092B397
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cached_cursor_removed";
			}
		}

		// Token: 0x06018DEC RID: 101868 RVA: 0x0092D1A0 File Offset: 0x0092B3A0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CursorType = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
