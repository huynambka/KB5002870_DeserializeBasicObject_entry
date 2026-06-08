using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client.Workflow;

[ScriptType("SP.Workflow.WorkflowAssociation", ServerTypeId = "{5b590642-3966-4f67-b937-c1db8528a1d3}")]
public sealed class WorkflowAssociation : ClientObject
{
	[Remote]
	public bool AllowManual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowManual");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowManual"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowManual"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowManual", (object)value));
			}
		}
	}

	[Remote]
	public string AssociationData
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AssociationData");
			return (string)((ClientObject)this).ObjectData.Properties["AssociationData"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AssociationData"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AssociationData", (object)value));
			}
		}
	}

	[Remote]
	public bool AutoStartChange
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AutoStartChange");
			return (bool)((ClientObject)this).ObjectData.Properties["AutoStartChange"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AutoStartChange"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AutoStartChange", (object)value));
			}
		}
	}

	[Remote]
	public bool AutoStartCreate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AutoStartCreate");
			return (bool)((ClientObject)this).ObjectData.Properties["AutoStartCreate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AutoStartCreate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AutoStartCreate", (object)value));
			}
		}
	}

	[Remote]
	public Guid BaseId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaseId");
			return (Guid)((ClientObject)this).ObjectData.Properties["BaseId"];
		}
	}

	[Remote]
	public DateTime Created
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Created");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Created"];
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
	public bool Enabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Enabled");
			return (bool)((ClientObject)this).ObjectData.Properties["Enabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Enabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Enabled", (object)value));
			}
		}
	}

	[Remote]
	public string HistoryListTitle
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HistoryListTitle");
			return (string)((ClientObject)this).ObjectData.Properties["HistoryListTitle"];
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
				if (value != null && value.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["HistoryListTitle"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "HistoryListTitle", (object)value));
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
	public string InstantiationUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("InstantiationUrl");
			return (string)((ClientObject)this).ObjectData.Properties["InstantiationUrl"];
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
	public bool IsDeclarative
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsDeclarative");
			return (bool)((ClientObject)this).ObjectData.Properties["IsDeclarative"];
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
	public DateTime Modified
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Modified");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Modified"];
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
	public string TaskListTitle
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TaskListTitle");
			return (string)((ClientObject)this).ObjectData.Properties["TaskListTitle"];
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
				if (value != null && value.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["TaskListTitle"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TaskListTitle", (object)value));
			}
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

	internal void InitFromCreationInformation(WorkflowAssociationCreationInformation creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["Name"] = creation.Name;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WorkflowAssociation(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AllowManual":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowManual"] = reader.ReadBoolean();
			break;
		case "AssociationData":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AssociationData"] = reader.ReadString();
			break;
		case "AutoStartChange":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AutoStartChange"] = reader.ReadBoolean();
			break;
		case "AutoStartCreate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AutoStartCreate"] = reader.ReadBoolean();
			break;
		case "BaseId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaseId"] = reader.ReadGuid();
			break;
		case "Created":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Created"] = reader.ReadDateTime();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "Enabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Enabled"] = reader.ReadBoolean();
			break;
		case "HistoryListTitle":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HistoryListTitle"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "InstantiationUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["InstantiationUrl"] = reader.ReadString();
			break;
		case "InternalName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["InternalName"] = reader.ReadString();
			break;
		case "IsDeclarative":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsDeclarative"] = reader.ReadBoolean();
			break;
		case "ListId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListId"] = reader.ReadGuid();
			break;
		case "Modified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Modified"] = reader.ReadDateTime();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "TaskListTitle":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TaskListTitle"] = reader.ReadString();
			break;
		case "WebId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebId"] = reader.ReadGuid();
			break;
		}
		return flag;
	}

	[Remote]
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RefreshLoad();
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
