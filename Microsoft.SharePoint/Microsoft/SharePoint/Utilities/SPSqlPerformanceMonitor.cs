using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020D9 RID: 8409
	internal abstract class SPSqlPerformanceMonitor : SPSystemPerformanceMonitor
	{
		// Token: 0x170062B5 RID: 25269
		// (get) Token: 0x06014A16 RID: 84502 RVA: 0x007FC3EA File Offset: 0x007FA5EA
		// (set) Token: 0x06014A17 RID: 84503 RVA: 0x007FC3F2 File Offset: 0x007FA5F2
		public float MinValue
		{
			get
			{
				return this.m_MinValue;
			}
			set
			{
				if (value > this.m_MaxValue)
				{
					throw new ArgumentException(SPResource.GetString("PerformonaceCounterMaxMinValueNotMatch", new object[0]));
				}
				this.m_MinValue = value;
			}
		}

		// Token: 0x170062B6 RID: 25270
		// (get) Token: 0x06014A18 RID: 84504 RVA: 0x007FC41A File Offset: 0x007FA61A
		// (set) Token: 0x06014A19 RID: 84505 RVA: 0x007FC422 File Offset: 0x007FA622
		public float MaxValue
		{
			get
			{
				return this.m_MaxValue;
			}
			set
			{
				if (value <= this.m_MinValue)
				{
					throw new ArgumentException(SPResource.GetString("PerformonaceCounterMaxMinValueNotMatch", new object[0]));
				}
				this.m_MaxValue = value;
			}
		}

		// Token: 0x170062B7 RID: 25271
		// (get) Token: 0x06014A1A RID: 84506 RVA: 0x007FC44A File Offset: 0x007FA64A
		public override string Computer
		{
			get
			{
				return this.m_Database.Server.Address;
			}
		}

		// Token: 0x06014A1B RID: 84507 RVA: 0x007FC45C File Offset: 0x007FA65C
		public SPSqlPerformanceMonitor(SPDatabase database)
		{
			this.m_Database = database;
		}

		// Token: 0x06014A1C RID: 84508 RVA: 0x007FC476 File Offset: 0x007FA676
		public SPSqlPerformanceMonitor(SPDatabase database, uint min, uint max)
		{
			this.m_Database = database;
			this.m_MinValue = min;
			this.m_MaxValue = max;
		}

		// Token: 0x0400D750 RID: 55120
		protected SPDatabase m_Database;

		// Token: 0x0400D751 RID: 55121
		protected float m_MinValue;

		// Token: 0x0400D752 RID: 55122
		protected float m_MaxValue = float.MaxValue;
	}
}
