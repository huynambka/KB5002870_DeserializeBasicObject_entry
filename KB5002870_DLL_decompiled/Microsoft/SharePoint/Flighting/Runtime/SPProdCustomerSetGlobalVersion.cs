using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime;

[Guid("1cd53db1-8361-48a2-8bcf-1e90754afd29")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPProdCustomerSetGlobalVersion : SPPersistedObject
{
	private const string ObjectName = "SPProdCustomerSetGlobalVersion";

	[Persisted]
	private long highestGlobalVersion;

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

	public SPProdCustomerSetGlobalVersion()
	{
	}

	internal SPProdCustomerSetGlobalVersion(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}

	internal static SPProdCustomerSetGlobalVersion SetHighestGlobalVersion(long highestGlobalVersion)
	{
		SPProdCustomerSetGlobalVersion instanceForce = GetInstanceForce();
		if (instanceForce.HighestGlobalVersion != highestGlobalVersion)
		{
			instanceForce.HighestGlobalVersion = highestGlobalVersion;
			instanceForce.Update();
		}
		ULS.SendTraceTag(21760205u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "ProdCustomerSet with global version up to {0} (inclusive) have been deployed into configDB", highestGlobalVersion);
		return instanceForce;
	}

	internal static SPProdCustomerSetGlobalVersion IncrementHighestGlobalVersion()
	{
		SPProdCustomerSetGlobalVersion instanceForce = GetInstanceForce();
		instanceForce.HighestGlobalVersion++;
		instanceForce.Update();
		ULS.SendTraceTag(21760206u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "ProdCustomerSet with global version up to {0} (inclusive) have been deployed into configDB", instanceForce.HighestGlobalVersion);
		return instanceForce;
	}

	internal static long GetHighestGlobalVersion()
	{
		SPProdCustomerSetGlobalVersion instance = GetInstance();
		if (instance != null)
		{
			return instance.HighestGlobalVersion;
		}
		return -1L;
	}

	internal static SPProdCustomerSetGlobalVersion GetInstance()
	{
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
		}
		return local.GetChild<SPProdCustomerSetGlobalVersion>("SPProdCustomerSetGlobalVersion");
	}

	internal static SPProdCustomerSetGlobalVersion GetInstanceForce()
	{
		SPProdCustomerSetGlobalVersion sPProdCustomerSetGlobalVersion = GetInstance();
		if (sPProdCustomerSetGlobalVersion == null)
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
			}
			sPProdCustomerSetGlobalVersion = new SPProdCustomerSetGlobalVersion("SPProdCustomerSetGlobalVersion", local, Guid.NewGuid());
			sPProdCustomerSetGlobalVersion.HighestGlobalVersion = -1L;
			sPProdCustomerSetGlobalVersion.Update();
		}
		return sPProdCustomerSetGlobalVersion;
	}
}
