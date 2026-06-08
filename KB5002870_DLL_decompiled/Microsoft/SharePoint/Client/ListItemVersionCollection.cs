using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListItemVersionCollection", ServerTypeId = "{00f9666d-f344-4c6d-a5d7-b2a2e73cd799}")]
public sealed class ListItemVersionCollection : ClientObjectCollection<ListItemVersion>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ListItemVersionCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public ListItemVersion GetById(int versionId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, ListItemVersion> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<int, ListItemVersion>)value;
		}
		else
		{
			dictionary = new Dictionary<int, ListItemVersion>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		ListItemVersion value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(versionId, out value2))
		{
			return value2;
		}
		value2 = new ListItemVersion(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { versionId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[versionId] = value2;
		}
		return value2;
	}
}
