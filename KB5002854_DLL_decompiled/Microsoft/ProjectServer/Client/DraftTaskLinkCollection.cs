using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.DraftTaskLinkCollection", ServerTypeId = "{96b053e0-4980-42b1-8cb2-4effee328783}")]
public class DraftTaskLinkCollection : ClientObjectCollection<DraftTaskLink>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public DraftTaskLinkCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public DraftTaskLink GetById(string objectId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, DraftTaskLink> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<string, DraftTaskLink>)value;
		}
		else
		{
			dictionary = new Dictionary<string, DraftTaskLink>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		DraftTaskLink value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(objectId, out value2))
		{
			return value2;
		}
		value2 = new DraftTaskLink(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { objectId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[objectId] = value2;
		}
		return value2;
	}

	[Remote]
	public DraftTaskLink GetByGuid(Guid uid)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, DraftTaskLink> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByGuid", out var value))
		{
			dictionary = (Dictionary<Guid, DraftTaskLink>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, DraftTaskLink>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByGuid"] = dictionary;
		}
		DraftTaskLink value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(uid, out value2))
		{
			return value2;
		}
		value2 = new DraftTaskLink(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByGuid", new object[1] { uid }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[uid] = value2;
		}
		return value2;
	}

	[Remote]
	public DraftTaskLink Add(TaskLinkCreationInformation parameters)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		DraftTaskLink draftTaskLink = new DraftTaskLink(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)draftTaskLink).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)draftTaskLink).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)draftTaskLink);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)draftTaskLink);
		return draftTaskLink;
	}

	[Remote]
	public ClientResult<bool> Remove(DraftTaskLink TaskLink)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[1] { TaskLink });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		((ClientObjectCollection)this).RemoveChild((ClientObject)(object)TaskLink);
		return val2;
	}
}
