using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AB6 RID: 6838
	[Guid("959520A4-751A-4CEA-B3D4-B1B138708526")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFlightGlobalVersion : SPPersistedObject
	{
		// Token: 0x170053D5 RID: 21461
		// (get) Token: 0x06011147 RID: 69959 RVA: 0x0069D73C File Offset: 0x0069B93C
		// (set) Token: 0x06011148 RID: 69960 RVA: 0x0069D744 File Offset: 0x0069B944
		public long HighestGlobalVersion
		{
			get
			{
				return this.highestGlobalVersion;
			}
			private set
			{
				this.highestGlobalVersion = value;
			}
		}

		// Token: 0x170053D6 RID: 21462
		// (get) Token: 0x06011149 RID: 69961 RVA: 0x0069D74D File Offset: 0x0069B94D
		// (set) Token: 0x0601114A RID: 69962 RVA: 0x0069D755 File Offset: 0x0069B955
		internal long HighestFoRGlobalVersion
		{
			get
			{
				return this.highestFoRGlobalVersion;
			}
			private set
			{
				this.highestFoRGlobalVersion = value;
			}
		}

		// Token: 0x0601114B RID: 69963 RVA: 0x0069D75E File Offset: 0x0069B95E
		public SPFlightGlobalVersion()
		{
		}

		// Token: 0x0601114C RID: 69964 RVA: 0x0069D766 File Offset: 0x0069B966
		internal SPFlightGlobalVersion(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x0601114D RID: 69965 RVA: 0x0069D774 File Offset: 0x0069B974
		internal static SPFlightGlobalVersion SetHighestGlobalVersion(long highestGlobalVersion)
		{
			SPFlightGlobalVersion instanceForce = SPFlightGlobalVersion.GetInstanceForce();
			if (instanceForce.HighestGlobalVersion != highestGlobalVersion)
			{
				instanceForce.HighestGlobalVersion = highestGlobalVersion;
				instanceForce.Update();
			}
			ULS.SendTraceTag(3989888U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "Flights with global version up to {0} (inclusive) have been deployed into configDB", new object[] { highestGlobalVersion });
			return instanceForce;
		}

		// Token: 0x0601114E RID: 69966 RVA: 0x0069D7C8 File Offset: 0x0069B9C8
		internal static SPFlightGlobalVersion SetHighestFoRGlobalVersion(long highestFoRGlobalVersion)
		{
			SPFlightGlobalVersion instanceForce = SPFlightGlobalVersion.GetInstanceForce();
			if (instanceForce.HighestFoRGlobalVersion != highestFoRGlobalVersion)
			{
				instanceForce.HighestFoRGlobalVersion = highestFoRGlobalVersion;
				instanceForce.Update();
			}
			ULS.SendTraceTag(19226829U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "F.o.R. Flights with global version up to {0} (inclusive) have been deployed into configDB", new object[] { highestFoRGlobalVersion });
			return instanceForce;
		}

		// Token: 0x0601114F RID: 69967 RVA: 0x0069D81C File Offset: 0x0069BA1C
		internal static SPFlightGlobalVersion IncrementHighestFoRGlobalVersion()
		{
			SPFlightGlobalVersion instanceForce = SPFlightGlobalVersion.GetInstanceForce();
			instanceForce.HighestFoRGlobalVersion += 1L;
			instanceForce.Update();
			ULS.SendTraceTag(19226830U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "F.o.R. Flights with global version incremented to {0} (inclusive) into configDB", new object[] { instanceForce.HighestFoRGlobalVersion });
			return instanceForce;
		}

		// Token: 0x06011150 RID: 69968 RVA: 0x0069D874 File Offset: 0x0069BA74
		internal static long GetHighestGlobalVersion()
		{
			SPFlightGlobalVersion instance = SPFlightGlobalVersion.GetInstance();
			if (instance != null)
			{
				return instance.HighestGlobalVersion;
			}
			return -1L;
		}

		// Token: 0x06011151 RID: 69969 RVA: 0x0069D89C File Offset: 0x0069BA9C
		internal static long GetHighestFoRGlobalVersion()
		{
			SPFlightGlobalVersion instance = SPFlightGlobalVersion.GetInstance();
			if (instance != null)
			{
				return instance.HighestFoRGlobalVersion;
			}
			return -1L;
		}

		// Token: 0x06011152 RID: 69970 RVA: 0x0069D8C4 File Offset: 0x0069BAC4
		internal static SPFlightGlobalVersion GetInstance()
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
			}
			return local.GetChild<SPFlightGlobalVersion>("SPFlightGlobalVersion");
		}

		// Token: 0x06011153 RID: 69971 RVA: 0x0069D8F8 File Offset: 0x0069BAF8
		internal static SPFlightGlobalVersion GetInstanceForce()
		{
			SPFlightGlobalVersion spflightGlobalVersion = SPFlightGlobalVersion.GetInstance();
			if (spflightGlobalVersion == null)
			{
				SPFarm local = SPFarm.Local;
				if (local == null)
				{
					throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
				}
				spflightGlobalVersion = new SPFlightGlobalVersion("SPFlightGlobalVersion", local, Guid.NewGuid());
				spflightGlobalVersion.HighestGlobalVersion = -1L;
				spflightGlobalVersion.Update();
			}
			return spflightGlobalVersion;
		}

		// Token: 0x0400AF0A RID: 44810
		private const string ObjectName = "SPFlightGlobalVersion";

		// Token: 0x0400AF0B RID: 44811
		[Persisted]
		private long highestGlobalVersion;

		// Token: 0x0400AF0C RID: 44812
		[Persisted]
		private long highestFoRGlobalVersion;
	}
}
