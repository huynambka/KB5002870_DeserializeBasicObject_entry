using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AB7 RID: 6839
	[Guid("307e440e-68bf-4db2-ade5-a1732933b68b")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPFlightRing : SPPersistedObject
	{
		// Token: 0x170053D7 RID: 21463
		// (get) Token: 0x06011154 RID: 69972 RVA: 0x0069D94E File Offset: 0x0069BB4E
		// (set) Token: 0x06011155 RID: 69973 RVA: 0x0069D958 File Offset: 0x0069BB58
		internal string FlightingRing
		{
			get
			{
				return this.m_flightingRing;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.m_flightingRing = string.Empty;
					return;
				}
				AllowedFlightingRing allowedFlightingRing;
				if (Enum.TryParse<AllowedFlightingRing>(value, true, out allowedFlightingRing))
				{
					this.m_flightingRing = Enum.GetName(typeof(AllowedFlightingRing), allowedFlightingRing);
					return;
				}
				throw new InvalidOperationException("Operation failed. Invalid ring type specified.");
			}
		}

		// Token: 0x170053D8 RID: 21464
		// (get) Token: 0x06011156 RID: 69974 RVA: 0x0069D9AC File Offset: 0x0069BBAC
		internal static SPFlightRing Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (local == null)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject", new object[0]));
				}
				return local.GetChild<SPFlightRing>("SPFlightRing");
			}
		}

		// Token: 0x06011157 RID: 69975 RVA: 0x0069D9F0 File Offset: 0x0069BBF0
		public SPFlightRing()
		{
		}

		// Token: 0x06011158 RID: 69976 RVA: 0x0069D9F8 File Offset: 0x0069BBF8
		internal SPFlightRing(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x06011159 RID: 69977 RVA: 0x0069DA04 File Offset: 0x0069BC04
		internal static void EnsureInitialized()
		{
			int i = 0;
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject", new object[0]));
			}
			while (i < 3)
			{
				try
				{
					if (SPFlightRing.Local != null)
					{
						break;
					}
					lock (SPFlightRing.s_lock)
					{
						if (SPFlightRing.Local != null)
						{
							break;
						}
						if (i >= 3)
						{
							ULS.SendTraceTag(18691995U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Abort SPFlightRing initialization - reach max retry.", new object[] { FlightHelper.GetCurrentAppDomain() });
							break;
						}
						i++;
						SPFlightRing spflightRing = new SPFlightRing("SPFlightRing", local, Guid.NewGuid());
						spflightRing.Update();
						break;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18691996U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} SPFlightRing initialization failed - retry {1}. Message: {2}\tStackTrace: {3}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						i,
						ex.Message,
						ex.StackTrace
					});
				}
			}
		}

		// Token: 0x0400AF0D RID: 44813
		private const string ObjectName = "SPFlightRing";

		// Token: 0x0400AF0E RID: 44814
		private const int InitializeAttemptCountMax = 3;

		// Token: 0x0400AF0F RID: 44815
		private static object s_lock = new object();

		// Token: 0x0400AF10 RID: 44816
		[Persisted]
		private string m_flightingRing;
	}
}
