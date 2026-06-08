using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ServiceStatus", ServerTypeId = "{f256f605-bb33-4d62-b206-72a06a765075}")]
public class ServiceStatus : ClientObject
{
	[Remote]
	public bool IsDelegate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsDelegate");
			return (bool)((ClientObject)this).ObjectData.Properties["IsDelegate"];
		}
	}

	[Remote]
	public bool IsReadOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsReadOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["IsReadOnly"];
		}
	}

	public ServiceStatus(ClientRuntimeContext context, ProjectServer server)
		: this(context, (ObjectPath)new ObjectPathConstructor(context, "{f256f605-bb33-4d62-b206-72a06a765075}", new object[1] { server }))
	{
	}//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	//IL_001e: Expected O, but got Unknown


	[EditorBrowsable(EditorBrowsableState.Never)]
	public ServiceStatus(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "IsDelegate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsDelegate"] = reader.ReadBoolean();
			break;
		case "IsReadOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsReadOnly"] = reader.ReadBoolean();
			break;
		}
		return flag;
	}

	[Remote]
	public void StopDelegation()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "StopDelegation", (object[])null);
		context.AddQuery(val);
	}
}
