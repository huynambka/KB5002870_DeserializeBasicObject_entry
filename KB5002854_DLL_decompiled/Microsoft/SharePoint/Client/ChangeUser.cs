using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeUser", ServerTypeId = "{9bcb7adb-5a47-426e-886f-3ce841554cd9}")]
public sealed class ChangeUser : Change
{
	[Remote]
	public bool Activate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Activate");
			return (bool)((ClientObject)this).ObjectData.Properties["Activate"];
		}
	}

	[Remote]
	public int UserId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UserId");
			return (int)((ClientObject)this).ObjectData.Properties["UserId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ChangeUser(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Activate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Activate"] = reader.ReadBoolean();
			break;
		case "UserId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UserId"] = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
