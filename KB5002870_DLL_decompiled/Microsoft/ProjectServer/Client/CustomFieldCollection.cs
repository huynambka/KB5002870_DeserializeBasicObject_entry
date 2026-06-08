using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.CustomFieldCollection", ServerTypeId = "{323e3bc2-228d-4139-9b37-d479fd1bc6c3}")]
public class CustomFieldCollection : ClientObjectCollection<CustomField>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public CustomFieldCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public CustomField Add(CustomFieldCreationInformation parameters)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		CustomField customField = new CustomField(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)customField).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)customField).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)customField);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)customField);
		return customField;
	}

	[Remote]
	public ClientResult<bool> Remove(CustomField field)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[1] { field });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		((ClientObjectCollection)this).RemoveChild((ClientObject)(object)field);
		return val2;
	}

	[Remote]
	public CustomField GetById(string objectId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, CustomField> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<string, CustomField>)value;
		}
		else
		{
			dictionary = new Dictionary<string, CustomField>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		CustomField value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(objectId, out value2))
		{
			return value2;
		}
		value2 = new CustomField(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { objectId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[objectId] = value2;
		}
		return value2;
	}

	[Remote]
	public CustomField GetByGuid(Guid uid)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, CustomField> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByGuid", out var value))
		{
			dictionary = (Dictionary<Guid, CustomField>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, CustomField>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByGuid"] = dictionary;
		}
		CustomField value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(uid, out value2))
		{
			return value2;
		}
		value2 = new CustomField(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByGuid", new object[1] { uid }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[uid] = value2;
		}
		return value2;
	}

	[Remote]
	public CustomField GetByAppAlternateId(string objectId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, CustomField> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByAppAlternateId", out var value))
		{
			dictionary = (Dictionary<string, CustomField>)value;
		}
		else
		{
			dictionary = new Dictionary<string, CustomField>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByAppAlternateId"] = dictionary;
		}
		CustomField value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(objectId, out value2))
		{
			return value2;
		}
		value2 = new CustomField(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByAppAlternateId", new object[1] { objectId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[objectId] = value2;
		}
		return value2;
	}

	[Remote]
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
	}
}
