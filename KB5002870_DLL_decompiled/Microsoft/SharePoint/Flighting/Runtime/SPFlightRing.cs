using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime;

[Guid("307e440e-68bf-4db2-ade5-a1732933b68b")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPFlightRing : SPPersistedObject
{
	private const string ObjectName = "SPFlightRing";

	private const int InitializeAttemptCountMax = 3;

	private static object s_lock = new object();

	[Persisted]
	private string m_flightingRing;

	internal string FlightingRing
	{
		get
		{
			return m_flightingRing;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_flightingRing = string.Empty;
				return;
			}
			if (Enum.TryParse<AllowedFlightingRing>(value, ignoreCase: true, out var result))
			{
				m_flightingRing = Enum.GetName(typeof(AllowedFlightingRing), result);
				return;
			}
			throw new InvalidOperationException("Operation failed. Invalid ring type specified.");
		}
	}

	internal static SPFlightRing Local
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject"));
			}
			return local.GetChild<SPFlightRing>("SPFlightRing");
		}
	}

	public SPFlightRing()
	{
	}

	internal SPFlightRing(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}

	internal static void EnsureInitialized()
	{
		int num = 0;
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject"));
		}
		while (num < 3)
		{
			try
			{
				if (Local != null)
				{
					break;
				}
				lock (s_lock)
				{
					if (!(Local != null))
					{
						if (num >= 3)
						{
							ULS.SendTraceTag(18691995u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Abort SPFlightRing initialization - reach max retry.", FlightHelper.GetCurrentAppDomain());
						}
						else
						{
							num++;
							SPFlightRing sPFlightRing = new SPFlightRing("SPFlightRing", local, Guid.NewGuid());
							sPFlightRing.Update();
						}
					}
					break;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18691996u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} SPFlightRing initialization failed - retry {1}. Message: {2}\tStackTrace: {3}", FlightHelper.GetCurrentAppDomain(), num, ex.Message, ex.StackTrace);
			}
		}
	}
}
