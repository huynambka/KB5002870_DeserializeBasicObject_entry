using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeFolder", ServerTypeId = "{3b97573d-cee5-446a-853d-57ea0acf8aa4}")]
public sealed class ChangeFolder : Change
{
	[Remote]
	public Guid UniqueId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UniqueId");
			return (Guid)((ClientObject)this).ObjectData.Properties["UniqueId"];
		}
	}

	[Remote]
	public Guid WebId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebId");
			return (Guid)((ClientObject)this).ObjectData.Properties["WebId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ChangeFolder(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "UniqueId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UniqueId"] = reader.ReadGuid();
			break;
		case "WebId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebId"] = reader.ReadGuid();
			break;
		}
		return flag;
	}
}
