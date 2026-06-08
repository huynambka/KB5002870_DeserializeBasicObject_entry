using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.MountPointInfo", ServerTypeId = "{30bc42fc-5aeb-4221-9bf1-6181619b9aa0}")]
public sealed class MountPointInfo : ClientObject
{
	[Remote]
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
	}

	[Remote]
	public string RedirectUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RedirectUrl");
			return (string)((ClientObject)this).ObjectData.Properties["RedirectUrl"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public MountPointInfo(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "RedirectUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RedirectUrl"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
