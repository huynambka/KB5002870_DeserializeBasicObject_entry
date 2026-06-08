using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.EventReceiverDefinition", ServerTypeId = "{a8d3515c-1135-4fff-95a6-4e5e5fff4adc}")]
public sealed class EventReceiverDefinition : ClientObject
{
	[Remote]
	public string ReceiverAssembly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReceiverAssembly");
			return (string)((ClientObject)this).ObjectData.Properties["ReceiverAssembly"];
		}
	}

	[Remote]
	public string ReceiverClass
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReceiverClass");
			return (string)((ClientObject)this).ObjectData.Properties["ReceiverClass"];
		}
	}

	[Remote]
	public Guid ReceiverId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReceiverId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ReceiverId"];
		}
	}

	[Remote]
	public string ReceiverName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReceiverName");
			return (string)((ClientObject)this).ObjectData.Properties["ReceiverName"];
		}
	}

	[Remote]
	public int SequenceNumber
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SequenceNumber");
			return (int)((ClientObject)this).ObjectData.Properties["SequenceNumber"];
		}
	}

	[Remote]
	public EventReceiverSynchronization Synchronization
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Synchronization");
			return (EventReceiverSynchronization)((ClientObject)this).ObjectData.Properties["Synchronization"];
		}
	}

	[Remote]
	public EventReceiverType EventType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EventType");
			return (EventReceiverType)((ClientObject)this).ObjectData.Properties["EventType"];
		}
	}

	[Remote]
	public string ReceiverUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReceiverUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ReceiverUrl"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EventReceiverDefinition(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ReceiverAssembly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReceiverAssembly"] = reader.ReadString();
			break;
		case "ReceiverClass":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReceiverClass"] = reader.ReadString();
			break;
		case "ReceiverId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReceiverId"] = reader.ReadGuid();
			break;
		case "ReceiverName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReceiverName"] = reader.ReadString();
			break;
		case "SequenceNumber":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SequenceNumber"] = reader.ReadInt32();
			break;
		case "Synchronization":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Synchronization"] = reader.ReadEnum<EventReceiverSynchronization>();
			break;
		case "EventType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EventType"] = reader.ReadEnum<EventReceiverType>();
			break;
		case "ReceiverUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReceiverUrl"] = reader.ReadString();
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
