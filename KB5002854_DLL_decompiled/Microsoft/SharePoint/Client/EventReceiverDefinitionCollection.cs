using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.EventReceiverDefinitionCollection", ServerTypeId = "{8aef5b03-f05e-46e9-9537-6c3aad574b7a}")]
public class EventReceiverDefinitionCollection : ClientObjectCollection<EventReceiverDefinition>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public EventReceiverDefinitionCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public EventReceiverDefinition GetById(Guid eventReceiverId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, EventReceiverDefinition> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, EventReceiverDefinition>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, EventReceiverDefinition>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		EventReceiverDefinition value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(eventReceiverId, out value2))
		{
			return value2;
		}
		value2 = new EventReceiverDefinition(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { eventReceiverId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[eventReceiverId] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public EventReceiverDefinition Add(EventReceiverDefinitionCreationInformation eventReceiverCreationInformation)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new EventReceiverDefinition(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { eventReceiverCreationInformation }));
	}
}
