using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeAlert", ServerTypeId = "{04f51ef5-013c-4e05-b23f-a9719e69a49a}")]
public sealed class ChangeAlert : Change
{
	[Remote]
	public Guid AlertId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AlertId");
			return (Guid)((ClientObject)this).ObjectData.Properties["AlertId"];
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
	public ChangeAlert(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AlertId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AlertId"] = reader.ReadGuid();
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
