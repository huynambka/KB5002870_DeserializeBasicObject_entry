using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Field", ServerTypeId = "{c4121b04-0f57-4b1d-a145-d25426b16480}")]
public class Field : ClientObject
{
	[Remote]
	public bool AutoIndexed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AutoIndexed");
			return (bool)((ClientObject)this).ObjectData.Properties["AutoIndexed"];
		}
	}

	[Remote]
	public bool CanBeDeleted
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanBeDeleted");
			return (bool)((ClientObject)this).ObjectData.Properties["CanBeDeleted"];
		}
	}

	[Remote]
	public Guid ClientSideComponentId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ClientSideComponentId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ClientSideComponentId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ClientSideComponentId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ClientSideComponentId", (object)value));
			}
		}
	}

	[Remote]
	public string ClientSideComponentProperties
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ClientSideComponentProperties");
			return (string)((ClientObject)this).ObjectData.Properties["ClientSideComponentProperties"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ClientSideComponentProperties"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ClientSideComponentProperties", (object)value));
			}
		}
	}

	[Remote]
	public string CustomFormatter
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CustomFormatter");
			return (string)((ClientObject)this).ObjectData.Properties["CustomFormatter"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CustomFormatter"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CustomFormatter", (object)value));
			}
		}
	}

	[Remote]
	public string DefaultFormula
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultFormula");
			return (string)((ClientObject)this).ObjectData.Properties["DefaultFormula"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultFormula"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultFormula", (object)value));
			}
		}
	}

	[Remote]
	public string DefaultValue
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultValue");
			return (string)((ClientObject)this).ObjectData.Properties["DefaultValue"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultValue"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultValue", (object)value));
			}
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
	public UserResource DescriptionResource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			UserResource userResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("DescriptionResource", out var value))
			{
				userResource = (UserResource)value;
			}
			else
			{
				userResource = new UserResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "DescriptionResource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["DescriptionResource"] = userResource;
			}
			return userResource;
		}
	}

	[Remote]
	public string Direction
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Direction");
			return (string)((ClientObject)this).ObjectData.Properties["Direction"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Direction"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Direction", (object)value));
			}
		}
	}

	[Remote]
	public bool EnforceUniqueValues
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnforceUniqueValues");
			return (bool)((ClientObject)this).ObjectData.Properties["EnforceUniqueValues"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnforceUniqueValues"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnforceUniqueValues", (object)value));
			}
		}
	}

	[Remote]
	public string EntityPropertyName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EntityPropertyName");
			return (string)((ClientObject)this).ObjectData.Properties["EntityPropertyName"];
		}
	}

	[Remote]
	public bool Filterable
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Filterable");
			return (bool)((ClientObject)this).ObjectData.Properties["Filterable"];
		}
	}

	[Remote]
	public bool FromBaseType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FromBaseType");
			return (bool)((ClientObject)this).ObjectData.Properties["FromBaseType"];
		}
	}

	[Remote]
	public string Group
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Group");
			return (string)((ClientObject)this).ObjectData.Properties["Group"];
		}
		set
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length == 0)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
				if (value != null && value.Length > 128)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["Group"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Group", (object)value));
			}
		}
	}

	[Remote]
	public bool Hidden
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Hidden");
			return (bool)((ClientObject)this).ObjectData.Properties["Hidden"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Hidden"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Hidden", (object)value));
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
	public bool Indexed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Indexed");
			return (bool)((ClientObject)this).ObjectData.Properties["Indexed"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Indexed"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Indexed", (object)value));
			}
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
	public string JSLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("JSLink");
			return (string)((ClientObject)this).ObjectData.Properties["JSLink"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["JSLink"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "JSLink", (object)value));
			}
		}
	}

	[Remote]
	public bool NoCrawl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NoCrawl");
			return (bool)((ClientObject)this).ObjectData.Properties["NoCrawl"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NoCrawl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NoCrawl", (object)value));
			}
		}
	}

	[Remote]
	public bool PinnedToFiltersPane
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PinnedToFiltersPane");
			return (bool)((ClientObject)this).ObjectData.Properties["PinnedToFiltersPane"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PinnedToFiltersPane"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PinnedToFiltersPane", (object)value));
			}
		}
	}

	[Remote]
	public bool ReadOnlyField
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReadOnlyField");
			return (bool)((ClientObject)this).ObjectData.Properties["ReadOnlyField"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ReadOnlyField"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ReadOnlyField", (object)value));
			}
		}
	}

	[Remote]
	public bool Required
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Required");
			return (bool)((ClientObject)this).ObjectData.Properties["Required"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Required"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Required", (object)value));
			}
		}
	}

	[Remote]
	public string SchemaXml
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SchemaXml");
			return (string)((ClientObject)this).ObjectData.Properties["SchemaXml"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SchemaXml"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SchemaXml", (object)value));
			}
		}
	}

	[Remote]
	public string SchemaXmlWithResourceTokens
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SchemaXmlWithResourceTokens");
			return (string)((ClientObject)this).ObjectData.Properties["SchemaXmlWithResourceTokens"];
		}
	}

	[Remote]
	public string Scope
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Scope");
			return (string)((ClientObject)this).ObjectData.Properties["Scope"];
		}
	}

	[Remote]
	public bool Sealed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Sealed");
			return (bool)((ClientObject)this).ObjectData.Properties["Sealed"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Sealed"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Sealed", (object)value));
			}
		}
	}

	[Remote]
	public ShowInFiltersPaneStatus ShowInFiltersPane
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShowInFiltersPane");
			return (ShowInFiltersPaneStatus)((ClientObject)this).ObjectData.Properties["ShowInFiltersPane"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ShowInFiltersPane"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ShowInFiltersPane", (object)value));
			}
		}
	}

	[Remote]
	public bool Sortable
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Sortable");
			return (bool)((ClientObject)this).ObjectData.Properties["Sortable"];
		}
	}

	[Remote]
	public string StaticName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StaticName");
			return (string)((ClientObject)this).ObjectData.Properties["StaticName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["StaticName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "StaticName", (object)value));
			}
		}
	}

	[Remote]
	public string Title
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Title");
			return (string)((ClientObject)this).ObjectData.Properties["Title"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Title"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Title", (object)value));
			}
		}
	}

	[Remote]
	public UserResource TitleResource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			UserResource userResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TitleResource", out var value))
			{
				userResource = (UserResource)value;
			}
			else
			{
				userResource = new UserResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TitleResource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TitleResource"] = userResource;
			}
			return userResource;
		}
	}

	[Remote]
	public FieldType FieldTypeKind
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FieldTypeKind");
			return (FieldType)((ClientObject)this).ObjectData.Properties["FieldTypeKind"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["FieldTypeKind"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "FieldTypeKind", (object)value));
			}
		}
	}

	[Remote]
	public string TypeAsString
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TypeAsString");
			return (string)((ClientObject)this).ObjectData.Properties["TypeAsString"];
		}
		set
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length == 0)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["TypeAsString"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TypeAsString", (object)value));
			}
		}
	}

	[Remote]
	public string TypeDisplayName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TypeDisplayName");
			return (string)((ClientObject)this).ObjectData.Properties["TypeDisplayName"];
		}
	}

	[Remote]
	public string TypeShortDescription
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TypeShortDescription");
			return (string)((ClientObject)this).ObjectData.Properties["TypeShortDescription"];
		}
	}

	[Remote]
	public string ValidationFormula
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ValidationFormula");
			return (string)((ClientObject)this).ObjectData.Properties["ValidationFormula"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ValidationFormula"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ValidationFormula", (object)value));
			}
		}
	}

	[Remote]
	public string ValidationMessage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ValidationMessage");
			return (string)((ClientObject)this).ObjectData.Properties["ValidationMessage"];
		}
		set
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value != null && value.Length > 1024)
			{
				throw ClientUtility.CreateArgumentException("value");
			}
			((ClientObject)this).ObjectData.Properties["ValidationMessage"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ValidationMessage", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Field(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AutoIndexed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AutoIndexed"] = reader.ReadBoolean();
			break;
		case "CanBeDeleted":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanBeDeleted"] = reader.ReadBoolean();
			break;
		case "ClientSideComponentId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ClientSideComponentId"] = reader.ReadGuid();
			break;
		case "ClientSideComponentProperties":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ClientSideComponentProperties"] = reader.ReadString();
			break;
		case "CustomFormatter":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CustomFormatter"] = reader.ReadString();
			break;
		case "DefaultFormula":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultFormula"] = reader.ReadString();
			break;
		case "DefaultValue":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultValue"] = reader.ReadString();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "DescriptionResource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("DescriptionResource", (object)DescriptionResource, reader);
			((ClientObject)DescriptionResource).FromJson(reader);
			break;
		case "Direction":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Direction"] = reader.ReadString();
			break;
		case "EnforceUniqueValues":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnforceUniqueValues"] = reader.ReadBoolean();
			break;
		case "EntityPropertyName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EntityPropertyName"] = reader.ReadString();
			break;
		case "Filterable":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Filterable"] = reader.ReadBoolean();
			break;
		case "FromBaseType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FromBaseType"] = reader.ReadBoolean();
			break;
		case "Group":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Group"] = reader.ReadString();
			break;
		case "Hidden":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Hidden"] = reader.ReadBoolean();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "Indexed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Indexed"] = reader.ReadBoolean();
			break;
		case "InternalName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["InternalName"] = reader.ReadString();
			break;
		case "JSLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["JSLink"] = reader.ReadString();
			break;
		case "NoCrawl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NoCrawl"] = reader.ReadBoolean();
			break;
		case "PinnedToFiltersPane":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PinnedToFiltersPane"] = reader.ReadBoolean();
			break;
		case "ReadOnlyField":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReadOnlyField"] = reader.ReadBoolean();
			break;
		case "Required":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Required"] = reader.ReadBoolean();
			break;
		case "SchemaXml":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SchemaXml"] = reader.ReadString();
			break;
		case "SchemaXmlWithResourceTokens":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SchemaXmlWithResourceTokens"] = reader.ReadString();
			break;
		case "Scope":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Scope"] = reader.ReadString();
			break;
		case "Sealed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Sealed"] = reader.ReadBoolean();
			break;
		case "ShowInFiltersPane":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShowInFiltersPane"] = reader.ReadEnum<ShowInFiltersPaneStatus>();
			break;
		case "Sortable":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Sortable"] = reader.ReadBoolean();
			break;
		case "StaticName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StaticName"] = reader.ReadString();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "TitleResource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TitleResource", (object)TitleResource, reader);
			((ClientObject)TitleResource).FromJson(reader);
			break;
		case "FieldTypeKind":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FieldTypeKind"] = reader.ReadEnum<FieldType>();
			break;
		case "TypeAsString":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TypeAsString"] = reader.ReadString();
			break;
		case "TypeDisplayName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TypeDisplayName"] = reader.ReadString();
			break;
		case "TypeShortDescription":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TypeShortDescription"] = reader.ReadString();
			break;
		case "ValidationFormula":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ValidationFormula"] = reader.ReadString();
			break;
		case "ValidationMessage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ValidationMessage"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public void ValidateSetValue(ListItem item, string value)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && item == null)
		{
			throw ClientUtility.CreateArgumentNullException("item");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ValidateSetValue", new object[2] { item, value });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateAndPushChanges(bool pushChangesToLists)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateAndPushChanges", new object[1] { pushChangesToLists });
		context.AddQuery(val);
	}

	[Remote]
	public virtual void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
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

	[Remote]
	public void SetShowInDisplayForm(bool value)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetShowInDisplayForm", new object[1] { value });
		context.AddQuery(val);
	}

	[Remote]
	public void SetShowInEditForm(bool value)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetShowInEditForm", new object[1] { value });
		context.AddQuery(val);
	}

	[Remote]
	public void SetShowInNewForm(bool value)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetShowInNewForm", new object[1] { value });
		context.AddQuery(val);
	}
}
