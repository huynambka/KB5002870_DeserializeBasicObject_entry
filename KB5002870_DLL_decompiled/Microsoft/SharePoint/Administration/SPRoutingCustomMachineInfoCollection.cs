using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("954BC945-7DA0-403D-96BF-BA2671909D71")]
internal class SPRoutingCustomMachineInfoCollection : SPPersistedChildCollection<SPRoutingCustomMachineInfo>
{
	public override SPRoutingCustomMachineInfo this[string name] => base[SPRoutingMachineInfo.GetMachineAddress(name)];

	public SPRoutingCustomMachineInfoCollection(SPRequestManagementSettings parent)
		: base((SPPersistedObject)parent)
	{
	}
}
