using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime;

[Guid("959520A4-751A-4CEA-B3D4-B1B138708526")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFlightGlobalVersion : SPPersistedObject
{
	private const string ObjectName = "SPFlightGlobalVersion";

	[Persisted]
	private long highestGlobalVersion;

	[Persisted]
	private long highestFoRGlobalVersion;

	public long HighestGlobalVersion
	{
		get
		{
			return highestGlobalVersion;
		}
		private set
		{
			highestGlobalVersion = value;
		}
	}

	internal long HighestFoRGlobalVersion
	{
		get
		{
			return highestFoRGlobalVersion;
		}
		private set
		{
			highestFoRGlobalVersion = value;
		}
	}

	public SPFlightGlobalVersion()
	{
	}

	internal SPFlightGlobalVersion(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}

	internal static SPFlightGlobalVersion SetHighestGlobalVersion(long highestGlobalVersion)
	{
		SPFlightGlobalVersion instanceForce = GetInstanceForce();
		if (instanceForce.HighestGlobalVersion != highestGlobalVersion)
		{
			instanceForce.HighestGlobalVersion = highestGlobalVersion;
			instanceForce.Update();
		}
		ULS.SendTraceTag(3989888u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "Flights with global version up to {0} (inclusive) have been deployed into configDB", highestGlobalVersion);
		return instanceForce;
	}

	internal static SPFlightGlobalVersion SetHighestFoRGlobalVersion(long highestFoRGlobalVersion)
	{
		SPFlightGlobalVersion instanceForce = GetInstanceForce();
		if (instanceForce.HighestFoRGlobalVersion != highestFoRGlobalVersion)
		{
			instanceForce.HighestFoRGlobalVersion = highestFoRGlobalVersion;
			instanceForce.Update();
		}
		ULS.SendTraceTag(19226829u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "F.o.R. Flights with global version up to {0} (inclusive) have been deployed into configDB", highestFoRGlobalVersion);
		return instanceForce;
	}

	internal static SPFlightGlobalVersion IncrementHighestFoRGlobalVersion()
	{
		SPFlightGlobalVersion instanceForce = GetInstanceForce();
		instanceForce.HighestFoRGlobalVersion++;
		instanceForce.Update();
		ULS.SendTraceTag(19226830u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "F.o.R. Flights with global version incremented to {0} (inclusive) into configDB", instanceForce.HighestFoRGlobalVersion);
		return instanceForce;
	}

	internal static long GetHighestGlobalVersion()
	{
		SPFlightGlobalVersion instance = GetInstance();
		if (instance != null)
		{
			return instance.HighestGlobalVersion;
		}
		return -1L;
	}

	internal static long GetHighestFoRGlobalVersion()
	{
		SPFlightGlobalVersion instance = GetInstance();
		if (instance != null)
		{
			return instance.HighestFoRGlobalVersion;
		}
		return -1L;
	}

	internal static SPFlightGlobalVersion GetInstance()
	{
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
		}
		return local.GetChild<SPFlightGlobalVersion>("SPFlightGlobalVersion");
	}

	internal static SPFlightGlobalVersion GetInstanceForce()
	{
		SPFlightGlobalVersion sPFlightGlobalVersion = GetInstance();
		if (sPFlightGlobalVersion == null)
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
			}
			sPFlightGlobalVersion = new SPFlightGlobalVersion("SPFlightGlobalVersion", local, Guid.NewGuid());
			sPFlightGlobalVersion.HighestGlobalVersion = -1L;
			sPFlightGlobalVersion.Update();
		}
		return sPFlightGlobalVersion;
	}
}
