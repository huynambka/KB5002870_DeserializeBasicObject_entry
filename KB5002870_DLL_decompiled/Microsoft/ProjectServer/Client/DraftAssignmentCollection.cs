using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.DraftAssignmentCollection", ServerTypeId = "{fc63c328-5967-4990-a5a9-0c3e3c702b99}")]
public class DraftAssignmentCollection : ClientObjectCollection<DraftAssignment>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public DraftAssignmentCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public DraftAssignment GetById(string objectId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, DraftAssignment> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<string, DraftAssignment>)value;
		}
		else
		{
			dictionary = new Dictionary<string, DraftAssignment>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		DraftAssignment value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(objectId, out value2))
		{
			return value2;
		}
		value2 = new DraftAssignment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { objectId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[objectId] = value2;
		}
		return value2;
	}

	[Remote]
	public DraftAssignment GetByGuid(Guid uid)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, DraftAssignment> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByGuid", out var value))
		{
			dictionary = (Dictionary<Guid, DraftAssignment>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, DraftAssignment>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByGuid"] = dictionary;
		}
		DraftAssignment value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(uid, out value2))
		{
			return value2;
		}
		value2 = new DraftAssignment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByGuid", new object[1] { uid }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[uid] = value2;
		}
		return value2;
	}

	[Remote]
	public DraftAssignment Add(AssignmentCreationInformation parameters)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		DraftAssignment draftAssignment = new DraftAssignment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)draftAssignment).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)draftAssignment).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)draftAssignment);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)draftAssignment);
		return draftAssignment;
	}

	[Remote]
	public ClientResult<bool> Remove(DraftAssignment assignment)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[1] { assignment });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		((ClientObjectCollection)this).RemoveChild((ClientObject)(object)assignment);
		return val2;
	}
}
