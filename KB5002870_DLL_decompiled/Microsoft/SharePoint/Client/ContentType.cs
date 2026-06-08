using System.ComponentModel;
using Microsoft.SharePoint.Client.Workflow;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ContentType", ServerTypeId = "{91b5bd2d-e133-486f-b727-197ce5eb2c0d}")]
public sealed class ContentType : ClientObject
{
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
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value == null)
			{
				throw ClientUtility.CreateArgumentNullException("value");
			}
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
	public string DisplayFormTemplateName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisplayFormTemplateName");
			return (string)((ClientObject)this).ObjectData.Properties["DisplayFormTemplateName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DisplayFormTemplateName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DisplayFormTemplateName", (object)value));
			}
		}
	}

	[Remote]
	public string DisplayFormUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisplayFormUrl");
			return (string)((ClientObject)this).ObjectData.Properties["DisplayFormUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DisplayFormUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DisplayFormUrl", (object)value));
			}
		}
	}

	[Remote]
	public string DocumentTemplate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DocumentTemplate");
			return (string)((ClientObject)this).ObjectData.Properties["DocumentTemplate"];
		}
		set
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value == null)
			{
				throw ClientUtility.CreateArgumentNullException("value");
			}
			((ClientObject)this).ObjectData.Properties["DocumentTemplate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DocumentTemplate", (object)value));
			}
		}
	}

	[Remote]
	public string DocumentTemplateUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DocumentTemplateUrl");
			return (string)((ClientObject)this).ObjectData.Properties["DocumentTemplateUrl"];
		}
	}

	[Remote]
	public string EditFormTemplateName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EditFormTemplateName");
			return (string)((ClientObject)this).ObjectData.Properties["EditFormTemplateName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EditFormTemplateName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EditFormTemplateName", (object)value));
			}
		}
	}

	[Remote]
	public string EditFormUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EditFormUrl");
			return (string)((ClientObject)this).ObjectData.Properties["EditFormUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EditFormUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EditFormUrl", (object)value));
			}
		}
	}

	[Remote]
	public FieldLinkCollection FieldLinks
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FieldLinkCollection fieldLinkCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("FieldLinks", out var value))
			{
				fieldLinkCollection = (FieldLinkCollection)value;
			}
			else
			{
				fieldLinkCollection = new FieldLinkCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "FieldLinks"));
				((ClientObject)this).ObjectData.ClientObjectProperties["FieldLinks"] = fieldLinkCollection;
			}
			return fieldLinkCollection;
		}
	}

	[Remote]
	public FieldCollection Fields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FieldCollection fieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Fields", out var value))
			{
				fieldCollection = (FieldCollection)value;
			}
			else
			{
				fieldCollection = new FieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Fields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Fields"] = fieldCollection;
			}
			return fieldCollection;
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
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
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
	public ContentTypeId Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (ContentTypeId)((ClientObject)this).ObjectData.Properties["Id"];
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
	public string MobileDisplayFormUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MobileDisplayFormUrl");
			return (string)((ClientObject)this).ObjectData.Properties["MobileDisplayFormUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MobileDisplayFormUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MobileDisplayFormUrl", (object)value));
			}
		}
	}

	[Remote]
	public string MobileEditFormUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MobileEditFormUrl");
			return (string)((ClientObject)this).ObjectData.Properties["MobileEditFormUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MobileEditFormUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MobileEditFormUrl", (object)value));
			}
		}
	}

	[Remote]
	public string MobileNewFormUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MobileNewFormUrl");
			return (string)((ClientObject)this).ObjectData.Properties["MobileNewFormUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MobileNewFormUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MobileNewFormUrl", (object)value));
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
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value == null)
			{
				throw ClientUtility.CreateArgumentNullException("value");
			}
			((ClientObject)this).ObjectData.Properties["Name"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Name", (object)value));
			}
		}
	}

	[Remote]
	public UserResource NameResource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			UserResource userResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("NameResource", out var value))
			{
				userResource = (UserResource)value;
			}
			else
			{
				userResource = new UserResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "NameResource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["NameResource"] = userResource;
			}
			return userResource;
		}
	}

	[Remote]
	public string NewFormTemplateName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NewFormTemplateName");
			return (string)((ClientObject)this).ObjectData.Properties["NewFormTemplateName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NewFormTemplateName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NewFormTemplateName", (object)value));
			}
		}
	}

	[Remote]
	public string NewFormUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NewFormUrl");
			return (string)((ClientObject)this).ObjectData.Properties["NewFormUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NewFormUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NewFormUrl", (object)value));
			}
		}
	}

	[Remote]
	public ContentType Parent
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ContentType contentType;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Parent", out var value))
			{
				contentType = (ContentType)value;
			}
			else
			{
				contentType = new ContentType(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Parent"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Parent"] = contentType;
			}
			return contentType;
		}
	}

	[Remote]
	public bool ReadOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReadOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["ReadOnly"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ReadOnly"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ReadOnly", (object)value));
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
	}

	[Remote]
	public string SchemaXmlWithResourceTokens
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SchemaXmlWithResourceTokens");
			return (string)((ClientObject)this).ObjectData.Properties["SchemaXmlWithResourceTokens"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SchemaXmlWithResourceTokens"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SchemaXmlWithResourceTokens", (object)value));
			}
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
	public string StringId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StringId");
			return (string)((ClientObject)this).ObjectData.Properties["StringId"];
		}
	}

	[Remote]
	public WorkflowAssociationCollection WorkflowAssociations
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			WorkflowAssociationCollection workflowAssociationCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("WorkflowAssociations", out var value))
			{
				workflowAssociationCollection = (WorkflowAssociationCollection)value;
			}
			else
			{
				workflowAssociationCollection = new WorkflowAssociationCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "WorkflowAssociations"));
				((ClientObject)this).ObjectData.ClientObjectProperties["WorkflowAssociations"] = workflowAssociationCollection;
			}
			return workflowAssociationCollection;
		}
	}

	internal void InitFromCreationInformation(ContentTypeCreationInformation creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["Description"] = creation.Description;
			((ClientObject)this).ObjectData.Properties["Group"] = creation.Group;
			((ClientObject)this).ObjectData.Properties["Name"] = creation.Name;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ContentType(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "DisplayFormTemplateName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayFormTemplateName"] = reader.ReadString();
			break;
		case "DisplayFormUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayFormUrl"] = reader.ReadString();
			break;
		case "DocumentTemplate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DocumentTemplate"] = reader.ReadString();
			break;
		case "DocumentTemplateUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DocumentTemplateUrl"] = reader.ReadString();
			break;
		case "EditFormTemplateName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EditFormTemplateName"] = reader.ReadString();
			break;
		case "EditFormUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EditFormUrl"] = reader.ReadString();
			break;
		case "FieldLinks":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("FieldLinks", (object)FieldLinks, reader);
			((ClientObject)FieldLinks).FromJson(reader);
			break;
		case "Fields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Fields", (object)Fields, reader);
			((ClientObject)Fields).FromJson(reader);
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
			((ClientObject)this).ObjectData.Properties["Id"] = reader.Read<ContentTypeId>();
			break;
		case "JSLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["JSLink"] = reader.ReadString();
			break;
		case "MobileDisplayFormUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MobileDisplayFormUrl"] = reader.ReadString();
			break;
		case "MobileEditFormUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MobileEditFormUrl"] = reader.ReadString();
			break;
		case "MobileNewFormUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MobileNewFormUrl"] = reader.ReadString();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "NameResource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("NameResource", (object)NameResource, reader);
			((ClientObject)NameResource).FromJson(reader);
			break;
		case "NewFormTemplateName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NewFormTemplateName"] = reader.ReadString();
			break;
		case "NewFormUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NewFormUrl"] = reader.ReadString();
			break;
		case "Parent":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Parent", (object)Parent, reader);
			((ClientObject)Parent).FromJson(reader);
			break;
		case "ReadOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReadOnly"] = reader.ReadBoolean();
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
		case "StringId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StringId"] = reader.ReadString();
			break;
		case "WorkflowAssociations":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("WorkflowAssociations", (object)WorkflowAssociations, reader);
			((ClientObject)WorkflowAssociations).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public void Update(bool updateChildren)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", new object[1] { updateChildren });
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
