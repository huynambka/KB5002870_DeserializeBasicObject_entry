using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupTable", ServerTypeId = "{1cd4d39f-f5e6-45ef-af45-434e8d94473a}")]
public class LookupTable : ClientObject
{
	[Remote]
	public Guid AppAlternateId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppAlternateId");
			return (Guid)((ClientObject)this).ObjectData.Properties["AppAlternateId"];
		}
	}

	[Remote]
	public LookupEntryCollection Entries
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			LookupEntryCollection lookupEntryCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Entries", out var value))
			{
				lookupEntryCollection = (LookupEntryCollection)value;
			}
			else
			{
				lookupEntryCollection = new LookupEntryCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Entries"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Entries"] = lookupEntryCollection;
			}
			return lookupEntryCollection;
		}
	}

	[Remote]
	public CustomFieldType FieldType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FieldType");
			return (CustomFieldType)((ClientObject)this).ObjectData.Properties["FieldType"];
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public IEnumerable<LookupMask> Masks
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Masks");
			return (IEnumerable<LookupMask>)((ClientObject)this).ObjectData.Properties["Masks"];
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Name"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Name", (object)value));
			}
		}
	}

	[Remote]
	public LookupTableSortOrder SortOrder
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SortOrder");
			return (LookupTableSortOrder)((ClientObject)this).ObjectData.Properties["SortOrder"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SortOrder"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SortOrder", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public LookupTable(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AppAlternateId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppAlternateId"] = reader.ReadGuid();
			break;
		case "Entries":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Entries", (object)Entries, reader);
			((ClientObject)Entries).FromJson(reader);
			break;
		case "FieldType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FieldType"] = reader.ReadEnum<CustomFieldType>();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "Masks":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Masks"] = reader.ReadList<LookupMask>();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "SortOrder":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SortOrder"] = reader.ReadEnum<LookupTableSortOrder>();
			break;
		}
		return flag;
	}

	[Remote]
	public void AddMask(LookupMask mask)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "AddMask", new object[1] { mask });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateMask(LookupMask mask, int level)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateMask", new object[2] { mask, level });
		context.AddQuery(val);
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
