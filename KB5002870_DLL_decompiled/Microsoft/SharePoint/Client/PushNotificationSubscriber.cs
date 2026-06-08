using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.PushNotificationSubscriber", ServerTypeId = "{1489add2-5d3a-4de8-9445-49259462dceb}")]
public sealed class PushNotificationSubscriber : ClientObject
{
	[Remote]
	public string CustomArgs
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CustomArgs");
			return (string)((ClientObject)this).ObjectData.Properties["CustomArgs"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CustomArgs"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CustomArgs", (object)value));
			}
		}
	}

	[Remote]
	public Guid DeviceAppInstanceId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DeviceAppInstanceId");
			return (Guid)((ClientObject)this).ObjectData.Properties["DeviceAppInstanceId"];
		}
	}

	[Remote]
	public DateTime LastModifiedTimeStamp
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastModifiedTimeStamp");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastModifiedTimeStamp"];
		}
	}

	[Remote]
	public DateTime RegistrationTimeStamp
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RegistrationTimeStamp");
			return (DateTime)((ClientObject)this).ObjectData.Properties["RegistrationTimeStamp"];
		}
	}

	[Remote]
	public string ServiceToken
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServiceToken");
			return (string)((ClientObject)this).ObjectData.Properties["ServiceToken"];
		}
		set
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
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
			}
			((ClientObject)this).ObjectData.Properties["ServiceToken"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ServiceToken", (object)value));
			}
		}
	}

	[Remote]
	public string SubscriberType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SubscriberType");
			return (string)((ClientObject)this).ObjectData.Properties["SubscriberType"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SubscriberType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SubscriberType", (object)value));
			}
		}
	}

	[Remote]
	public User User
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("User", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "User"));
				((ClientObject)this).ObjectData.ClientObjectProperties["User"] = user;
			}
			return user;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public PushNotificationSubscriber(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "CustomArgs":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CustomArgs"] = reader.ReadString();
			break;
		case "DeviceAppInstanceId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DeviceAppInstanceId"] = reader.ReadGuid();
			break;
		case "LastModifiedTimeStamp":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastModifiedTimeStamp"] = reader.ReadDateTime();
			break;
		case "RegistrationTimeStamp":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RegistrationTimeStamp"] = reader.ReadDateTime();
			break;
		case "ServiceToken":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServiceToken"] = reader.ReadString();
			break;
		case "SubscriberType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SubscriberType"] = reader.ReadString();
			break;
		case "User":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("User", (object)User, reader);
			((ClientObject)User).FromJson(reader);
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
}
