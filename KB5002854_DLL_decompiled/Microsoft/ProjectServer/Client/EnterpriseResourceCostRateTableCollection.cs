using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EnterpriseResourceCostRateTableCollection", ServerTypeId = "{212abd84-f3f4-4bc1-a5cd-20621367d12e}")]
public class EnterpriseResourceCostRateTableCollection : ClientObjectCollection<EnterpriseResourceCostRateTable>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public EnterpriseResourceCostRateTableCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public EnterpriseResourceCostRateTable GetByName(CostRateTableName name)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new EnterpriseResourceCostRateTable(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByName", new object[1] { name }));
	}
}
