using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Administration;

[Guid("E4670A0B-0899-4fA2-8EE6-81F21DC1CC60")]
internal sealed class OSSVssDiscoveryHelper : SPVssDiscoveryHelper
{
	internal static string strObjectName = "OfficeServerVssComponentDiscoveryHelper";

	public OSSVssDiscoveryHelper()
	{
	}

	internal OSSVssDiscoveryHelper(string name)
		: base(name)
	{
	}

	public override Collection<SPVssComponentDefinition> Run()
	{
		return new SearchHelper().VssComponentList;
	}

	internal static void Register()
	{
		OSSVssDiscoveryHelper oSSVssDiscoveryHelper = new OSSVssDiscoveryHelper(strObjectName);
		((SPPersistedObject)oSSVssDiscoveryHelper).Update(true);
	}
}
