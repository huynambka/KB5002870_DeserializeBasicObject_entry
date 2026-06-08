using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RelatedField", ServerTypeId = "{a91deb1a-2f24-4ac5-a1a6-3b1e530c307f}")]
public class RelatedField : ClientObject
{
	[Remote]
	public Guid FieldId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FieldId");
			return (Guid)((ClientObject)this).ObjectData.Properties["FieldId"];
		}
	}

	[Remote]
	public Guid ListId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ListId"];
		}
	}

	[Remote]
	public List LookupList
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			List list;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("LookupList", out var value))
			{
				list = (List)value;
			}
			else
			{
				list = new List(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "LookupList"));
				((ClientObject)this).ObjectData.ClientObjectProperties["LookupList"] = list;
			}
			return list;
		}
	}

	[Remote]
	public RelationshipDeleteBehaviorType RelationshipDeleteBehavior
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RelationshipDeleteBehavior");
			return (RelationshipDeleteBehaviorType)((ClientObject)this).ObjectData.Properties["RelationshipDeleteBehavior"];
		}
	}

	[Remote]
	public Guid WebId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebId");
			return (Guid)((ClientObject)this).ObjectData.Properties["WebId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public RelatedField(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "FieldId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FieldId"] = reader.ReadGuid();
			break;
		case "ListId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListId"] = reader.ReadGuid();
			break;
		case "LookupList":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("LookupList", (object)LookupList, reader);
			((ClientObject)LookupList).FromJson(reader);
			break;
		case "RelationshipDeleteBehavior":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RelationshipDeleteBehavior"] = reader.ReadEnum<RelationshipDeleteBehaviorType>();
			break;
		case "WebId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebId"] = reader.ReadGuid();
			break;
		}
		return flag;
	}
}
