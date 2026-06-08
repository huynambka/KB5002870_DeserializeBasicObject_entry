using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000F7 RID: 247
	internal class RUMActionDelta : BaseSlapiEvent
	{
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0008A354 File Offset: 0x00088554
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x0008A35C File Offset: 0x0008855C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Version { get; private set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0008A365 File Offset: 0x00088565
		// (set) Token: 0x06000919 RID: 2329 RVA: 0x0008A36D File Offset: 0x0008856D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Action { get; private set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x0008A376 File Offset: 0x00088576
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x0008A37E File Offset: 0x0008857E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LastSeenCorrelationId { get; private set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x0008A387 File Offset: 0x00088587
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x0008A38F File Offset: 0x0008858F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x0008A398 File Offset: 0x00088598
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x0008A3A0 File Offset: 0x000885A0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long BeginTime { get; private set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0008A3A9 File Offset: 0x000885A9
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0008A3B1 File Offset: 0x000885B1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int FirstChance { get; private set; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0008A3BA File Offset: 0x000885BA
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x0008A3C2 File Offset: 0x000885C2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NetworkDone { get; private set; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0008A3CB File Offset: 0x000885CB
		// (set) Token: 0x06000925 RID: 2341 RVA: 0x0008A3D3 File Offset: 0x000885D3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ServerTime { get; private set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0008A3DC File Offset: 0x000885DC
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x0008A3E4 File Offset: 0x000885E4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int EUPL { get; private set; }

		// Token: 0x06000928 RID: 2344 RVA: 0x0008A3F0 File Offset: 0x000885F0
		public RUMActionDelta(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Version", out obj) && obj is int)
			{
				this.Version = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Action", out obj) && obj is int)
			{
				this.Action = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("LastSeenCorrelationId", out obj))
			{
				this.LastSeenCorrelationId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BeginTime", out obj) && obj is long)
			{
				this.BeginTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("FirstChance", out obj) && obj is int)
			{
				this.FirstChance = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NetworkDone", out obj) && obj is int)
			{
				this.NetworkDone = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ServerTime", out obj) && obj is int)
			{
				this.ServerTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("EUPL", out obj) && obj is int)
			{
				this.EUPL = (int)obj;
			}
		}
	}
}
