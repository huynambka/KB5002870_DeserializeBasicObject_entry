using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002908 RID: 10504
	internal sealed class ExtentActivationCacheOverflow : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AAB RID: 31403
		// (get) Token: 0x06019031 RID: 102449 RVA: 0x0092F78D File Offset: 0x0092D98D
		// (set) Token: 0x06019032 RID: 102450 RVA: 0x0092F795 File Offset: 0x0092D995
		public uint CacheMaxCount { get; set; }

		// Token: 0x17007AAC RID: 31404
		// (get) Token: 0x06019033 RID: 102451 RVA: 0x0092F79E File Offset: 0x0092D99E
		// (set) Token: 0x06019034 RID: 102452 RVA: 0x0092F7A6 File Offset: 0x0092D9A6
		public uint CurrentOverflowCount { get; set; }

		// Token: 0x17007AAD RID: 31405
		// (get) Token: 0x06019035 RID: 102453 RVA: 0x0092F7AF File Offset: 0x0092D9AF
		public override string EventName
		{
			get
			{
				return "sqlserver.extent_activation_cache_overflow";
			}
		}

		// Token: 0x06019036 RID: 102454 RVA: 0x0092F7B8 File Offset: 0x0092D9B8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CacheMaxCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CurrentOverflowCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
