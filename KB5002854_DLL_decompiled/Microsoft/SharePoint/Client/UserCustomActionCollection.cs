using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.UserCustomActionCollection", ServerTypeId = "{70d1cb2d-d304-4d96-9b54-74b3f400fa28}")]
public sealed class UserCustomActionCollection : ClientObjectCollection<UserCustomAction>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public UserCustomActionCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public UserCustomAction GetById(Guid id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, UserCustomAction> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, UserCustomAction>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, UserCustomAction>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		UserCustomAction value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new UserCustomAction(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}

	[Remote]
	public void Clear()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Clear", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public UserCustomAction Add()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		UserCustomAction userCustomAction = new UserCustomAction(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", (object[])null));
		((ClientObjectCollection)this).AddChild((ClientObject)(object)userCustomAction);
		return userCustomAction;
	}
}
