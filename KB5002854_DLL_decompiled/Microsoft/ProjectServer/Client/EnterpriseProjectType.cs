using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EnterpriseProjectType", ServerTypeId = "{ad51dec6-6566-49ce-adea-04b9cf609aa8}")]
public class EnterpriseProjectType : ClientObject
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
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public string ImageUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ImageUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ImageUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ImageUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ImageUrl", (object)value));
			}
		}
	}

	[Remote]
	public bool IsDefault
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsDefault");
			return (bool)((ClientObject)this).ObjectData.Properties["IsDefault"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsDefault"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsDefault", (object)value));
			}
		}
	}

	[Remote]
	public bool IsManaged
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsManaged");
			return (bool)((ClientObject)this).ObjectData.Properties["IsManaged"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsManaged"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsManaged", (object)value));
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
	public int Order
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Order");
			return (int)((ClientObject)this).ObjectData.Properties["Order"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Order"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Order", (object)value));
			}
		}
	}

	[Remote]
	public bool PermissionSyncEnable
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PermissionSyncEnable");
			return (bool)((ClientObject)this).ObjectData.Properties["PermissionSyncEnable"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PermissionSyncEnable"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PermissionSyncEnable", (object)value));
			}
		}
	}

	[Remote]
	public ProjectDetailPageCollection ProjectDetailPages
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ProjectDetailPageCollection projectDetailPageCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ProjectDetailPages", out var value))
			{
				projectDetailPageCollection = (ProjectDetailPageCollection)value;
			}
			else
			{
				projectDetailPageCollection = new ProjectDetailPageCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ProjectDetailPages"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ProjectDetailPages"] = projectDetailPageCollection;
			}
			return projectDetailPageCollection;
		}
	}

	[Remote]
	public Guid ProjectPlanTemplateId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProjectPlanTemplateId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ProjectPlanTemplateId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ProjectPlanTemplateId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ProjectPlanTemplateId", (object)value));
			}
		}
	}

	[Remote]
	public EnterpriseProjectTypeSiteCreationOptions SiteCreationOption
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SiteCreationOption");
			return (EnterpriseProjectTypeSiteCreationOptions)((ClientObject)this).ObjectData.Properties["SiteCreationOption"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SiteCreationOption"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SiteCreationOption", (object)value));
			}
		}
	}

	[Remote]
	public string SiteCreationURL
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SiteCreationURL");
			return (string)((ClientObject)this).ObjectData.Properties["SiteCreationURL"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SiteCreationURL"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SiteCreationURL", (object)value));
			}
		}
	}

	[Remote]
	public bool TaskListSyncEnable
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TaskListSyncEnable");
			return (bool)((ClientObject)this).ObjectData.Properties["TaskListSyncEnable"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TaskListSyncEnable"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TaskListSyncEnable", (object)value));
			}
		}
	}

	[Remote]
	public Guid WorkflowAssociationId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkflowAssociationId");
			return (Guid)((ClientObject)this).ObjectData.Properties["WorkflowAssociationId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WorkflowAssociationId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WorkflowAssociationId", (object)value));
			}
		}
	}

	[Remote]
	public string WorkflowAssociationName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkflowAssociationName");
			return (string)((ClientObject)this).ObjectData.Properties["WorkflowAssociationName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WorkflowAssociationName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WorkflowAssociationName", (object)value));
			}
		}
	}

	[Remote]
	public int WorkspaceTemplateLCID
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkspaceTemplateLCID");
			return (int)((ClientObject)this).ObjectData.Properties["WorkspaceTemplateLCID"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WorkspaceTemplateLCID"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WorkspaceTemplateLCID", (object)value));
			}
		}
	}

	[Remote]
	public string WorkspaceTemplateName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkspaceTemplateName");
			return (string)((ClientObject)this).ObjectData.Properties["WorkspaceTemplateName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WorkspaceTemplateName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WorkspaceTemplateName", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EnterpriseProjectType(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "ImageUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ImageUrl"] = reader.ReadString();
			break;
		case "IsDefault":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsDefault"] = reader.ReadBoolean();
			break;
		case "IsManaged":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsManaged"] = reader.ReadBoolean();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "Order":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Order"] = reader.ReadInt32();
			break;
		case "PermissionSyncEnable":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PermissionSyncEnable"] = reader.ReadBoolean();
			break;
		case "ProjectDetailPages":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ProjectDetailPages", (object)ProjectDetailPages, reader);
			((ClientObject)ProjectDetailPages).FromJson(reader);
			break;
		case "ProjectPlanTemplateId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProjectPlanTemplateId"] = reader.ReadGuid();
			break;
		case "SiteCreationOption":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SiteCreationOption"] = reader.ReadEnum<EnterpriseProjectTypeSiteCreationOptions>();
			break;
		case "SiteCreationURL":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SiteCreationURL"] = reader.ReadString();
			break;
		case "TaskListSyncEnable":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TaskListSyncEnable"] = reader.ReadBoolean();
			break;
		case "WorkflowAssociationId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkflowAssociationId"] = reader.ReadGuid();
			break;
		case "WorkflowAssociationName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkflowAssociationName"] = reader.ReadString();
			break;
		case "WorkspaceTemplateLCID":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkspaceTemplateLCID"] = reader.ReadInt32();
			break;
		case "WorkspaceTemplateName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkspaceTemplateName"] = reader.ReadString();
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
