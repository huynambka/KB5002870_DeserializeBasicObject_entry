using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.MicroService.MicroServiceManager", ServerTypeId = "{23ad6fb5-1bf9-4d1b-b0d5-28520e9f7d67}")]
public class MicroServiceManager : ClientObject
{
	public MicroServiceManager(ClientRuntimeContext context)
		: this(context, (ObjectPath)new ObjectPathConstructor(context, "{23ad6fb5-1bf9-4d1b-b0d5-28520e9f7d67}", (object[])null))
	{
	}//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	//IL_0013: Expected O, but got Unknown


	[EditorBrowsable(EditorBrowsableState.Never)]
	public MicroServiceManager(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public ClientResult<Guid> AddMicroserviceWorkItem(byte[] payLoad, int minutes, MicroServiceWorkItemProperties properties)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "AddMicroserviceWorkItem", new object[3] { payLoad, minutes, properties });
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<bool> DeleteMicroserviceWorkItem(Guid workItemId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteMicroserviceWorkItem", new object[1] { workItemId });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
