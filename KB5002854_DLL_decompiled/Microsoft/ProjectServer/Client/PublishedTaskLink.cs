using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.PublishedTaskLink", ServerTypeId = "{9d43e6cb-ea49-439d-9e78-4ccf47cef42f}")]
public class PublishedTaskLink : TaskLink
{
	[Remote]
	public DependencyType DependencyType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DependencyType");
			return (DependencyType)((ClientObject)this).ObjectData.Properties["DependencyType"];
		}
	}

	[Remote]
	public PublishedTask End
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedTask publishedTask;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("End", out var value))
			{
				publishedTask = (PublishedTask)value;
			}
			else
			{
				publishedTask = new PublishedTask(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "End"));
				((ClientObject)this).ObjectData.ClientObjectProperties["End"] = publishedTask;
			}
			return publishedTask;
		}
	}

	[Remote]
	public int LinkLag
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LinkLag");
			return (int)((ClientObject)this).ObjectData.Properties["LinkLag"];
		}
	}

	[Remote]
	public string LinkLagDuration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LinkLagDuration");
			return (string)((ClientObject)this).ObjectData.Properties["LinkLagDuration"];
		}
	}

	[Remote]
	public short LinkLagFmt
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LinkLagFmt");
			return (short)((ClientObject)this).ObjectData.Properties["LinkLagFmt"];
		}
	}

	[Remote]
	public Guid PredecessorTaskId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PredecessorTaskId");
			return (Guid)((ClientObject)this).ObjectData.Properties["PredecessorTaskId"];
		}
	}

	[Remote]
	public Guid ProjUid
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProjUid");
			return (Guid)((ClientObject)this).ObjectData.Properties["ProjUid"];
		}
	}

	[Remote]
	public PublishedTask Start
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedTask publishedTask;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Start", out var value))
			{
				publishedTask = (PublishedTask)value;
			}
			else
			{
				publishedTask = new PublishedTask(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Start"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Start"] = publishedTask;
			}
			return publishedTask;
		}
	}

	[Remote]
	public Guid SuccessorTaskId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SuccessorTaskId");
			return (Guid)((ClientObject)this).ObjectData.Properties["SuccessorTaskId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public PublishedTaskLink(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = base.InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "DependencyType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DependencyType"] = reader.ReadEnum<DependencyType>();
			break;
		case "End":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("End", (object)End, reader);
			((ClientObject)End).FromJson(reader);
			break;
		case "LinkLag":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LinkLag"] = reader.ReadInt32();
			break;
		case "LinkLagDuration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LinkLagDuration"] = reader.ReadString();
			break;
		case "LinkLagFmt":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LinkLagFmt"] = reader.ReadInt16();
			break;
		case "PredecessorTaskId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PredecessorTaskId"] = reader.ReadGuid();
			break;
		case "ProjUid":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProjUid"] = reader.ReadGuid();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Start", (object)Start, reader);
			((ClientObject)Start).FromJson(reader);
			break;
		case "SuccessorTaskId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SuccessorTaskId"] = reader.ReadGuid();
			break;
		}
		return flag;
	}
}
