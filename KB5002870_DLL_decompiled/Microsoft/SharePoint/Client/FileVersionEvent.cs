using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FileVersionEvent", ServerTypeId = "{478a36fe-cd3d-4f97-99da-d373d2c2e6e4}")]
public class FileVersionEvent : ClientObject
{
	[Remote]
	public string Editor
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Editor");
			return (string)((ClientObject)this).ObjectData.Properties["Editor"];
		}
	}

	[Remote]
	public string EditorEmail
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EditorEmail");
			return (string)((ClientObject)this).ObjectData.Properties["EditorEmail"];
		}
	}

	[Remote]
	public SharedWithUser SharedByUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SharedByUser");
			return (SharedWithUser)((ClientObject)this).ObjectData.Properties["SharedByUser"];
		}
	}

	[Remote]
	public SharedWithUserCollection SharedWithUsers
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SharedWithUsers");
			return (SharedWithUserCollection)((ClientObject)this).ObjectData.Properties["SharedWithUsers"];
		}
	}

	[Remote]
	public DateTime Time
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Time");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Time"];
		}
	}

	[Remote]
	public FileVersionEventType EventType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EventType");
			return (FileVersionEventType)((ClientObject)this).ObjectData.Properties["EventType"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FileVersionEvent(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Editor":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Editor"] = reader.ReadString();
			break;
		case "EditorEmail":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EditorEmail"] = reader.ReadString();
			break;
		case "SharedByUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SharedByUser"] = reader.Read<SharedWithUser>();
			break;
		case "SharedWithUsers":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SharedWithUsers"] = reader.Read<SharedWithUserCollection>();
			break;
		case "Time":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Time"] = reader.ReadDateTime();
			break;
		case "EventType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EventType"] = reader.ReadEnum<FileVersionEventType>();
			break;
		}
		return flag;
	}
}
