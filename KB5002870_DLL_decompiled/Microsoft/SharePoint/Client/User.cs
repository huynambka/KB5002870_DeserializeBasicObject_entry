using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.User", ServerTypeId = "{ae70d2a4-ec46-4ed9-9b1e-9d0245754463}")]
public sealed class User : Principal
{
	[Remote]
	public AlertCollection Alerts
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			AlertCollection alertCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Alerts", out var value))
			{
				alertCollection = (AlertCollection)value;
			}
			else
			{
				alertCollection = new AlertCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Alerts"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Alerts"] = alertCollection;
			}
			return alertCollection;
		}
	}

	[Remote]
	public string Email
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Email");
			return (string)((ClientObject)this).ObjectData.Properties["Email"];
		}
		set
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["Email"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Email", (object)value));
			}
		}
	}

	[Remote]
	public GroupCollection Groups
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			GroupCollection groupCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Groups", out var value))
			{
				groupCollection = (GroupCollection)value;
			}
			else
			{
				groupCollection = new GroupCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Groups"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Groups"] = groupCollection;
			}
			return groupCollection;
		}
	}

	[Remote]
	public bool IsEmailAuthenticationGuestUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsEmailAuthenticationGuestUser");
			return (bool)((ClientObject)this).ObjectData.Properties["IsEmailAuthenticationGuestUser"];
		}
	}

	[Remote]
	public bool IsShareByEmailGuestUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsShareByEmailGuestUser");
			return (bool)((ClientObject)this).ObjectData.Properties["IsShareByEmailGuestUser"];
		}
	}

	[Remote]
	public bool IsSiteAdmin
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSiteAdmin");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSiteAdmin"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsSiteAdmin"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsSiteAdmin", (object)value));
			}
		}
	}

	[Remote]
	public UserIdInfo UserId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UserId");
			return (UserIdInfo)((ClientObject)this).ObjectData.Properties["UserId"];
		}
	}

	internal void InitFromCreationInformation(UserCreationInformation creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["Email"] = creation.Email;
			((ClientObject)this).ObjectData.Properties["LoginName"] = creation.LoginName;
			((ClientObject)this).ObjectData.Properties["Title"] = creation.Title;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public User(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Alerts":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Alerts", (object)Alerts, reader);
			((ClientObject)Alerts).FromJson(reader);
			break;
		case "Email":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Email"] = reader.ReadString();
			break;
		case "Groups":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Groups", (object)Groups, reader);
			((ClientObject)Groups).FromJson(reader);
			break;
		case "IsEmailAuthenticationGuestUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsEmailAuthenticationGuestUser"] = reader.ReadBoolean();
			break;
		case "IsShareByEmailGuestUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsShareByEmailGuestUser"] = reader.ReadBoolean();
			break;
		case "IsSiteAdmin":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSiteAdmin"] = reader.ReadBoolean();
			break;
		case "UserId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UserId"] = reader.Read<UserIdInfo>();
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
