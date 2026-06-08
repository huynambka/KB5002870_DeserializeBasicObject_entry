using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FlowSynchronizationResult", ServerTypeId = "{d9f77691-3136-41e7-8aac-0bfc7736d842}")]
public class FlowSynchronizationResult : ClientObject
{
	[Remote]
	public string SynchronizationData
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SynchronizationData");
			return (string)((ClientObject)this).ObjectData.Properties["SynchronizationData"];
		}
	}

	[Remote]
	public FlowSynchronizationStatus SynchronizationStatus
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SynchronizationStatus");
			return (FlowSynchronizationStatus)((ClientObject)this).ObjectData.Properties["SynchronizationStatus"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FlowSynchronizationResult(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "SynchronizationData":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SynchronizationData"] = reader.ReadString();
			break;
		case "SynchronizationStatus":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SynchronizationStatus"] = reader.ReadEnum<FlowSynchronizationStatus>();
			break;
		}
		return flag;
	}
}
