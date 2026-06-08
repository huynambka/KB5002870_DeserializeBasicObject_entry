using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime;

[Guid("7c64a639-5920-412f-9816-1915c513beaa")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPProdCustomerSet : SPPersistedObject
{
	[Persisted]
	private int version;

	[Persisted]
	private string memberList;

	public int ProdCustomerSetVersion
	{
		get
		{
			return version;
		}
		internal set
		{
			version = value;
		}
	}

	public string ProdCustomerSetMemberList
	{
		get
		{
			return memberList;
		}
		internal set
		{
			memberList = value;
		}
	}

	internal static SPProdCustomerSetCollection ProdCustomerSets
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
			}
			return new SPProdCustomerSetCollection(local);
		}
	}

	public SPProdCustomerSet()
	{
	}

	internal SPProdCustomerSet(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
		version = -1;
	}

	internal static SPProdCustomerSet SetProdCustomerSet(string name, int version, string memberList, bool isDeleted)
	{
		if (isDeleted)
		{
			RemoveProdCustomerSet(name);
			return null;
		}
		return SetProdCustomerSet(name, version, memberList);
	}

	internal static SPProdCustomerSet GetProdCustomerSetByName(string name, bool ensure)
	{
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			throw new InvalidOperationException("Operation failed. The local farm cannot be found.");
		}
		SPProdCustomerSet sPProdCustomerSet = local.GetChild<SPProdCustomerSet>(name);
		if (sPProdCustomerSet == null)
		{
			ULS.SendTraceTag(21760202u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPProdCustomerSet object for {1} does not exist", FlightHelper.GetCurrentAppDomain(), name);
			if (ensure)
			{
				sPProdCustomerSet = new SPProdCustomerSet(name, local, Guid.NewGuid());
			}
		}
		else
		{
			ULS.SendTraceTag(21760203u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPProdCustomerSet object for {1} exists: version = {2}", FlightHelper.GetCurrentAppDomain(), name, sPProdCustomerSet.version);
		}
		return sPProdCustomerSet;
	}

	private static SPProdCustomerSet SetProdCustomerSet(string name, int version, string memberList)
	{
		SPProdCustomerSet group = GetProdCustomerSetByName(name, ensure: true);
		if (version <= group.version)
		{
			ULS.SendTraceTag(21760204u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: Try to set ProdCustomerSet {1} to a version ({2}) less than or equal to its current version ({3})", FlightHelper.GetCurrentAppDomain(), name, version, group.version);
			return group;
		}
		group.RunWithConcurrencyRetries(delegate
		{
			group.version = version;
			group.memberList = memberList;
			group.Update();
			SPProdCustomerSetGlobalVersion.IncrementHighestGlobalVersion();
		});
		return group;
	}

	private static void RemoveProdCustomerSet(string name)
	{
		SPProdCustomerSet prodCustomerSetByName = GetProdCustomerSetByName(name, ensure: false);
		if (prodCustomerSetByName != null)
		{
			prodCustomerSetByName.Delete();
			SPProdCustomerSetGlobalVersion.IncrementHighestGlobalVersion();
		}
	}
}
