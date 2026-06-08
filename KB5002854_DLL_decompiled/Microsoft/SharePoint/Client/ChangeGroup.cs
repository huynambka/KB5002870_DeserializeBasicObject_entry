using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeGroup", ServerTypeId = "{8c377687-4e62-4ddb-b244-20a832de16dd}")]
public sealed class ChangeGroup : Change
{
	[Remote]
	public int GroupId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GroupId");
			return (int)((ClientObject)this).ObjectData.Properties["GroupId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ChangeGroup(ClientRuntimeContext context, ObjectPath objectPath)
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
		string text;
		if ((text = peekedName) != null && text == "GroupId")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GroupId"] = reader.ReadInt32();
		}
		return flag;
	}
}
