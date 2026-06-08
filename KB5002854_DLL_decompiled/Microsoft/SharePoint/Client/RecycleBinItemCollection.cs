using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RecycleBinItemCollection", ServerTypeId = "{9bfb60cf-1aca-484c-a845-5f2d4ef20865}")]
public sealed class RecycleBinItemCollection : ClientObjectCollection<RecycleBinItem>
{
	private void EmptyCollectionData()
	{
		List<object> data = ((ClientObjectCollection)this).Data;
		while (data.Count > 0)
		{
			data.RemoveAt(data.Count - 1);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public RecycleBinItemCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public RecycleBinItem GetById(Guid id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, RecycleBinItem> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, RecycleBinItem>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, RecycleBinItem>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		RecycleBinItem value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new RecycleBinItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}

	[Remote]
	public void MoveAllToSecondStage()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "MoveAllToSecondStage", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void DeleteAll()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteAll", (object[])null);
		context.AddQuery(val);
		EmptyCollectionData();
	}

	[Remote]
	public void RestoreAll()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RestoreAll", (object[])null);
		context.AddQuery(val);
		EmptyCollectionData();
	}

	[Remote]
	public void DeleteAllSecondStageItems()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteAllSecondStageItems", (object[])null);
		context.AddQuery(val);
	}
}
