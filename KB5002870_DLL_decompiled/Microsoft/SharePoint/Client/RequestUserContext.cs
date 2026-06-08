using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RequestUserContext", ServerTypeId = "{56e4c4bc-9c90-400c-8efd-940e74794e3a}")]
public class RequestUserContext : ClientObject
{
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
	public RequestUserContext(ClientRuntimeContext context, ObjectPath objectPath)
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
		string text;
		if ((text = peekedName) != null && text == "User")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("User", (object)User, reader);
			((ClientObject)User).FromJson(reader);
		}
		return flag;
	}

	[Remote]
	public static RequestUserContext GetCurrent(ClientRuntimeContext Context)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		object value = null;
		if (!Context.StaticObjects.TryGetValue("Microsoft$SharePoint$SPRequestUserContext$Current", out value))
		{
			value = new RequestUserContext(Context, (ObjectPath)new ObjectPathStaticProperty(Context, "{56e4c4bc-9c90-400c-8efd-940e74794e3a}", "Current"));
			Context.StaticObjects["Microsoft$SharePoint$SPRequestUserContext$Current"] = value;
		}
		return (RequestUserContext)value;
	}
}
