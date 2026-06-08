using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("5CE8E9C1-B87B-4355-BFFD-525575E29F88")]
internal class SPRoutingFarmMachineInfoCollection : SPPersistedChildCollection<SPRoutingFarmMachineInfo>
{
	public override SPRoutingFarmMachineInfo this[string name] => base[SPRoutingMachineInfo.GetMachineAddress(name)];

	public SPRoutingFarmMachineInfoCollection(SPRequestManagementSettings parent)
		: base((SPPersistedObject)parent)
	{
	}
}
