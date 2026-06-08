using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime;

[ScriptType("SP.BusinessData.Runtime.NotificationCallback", ServerTypeId = "{87d0a4ee-8341-4848-8078-5135a1357a9d}")]
public sealed class NotificationCallback : ClientObject
{
	[Remote]
	public string NotificationContext
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NotificationContext");
			return (string)((ClientObject)this).ObjectData.Properties["NotificationContext"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NotificationContext"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NotificationContext", (object)value));
			}
		}
	}

	[Remote]
	public string NotificationEndpoint
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NotificationEndpoint");
			return (string)((ClientObject)this).ObjectData.Properties["NotificationEndpoint"];
		}
	}

	[Remote]
	public string NotificationForwarderType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NotificationForwarderType");
			return (string)((ClientObject)this).ObjectData.Properties["NotificationForwarderType"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NotificationForwarderType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NotificationForwarderType", (object)value));
			}
		}
	}

	public NotificationCallback(ClientRuntimeContext context, string notificationEndpoint)
		: this(context, (ObjectPath)new ObjectPathConstructor(context, "{87d0a4ee-8341-4848-8078-5135a1357a9d}", new object[1] { notificationEndpoint }))
	{
	}//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	//IL_001e: Expected O, but got Unknown


	[EditorBrowsable(EditorBrowsableState.Never)]
	public NotificationCallback(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "NotificationContext":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NotificationContext"] = reader.ReadString();
			break;
		case "NotificationEndpoint":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NotificationEndpoint"] = reader.ReadString();
			break;
		case "NotificationForwarderType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NotificationForwarderType"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
