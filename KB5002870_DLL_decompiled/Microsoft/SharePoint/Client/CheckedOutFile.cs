using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CheckedOutFile", ServerTypeId = "{f1ab6895-066d-4b51-86bc-afdda92e5a8c}")]
public sealed class CheckedOutFile : ClientObject
{
	[Remote]
	public User CheckedOutBy
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CheckedOutBy", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CheckedOutBy"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CheckedOutBy"] = user;
			}
			return user;
		}
	}

	[Remote]
	public int CheckedOutById
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CheckedOutById");
			return (int)((ClientObject)this).ObjectData.Properties["CheckedOutById"];
		}
	}

	[Remote]
	public ResourcePath ServerRelativePath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRelativePath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["ServerRelativePath"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public CheckedOutFile(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "CheckedOutBy":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CheckedOutBy", (object)CheckedOutBy, reader);
			((ClientObject)CheckedOutBy).FromJson(reader);
			break;
		case "CheckedOutById":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CheckedOutById"] = reader.ReadInt32();
			break;
		case "ServerRelativePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativePath"] = reader.Read<ResourcePath>();
			break;
		}
		return flag;
	}

	[Remote]
	public void TakeOverCheckOut()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "TakeOverCheckOut", (object[])null);
		context.AddQuery(val);
	}
}
