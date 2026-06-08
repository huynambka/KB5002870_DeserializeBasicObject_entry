using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.Engagement", ServerTypeId = "{3998b151-000c-43ef-8d47-4f79ec2ddfe9}")]
public class Engagement : ClientObject
{
	[Remote]
	public EngagementCommentCollection Comments
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EngagementCommentCollection engagementCommentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Comments", out var value))
			{
				engagementCommentCollection = (EngagementCommentCollection)value;
			}
			else
			{
				engagementCommentCollection = new EngagementCommentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Comments"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Comments"] = engagementCommentCollection;
			}
			return engagementCommentCollection;
		}
	}

	[Remote]
	public DateTime CreatedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CreatedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["CreatedDate"];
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
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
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
	public User ModifiedBy
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			User val;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ModifiedBy", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ModifiedBy"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ModifiedBy"] = val;
			}
			return val;
		}
	}

	[Remote]
	public Project Project
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Project project;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Project", out var value))
			{
				project = (Project)value;
			}
			else
			{
				project = new Project(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Project"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Project"] = project;
			}
			return project;
		}
	}

	[Remote]
	public EnterpriseResource Resource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EnterpriseResource enterpriseResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Resource", out var value))
			{
				enterpriseResource = (EnterpriseResource)value;
			}
			else
			{
				enterpriseResource = new EnterpriseResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Resource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Resource"] = enterpriseResource;
			}
			return enterpriseResource;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["Resource"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Resource", (object)value));
			}
		}
	}

	[Remote]
	public User ReviewedBy
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			User val;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ReviewedBy", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ReviewedBy"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ReviewedBy"] = val;
			}
			return val;
		}
	}

	[Remote]
	public DateTime ReviewedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReviewedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ReviewedDate"];
		}
	}

	[Remote]
	public EngagementStatus Status
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Status");
			return (EngagementStatus)((ClientObject)this).ObjectData.Properties["Status"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Status"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Status", (object)value));
			}
		}
	}

	[Remote]
	public User SubmittedBy
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			User val;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SubmittedBy", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SubmittedBy"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SubmittedBy"] = val;
			}
			return val;
		}
	}

	[Remote]
	public DateTime SubmittedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SubmittedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["SubmittedDate"];
		}
	}

	[Remote]
	public bool TimephasedEditsOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TimephasedEditsOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["TimephasedEditsOnly"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Engagement(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Comments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Comments", (object)Comments, reader);
			((ClientObject)Comments).FromJson(reader);
			break;
		case "CreatedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CreatedDate"] = reader.ReadDateTime();
			break;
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
		case "Modified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Modified"] = reader.ReadDateTime();
			break;
		case "ModifiedBy":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ModifiedBy", (object)ModifiedBy, reader);
			((ClientObject)ModifiedBy).FromJson(reader);
			break;
		case "Project":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Project", (object)Project, reader);
			((ClientObject)Project).FromJson(reader);
			break;
		case "Resource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Resource", (object)Resource, reader);
			((ClientObject)Resource).FromJson(reader);
			break;
		case "ReviewedBy":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ReviewedBy", (object)ReviewedBy, reader);
			((ClientObject)ReviewedBy).FromJson(reader);
			break;
		case "ReviewedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReviewedDate"] = reader.ReadDateTime();
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Status"] = reader.ReadEnum<EngagementStatus>();
			break;
		case "SubmittedBy":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SubmittedBy", (object)SubmittedBy, reader);
			((ClientObject)SubmittedBy).FromJson(reader);
			break;
		case "SubmittedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SubmittedDate"] = reader.ReadDateTime();
			break;
		case "TimephasedEditsOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TimephasedEditsOnly"] = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
