using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("8CDBC3F2-4BA7-4A6E-BF73-48205086C4C0")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPServiceConfiguration : SPPersistedObject
{
	public static SPServiceConfiguration Default => GetDefault(SPFarm.Local);

	public SPServiceConfiguration()
	{
	}

	private SPServiceConfiguration(string name, SPFarm farm)
		: base(name, farm)
	{
	}

	private static SPServiceConfiguration GetDefault(SPFarm farm)
	{
		if (null == farm)
		{
			return null;
		}
		string defaultLocalObjectName = SPConstants.DefaultLocalObjectName;
		SPServiceConfiguration sPServiceConfiguration = farm.GetChild<SPServiceConfiguration>(defaultLocalObjectName);
		if (null == sPServiceConfiguration)
		{
			sPServiceConfiguration = new SPServiceConfiguration(defaultLocalObjectName, farm);
		}
		return sPServiceConfiguration;
	}
}
