using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EnterpriseResourceCostRateCollection", ServerTypeId = "{716d9f4b-550f-4131-8224-bfaeceedf893}")]
public class EnterpriseResourceCostRateCollection : ClientObjectCollection<EnterpriseResourceCostRate>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public EnterpriseResourceCostRateCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public EnterpriseResourceCostRate Add(CostRateCreationInformation parameters)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new EnterpriseResourceCostRate(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
	}

	[Remote]
	public ClientResult<bool> Remove(EnterpriseResourceCostRate costRate)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[1] { costRate });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
