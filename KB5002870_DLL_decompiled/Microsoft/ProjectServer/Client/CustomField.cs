using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.CustomField", ServerTypeId = "{02ae9608-fbbc-43bc-8576-dc07dcf4c8d5}")]
public class CustomField : ClientObject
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
	public Guid DepartmentId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DepartmentId");
			return (Guid)((ClientObject)this).ObjectData.Properties["DepartmentId"];
		}
	}

	[Remote]
	public string Description
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Description");
			return (string)((ClientObject)this).ObjectData.Properties["Description"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Description"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Description", (object)value));
			}
		}
	}

	[Remote]
	public EntityType EntityType
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EntityType entityType;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("EntityType", out var value))
			{
				entityType = (EntityType)value;
			}
			else
			{
				entityType = new EntityType(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "EntityType"));
				((ClientObject)this).ObjectData.ClientObjectProperties["EntityType"] = entityType;
			}
			return entityType;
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
	public string Formula
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Formula");
			return (string)((ClientObject)this).ObjectData.Properties["Formula"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Formula"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Formula", (object)value));
			}
		}
	}

	[Remote]
	public string GraphicalIndicatorNonSummary
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GraphicalIndicatorNonSummary");
			return (string)((ClientObject)this).ObjectData.Properties["GraphicalIndicatorNonSummary"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["GraphicalIndicatorNonSummary"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "GraphicalIndicatorNonSummary", (object)value));
			}
		}
	}

	[Remote]
	public string GraphicalIndicatorProjectSummary
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GraphicalIndicatorProjectSummary");
			return (string)((ClientObject)this).ObjectData.Properties["GraphicalIndicatorProjectSummary"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["GraphicalIndicatorProjectSummary"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "GraphicalIndicatorProjectSummary", (object)value));
			}
		}
	}

	[Remote]
	public string GraphicalIndicatorSummary
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GraphicalIndicatorSummary");
			return (string)((ClientObject)this).ObjectData.Properties["GraphicalIndicatorSummary"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["GraphicalIndicatorSummary"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "GraphicalIndicatorSummary", (object)value));
			}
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
	public string InternalName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("InternalName");
			return (string)((ClientObject)this).ObjectData.Properties["InternalName"];
		}
	}

	[Remote]
	public bool IsEditableInVisibility
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsEditableInVisibility");
			return (bool)((ClientObject)this).ObjectData.Properties["IsEditableInVisibility"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsEditableInVisibility"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsEditableInVisibility", (object)value));
			}
		}
	}

	[Remote]
	public bool IsMultilineText
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsMultilineText");
			return (bool)((ClientObject)this).ObjectData.Properties["IsMultilineText"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsMultilineText"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsMultilineText", (object)value));
			}
		}
	}

	[Remote]
	public bool IsRequired
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsRequired");
			return (bool)((ClientObject)this).ObjectData.Properties["IsRequired"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsRequired"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsRequired", (object)value));
			}
		}
	}

	[Remote]
	public bool IsWorkflowControlled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsWorkflowControlled");
			return (bool)((ClientObject)this).ObjectData.Properties["IsWorkflowControlled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsWorkflowControlled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsWorkflowControlled", (object)value));
			}
		}
	}

	[Remote]
	public bool LookupAllowMultiSelect
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LookupAllowMultiSelect");
			return (bool)((ClientObject)this).ObjectData.Properties["LookupAllowMultiSelect"];
		}
	}

	[Remote]
	public Guid LookupDefaultValue
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LookupDefaultValue");
			return (Guid)((ClientObject)this).ObjectData.Properties["LookupDefaultValue"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LookupDefaultValue"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LookupDefaultValue", (object)value));
			}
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
	public LookupTable LookupTable
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			LookupTable lookupTable;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("LookupTable", out var value))
			{
				lookupTable = (LookupTable)value;
			}
			else
			{
				lookupTable = new LookupTable(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "LookupTable"));
				((ClientObject)this).ObjectData.ClientObjectProperties["LookupTable"] = lookupTable;
			}
			return lookupTable;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["LookupTable"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LookupTable", (object)value));
			}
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
	public bool RollsDownToAssignments
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RollsDownToAssignments");
			return (bool)((ClientObject)this).ObjectData.Properties["RollsDownToAssignments"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RollsDownToAssignments"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RollsDownToAssignments", (object)value));
			}
		}
	}

	[Remote]
	public CustomFieldRollupType RollupType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RollupType");
			return (CustomFieldRollupType)((ClientObject)this).ObjectData.Properties["RollupType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RollupType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RollupType", (object)value));
			}
		}
	}

	[Remote]
	public bool ShowToolTip
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShowToolTip");
			return (bool)((ClientObject)this).ObjectData.Properties["ShowToolTip"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ShowToolTip"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ShowToolTip", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public CustomField(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "DepartmentId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DepartmentId"] = reader.ReadGuid();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "EntityType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("EntityType", (object)EntityType, reader);
			((ClientObject)EntityType).FromJson(reader);
			break;
		case "FieldType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FieldType"] = reader.ReadEnum<CustomFieldType>();
			break;
		case "Formula":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Formula"] = reader.ReadString();
			break;
		case "GraphicalIndicatorNonSummary":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GraphicalIndicatorNonSummary"] = reader.ReadString();
			break;
		case "GraphicalIndicatorProjectSummary":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GraphicalIndicatorProjectSummary"] = reader.ReadString();
			break;
		case "GraphicalIndicatorSummary":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GraphicalIndicatorSummary"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "InternalName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["InternalName"] = reader.ReadString();
			break;
		case "IsEditableInVisibility":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsEditableInVisibility"] = reader.ReadBoolean();
			break;
		case "IsMultilineText":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsMultilineText"] = reader.ReadBoolean();
			break;
		case "IsRequired":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsRequired"] = reader.ReadBoolean();
			break;
		case "IsWorkflowControlled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsWorkflowControlled"] = reader.ReadBoolean();
			break;
		case "LookupAllowMultiSelect":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LookupAllowMultiSelect"] = reader.ReadBoolean();
			break;
		case "LookupDefaultValue":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LookupDefaultValue"] = reader.ReadGuid();
			break;
		case "LookupEntries":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("LookupEntries", (object)LookupEntries, reader);
			((ClientObject)LookupEntries).FromJson(reader);
			break;
		case "LookupTable":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("LookupTable", (object)LookupTable, reader);
			((ClientObject)LookupTable).FromJson(reader);
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "RollsDownToAssignments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RollsDownToAssignments"] = reader.ReadBoolean();
			break;
		case "RollupType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RollupType"] = reader.ReadEnum<CustomFieldRollupType>();
			break;
		case "ShowToolTip":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShowToolTip"] = reader.ReadBoolean();
			break;
		}
		return flag;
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
