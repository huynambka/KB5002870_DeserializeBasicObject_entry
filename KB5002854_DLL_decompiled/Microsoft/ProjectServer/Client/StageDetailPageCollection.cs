using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.StageDetailPageCollection", ServerTypeId = "{c33dca77-7bca-452a-a5fd-e2c1eb59204e}")]
public class StageDetailPageCollection : ClientObjectCollection<StageDetailPage>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public StageDetailPageCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public StageDetailPage GetById(string objectId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, StageDetailPage> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<string, StageDetailPage>)value;
		}
		else
		{
			dictionary = new Dictionary<string, StageDetailPage>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		StageDetailPage value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(objectId, out value2))
		{
			return value2;
		}
		value2 = new StageDetailPage(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { objectId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[objectId] = value2;
		}
		return value2;
	}

	[Remote]
	public StageDetailPage GetByGuid(Guid uid)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, StageDetailPage> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByGuid", out var value))
		{
			dictionary = (Dictionary<Guid, StageDetailPage>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, StageDetailPage>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByGuid"] = dictionary;
		}
		StageDetailPage value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(uid, out value2))
		{
			return value2;
		}
		value2 = new StageDetailPage(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByGuid", new object[1] { uid }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[uid] = value2;
		}
		return value2;
	}

	[Remote]
	public StageDetailPage Add(StageDetailPageCreationInformation parameters)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		StageDetailPage stageDetailPage = new StageDetailPage(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)stageDetailPage).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)stageDetailPage).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)stageDetailPage);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)stageDetailPage);
		return stageDetailPage;
	}

	[Remote]
	public ClientResult<bool> Remove(StageDetailPage pdp)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[1] { pdp });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		((ClientObjectCollection)this).RemoveChild((ClientObject)(object)pdp);
		return val2;
	}
}
