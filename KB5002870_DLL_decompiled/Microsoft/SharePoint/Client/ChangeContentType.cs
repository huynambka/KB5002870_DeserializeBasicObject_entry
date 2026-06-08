using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeContentType", ServerTypeId = "{b50ef7a3-7f78-4afc-91ef-616591de9e4d}")]
public sealed class ChangeContentType : Change
{
	[Remote]
	public ContentTypeId ContentTypeId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContentTypeId");
			return (ContentTypeId)((ClientObject)this).ObjectData.Properties["ContentTypeId"];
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
	public ChangeContentType(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ContentTypeId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContentTypeId"] = reader.Read<ContentTypeId>();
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
