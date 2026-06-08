using System;
using Cil.Loggers;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020B1 RID: 8369
	internal class SPAutoLogger<T> : AutoLoggerBase<T> where T : new()
	{
		// Token: 0x060148C0 RID: 84160 RVA: 0x007F461C File Offset: 0x007F281C
		public SPAutoLogger()
			: this((default(T) == null) ? new T() : default(T))
		{
		}

		// Token: 0x060148C1 RID: 84161 RVA: 0x007F464F File Offset: 0x007F284F
		public SPAutoLogger(T eventObj)
			: base(eventObj)
		{
		}

		// Token: 0x060148C2 RID: 84162 RVA: 0x007F4658 File Offset: 0x007F2858
		public override void LogEvent(T eventObj)
		{
			SPLogger.LogEvent(eventObj, SPLogLevel.Information, "LogEvent", "d:\\dbs\\el\\zlt\\dev\\otools\\inc\\sts\\stsom\\utilities\\SPLogger.cs", 807);
		}
	}
}
