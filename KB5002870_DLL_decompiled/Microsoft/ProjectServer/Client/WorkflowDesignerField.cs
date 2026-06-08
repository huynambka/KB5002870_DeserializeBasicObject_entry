using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.WorkflowDesignerField", ServerTypeId = "{e7d8c5b4-02b6-42b7-9699-3689cd3f394f}")]
public class WorkflowDesignerField : ClientObject
{
	[Remote]
	public string DisplayName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisplayName");
			return (string)((ClientObject)this).ObjectData.Properties["DisplayName"];
		}
	}

	[Remote]
	public string Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (string)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public bool IsLookupField
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsLookupField");
			return (bool)((ClientObject)this).ObjectData.Properties["IsLookupField"];
		}
	}

	[Remote]
	public bool IsReadOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsReadOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["IsReadOnly"];
		}
	}

	[Remote]
	public LookupEntryCollection LookupEntries
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			LookupEntryCollection lookupEntryCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("LookupEntries", out var value))
			{
				lookupEntryCollection = (LookupEntryCollection)value;
			}
			else
			{
				lookupEntryCollection = new LookupEntryCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "LookupEntries"));
				((ClientObject)this).ObjectData.ClientObjectProperties["LookupEntries"] = lookupEntryCollection;
			}
			return lookupEntryCollection;
		}
	}

	[Remote]
	public FieldType SPFieldType
	{
		get
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			((ClientObject)this).CheckUninitializedProperty("SPFieldType");
			return (FieldType)((ClientObject)this).ObjectData.Properties["SPFieldType"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WorkflowDesignerField(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "DisplayName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayName"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadString();
			break;
		case "IsLookupField":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsLookupField"] = reader.ReadBoolean();
			break;
		case "IsReadOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsReadOnly"] = reader.ReadBoolean();
			break;
		case "LookupEntries":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("LookupEntries", (object)LookupEntries, reader);
			((ClientObject)LookupEntries).FromJson(reader);
			break;
		case "SPFieldType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SPFieldType"] = reader.ReadEnum<FieldType>();
			break;
		}
		return flag;
	}
}
