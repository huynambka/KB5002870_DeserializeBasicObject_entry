using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeField", ServerTypeId = "{8d687151-6601-4ad0-9e94-91448e3e2749}")]
public sealed class ChangeField : Change
{
	[Remote]
	public Guid FieldId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FieldId");
			return (Guid)((ClientObject)this).ObjectData.Properties["FieldId"];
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
	public ChangeField(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "FieldId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FieldId"] = reader.ReadGuid();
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
