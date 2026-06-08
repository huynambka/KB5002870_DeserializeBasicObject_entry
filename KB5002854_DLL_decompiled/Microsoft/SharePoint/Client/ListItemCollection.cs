using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListItemCollection", ServerTypeId = "{1722df25-a4d3-44bb-a1c6-04dbb90e9d91}")]
public class ListItemCollection : ClientObjectCollection<ListItem>
{
	[Remote]
	public ListItemCollectionPosition ListItemCollectionPosition
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListItemCollectionPosition");
			return (ListItemCollectionPosition)((ClientObject)this).ObjectData.Properties["ListItemCollectionPosition"];
		}
	}

	public ListItem GetById(string id)
	{
		return GetByStringId(id);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ListItemCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObjectCollection)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		string text;
		if ((text = peekedName) != null && text == "ListItemCollectionPosition")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListItemCollectionPosition"] = reader.Read<ListItemCollectionPosition>();
		}
		return flag;
	}

	[Remote]
	public ListItem GetById(int id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, ListItem> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<int, ListItem>)value;
		}
		else
		{
			dictionary = new Dictionary<int, ListItem>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		ListItem value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}

	[Remote]
	internal ListItem GetByStringId(string sId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, ListItem> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByStringId", out var value))
		{
			dictionary = (Dictionary<string, ListItem>)value;
		}
		else
		{
			dictionary = new Dictionary<string, ListItem>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByStringId"] = dictionary;
		}
		ListItem value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(sId, out value2))
		{
			return value2;
		}
		value2 = new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByStringId", new object[1] { sId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[sId] = value2;
		}
		return value2;
	}
}
