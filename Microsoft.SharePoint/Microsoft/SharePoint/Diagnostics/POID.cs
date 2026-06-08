using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002C52 RID: 11346
	internal sealed class POID : POIDBase
	{
		// Token: 0x0601B4FD RID: 111869 RVA: 0x00961DFB File Offset: 0x0095FFFB
		private POID(uint value)
			: base(value)
		{
		}

		// Token: 0x17008A8D RID: 35469
		// (get) Token: 0x0601B4FE RID: 111870 RVA: 0x00961E04 File Offset: 0x00960004
		public static POID MssGathererInstance_Obj
		{
			get
			{
				if (POID._MssGathererInstance_Obj == null)
				{
					POID._MssGathererInstance_Obj = new POID(282890973U);
				}
				return POID._MssGathererInstance_Obj;
			}
		}

		// Token: 0x17008A8E RID: 35470
		// (get) Token: 0x0601B4FF RID: 111871 RVA: 0x00961E21 File Offset: 0x00960021
		public static POID MssGathererDBInstance_Obj
		{
			get
			{
				if (POID._MssGathererDBInstance_Obj == null)
				{
					POID._MssGathererDBInstance_Obj = new POID(1261262259U);
				}
				return POID._MssGathererDBInstance_Obj;
			}
		}

		// Token: 0x17008A8F RID: 35471
		// (get) Token: 0x0601B500 RID: 111872 RVA: 0x00961E3E File Offset: 0x0096003E
		public static POID MssContentPIInstance_Obj
		{
			get
			{
				if (POID._MssContentPIInstance_Obj == null)
				{
					POID._MssContentPIInstance_Obj = new POID(1951326328U);
				}
				return POID._MssContentPIInstance_Obj;
			}
		}

		// Token: 0x17008A90 RID: 35472
		// (get) Token: 0x0601B501 RID: 111873 RVA: 0x00961E5B File Offset: 0x0096005B
		public static POID MssAzurePIInstance_Obj
		{
			get
			{
				if (POID._MssAzurePIInstance_Obj == null)
				{
					POID._MssAzurePIInstance_Obj = new POID(308315505U);
				}
				return POID._MssAzurePIInstance_Obj;
			}
		}

		// Token: 0x17008A91 RID: 35473
		// (get) Token: 0x0601B502 RID: 111874 RVA: 0x00961E78 File Offset: 0x00960078
		public static POID MssQueryProcessor_Obj
		{
			get
			{
				if (POID._MssQueryProcessor_Obj == null)
				{
					POID._MssQueryProcessor_Obj = new POID(1327511247U);
				}
				return POID._MssQueryProcessor_Obj;
			}
		}

		// Token: 0x17008A92 RID: 35474
		// (get) Token: 0x0601B503 RID: 111875 RVA: 0x00961E95 File Offset: 0x00960095
		public static POID MssGathererDatabaseComponent_Obj
		{
			get
			{
				if (POID._MssGathererDatabaseComponent_Obj == null)
				{
					POID._MssGathererDatabaseComponent_Obj = new POID(961158242U);
				}
				return POID._MssGathererDatabaseComponent_Obj;
			}
		}

		// Token: 0x17008A93 RID: 35475
		// (get) Token: 0x0601B504 RID: 111876 RVA: 0x00961EB2 File Offset: 0x009600B2
		public static POID WSSInstance_Obj
		{
			get
			{
				if (POID._WSSInstance_Obj == null)
				{
					POID._WSSInstance_Obj = new POID(1657890463U);
				}
				return POID._WSSInstance_Obj;
			}
		}

		// Token: 0x17008A94 RID: 35476
		// (get) Token: 0x0601B505 RID: 111877 RVA: 0x00961ECF File Offset: 0x009600CF
		public static POID AuditingEvents
		{
			get
			{
				if (POID._AuditingEvents == null)
				{
					POID._AuditingEvents = new POID(971691855U);
				}
				return POID._AuditingEvents;
			}
		}

		// Token: 0x17008A95 RID: 35477
		// (get) Token: 0x0601B506 RID: 111878 RVA: 0x00961EEC File Offset: 0x009600EC
		public static POID WSSUserCodeProcessPoolInstance_Obj
		{
			get
			{
				if (POID._WSSUserCodeProcessPoolInstance_Obj == null)
				{
					POID._WSSUserCodeProcessPoolInstance_Obj = new POID(649219978U);
				}
				return POID._WSSUserCodeProcessPoolInstance_Obj;
			}
		}

		// Token: 0x17008A96 RID: 35478
		// (get) Token: 0x0601B507 RID: 111879 RVA: 0x00961F09 File Offset: 0x00960109
		public static POID SPDistributedCache_Obj
		{
			get
			{
				if (POID._SPDistributedCache_Obj == null)
				{
					POID._SPDistributedCache_Obj = new POID(1794410180U);
				}
				return POID._SPDistributedCache_Obj;
			}
		}

		// Token: 0x17008A97 RID: 35479
		// (get) Token: 0x0601B508 RID: 111880 RVA: 0x00961F26 File Offset: 0x00960126
		public static POID SPAuth_Obj
		{
			get
			{
				if (POID._SPAuth_Obj == null)
				{
					POID._SPAuth_Obj = new POID(155176505U);
				}
				return POID._SPAuth_Obj;
			}
		}

		// Token: 0x17008A98 RID: 35480
		// (get) Token: 0x0601B509 RID: 111881 RVA: 0x00961F43 File Offset: 0x00960143
		public static POID RequestManagement_Obj
		{
			get
			{
				if (POID._RequestManagement_Obj == null)
				{
					POID._RequestManagement_Obj = new POID(748799120U);
				}
				return POID._RequestManagement_Obj;
			}
		}

		// Token: 0x17008A99 RID: 35481
		// (get) Token: 0x0601B50A RID: 111882 RVA: 0x00961F60 File Offset: 0x00960160
		public static POID ULSTrace_Counters_Obj
		{
			get
			{
				if (POID._ULSTrace_Counters_Obj == null)
				{
					POID._ULSTrace_Counters_Obj = new POID(1905771613U);
				}
				return POID._ULSTrace_Counters_Obj;
			}
		}

		// Token: 0x17008A9A RID: 35482
		// (get) Token: 0x0601B50B RID: 111883 RVA: 0x00961F7D File Offset: 0x0096017D
		public static POID SiteMap_Obj
		{
			get
			{
				if (POID._SiteMap_Obj == null)
				{
					POID._SiteMap_Obj = new POID(1378772738U);
				}
				return POID._SiteMap_Obj;
			}
		}

		// Token: 0x17008A9B RID: 35483
		// (get) Token: 0x0601B50C RID: 111884 RVA: 0x00961F9A File Offset: 0x0096019A
		public static POID BdcOnline_Obj
		{
			get
			{
				if (POID._BdcOnline_Obj == null)
				{
					POID._BdcOnline_Obj = new POID(2036165220U);
				}
				return POID._BdcOnline_Obj;
			}
		}

		// Token: 0x04014C19 RID: 85017
		private static POID _MssGathererInstance_Obj;

		// Token: 0x04014C1A RID: 85018
		private static POID _MssGathererDBInstance_Obj;

		// Token: 0x04014C1B RID: 85019
		private static POID _MssContentPIInstance_Obj;

		// Token: 0x04014C1C RID: 85020
		private static POID _MssAzurePIInstance_Obj;

		// Token: 0x04014C1D RID: 85021
		private static POID _MssQueryProcessor_Obj;

		// Token: 0x04014C1E RID: 85022
		private static POID _MssGathererDatabaseComponent_Obj;

		// Token: 0x04014C1F RID: 85023
		private static POID _WSSInstance_Obj;

		// Token: 0x04014C20 RID: 85024
		private static POID _AuditingEvents;

		// Token: 0x04014C21 RID: 85025
		private static POID _WSSUserCodeProcessPoolInstance_Obj;

		// Token: 0x04014C22 RID: 85026
		private static POID _SPDistributedCache_Obj;

		// Token: 0x04014C23 RID: 85027
		private static POID _SPAuth_Obj;

		// Token: 0x04014C24 RID: 85028
		private static POID _RequestManagement_Obj;

		// Token: 0x04014C25 RID: 85029
		private static POID _ULSTrace_Counters_Obj;

		// Token: 0x04014C26 RID: 85030
		private static POID _SiteMap_Obj;

		// Token: 0x04014C27 RID: 85031
		private static POID _BdcOnline_Obj;
	}
}
