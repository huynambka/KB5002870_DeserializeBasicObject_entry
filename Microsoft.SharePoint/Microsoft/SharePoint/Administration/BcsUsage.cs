using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200005F RID: 95
	internal class BcsUsage : SPSimpleUsageEvent
	{
		// Token: 0x06000390 RID: 912 RVA: 0x0007811C File Offset: 0x0007631C
		public BcsUsage(string pBcsRequestName, string pBcsSystem, string pBcsMethod, string pBcsLobsystemId, string pBcsEntityId, int pBcsEntityCount, string pBcsReservedFieldOne, string pBcsReservedFieldTwo)
		{
			this.BcsRequestName = pBcsRequestName;
			this.BcsSystem = pBcsSystem;
			this.BcsMethod = pBcsMethod;
			this.BcsLobsystemId = pBcsLobsystemId;
			this.BcsEntityId = pBcsEntityId;
			this.BcsEntityCount = pBcsEntityCount;
			this.BcsReservedFieldOne = pBcsReservedFieldOne;
			this.BcsReservedFieldTwo = pBcsReservedFieldTwo;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0007816C File Offset: 0x0007636C
		internal BcsUsage()
		{
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00078174 File Offset: 0x00076374
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "BcsRequestName", this.BcsRequestName },
					{ "BcsSystem", this.BcsSystem },
					{ "BcsMethod", this.BcsMethod },
					{ "BcsLobsystemId", this.BcsLobsystemId },
					{ "BcsEntityId", this.BcsEntityId },
					{ "BcsEntityCount", this.BcsEntityCount },
					{ "BcsReservedFieldOne", this.BcsReservedFieldOne },
					{ "BcsReservedFieldTwo", this.BcsReservedFieldTwo }
				};
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00078215 File Offset: 0x00076415
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("BcsUsage", this.PropertyDictionary);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00078228 File Offset: 0x00076428
		public static void WriteLog(string pBcsRequestName, string pBcsSystem, string pBcsMethod, string pBcsLobsystemId, string pBcsEntityId, int pBcsEntityCount, string pBcsReservedFieldOne, string pBcsReservedFieldTwo)
		{
			SPSimpleUsageEventLog.WriteLog("BcsUsage", new Dictionary<string, object>
			{
				{ "BcsRequestName", pBcsRequestName },
				{ "BcsSystem", pBcsSystem },
				{ "BcsMethod", pBcsMethod },
				{ "BcsLobsystemId", pBcsLobsystemId },
				{ "BcsEntityId", pBcsEntityId },
				{ "BcsEntityCount", pBcsEntityCount },
				{ "BcsReservedFieldOne", pBcsReservedFieldOne },
				{ "BcsReservedFieldTwo", pBcsReservedFieldTwo }
			});
		}

		// Token: 0x040001D2 RID: 466
		internal string BcsRequestName;

		// Token: 0x040001D3 RID: 467
		internal string BcsSystem;

		// Token: 0x040001D4 RID: 468
		internal string BcsMethod;

		// Token: 0x040001D5 RID: 469
		internal string BcsLobsystemId;

		// Token: 0x040001D6 RID: 470
		internal string BcsEntityId;

		// Token: 0x040001D7 RID: 471
		internal int BcsEntityCount;

		// Token: 0x040001D8 RID: 472
		internal string BcsReservedFieldOne;

		// Token: 0x040001D9 RID: 473
		internal string BcsReservedFieldTwo;
	}
}
