using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.StatusAssignmentHistoryLine", ServerTypeId = "{849701b0-c41f-4de9-84e2-2d80978a037a}")]
public class StatusAssignmentHistoryLine : ClientObject
{
	[Remote]
	public User Author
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
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Author", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Author"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Author"] = val;
			}
			return val;
		}
	}

	[Remote]
	public string Comment
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Comment");
			return (string)((ClientObject)this).ObjectData.Properties["Comment"];
		}
	}

	[Remote]
	public StatusApprovalType Decision
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Decision");
			return (StatusApprovalType)((ClientObject)this).ObjectData.Properties["Decision"];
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
	public DateTime Submitted
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Submitted");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Submitted"];
		}
	}

	[Remote]
	public StatusUpdateType UpdateType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UpdateType");
			return (StatusUpdateType)((ClientObject)this).ObjectData.Properties["UpdateType"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public StatusAssignmentHistoryLine(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Author":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Author", (object)Author, reader);
			((ClientObject)Author).FromJson(reader);
			break;
		case "Comment":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Comment"] = reader.ReadString();
			break;
		case "Decision":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Decision"] = reader.ReadEnum<StatusApprovalType>();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "Submitted":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Submitted"] = reader.ReadDateTime();
			break;
		case "UpdateType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UpdateType"] = reader.ReadEnum<StatusUpdateType>();
			break;
		}
		return flag;
	}
}
