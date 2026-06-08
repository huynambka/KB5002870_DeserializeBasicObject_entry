using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeView", ServerTypeId = "{865f3490-f526-4452-88e2-6e33357bae50}")]
public sealed class ChangeView : Change
{
	[Remote]
	public Guid ViewId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ViewId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ViewId"];
		}
	}

	[Remote]
	public Guid ListId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ListId"];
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
	public ChangeView(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ViewId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ViewId"] = reader.ReadGuid();
			break;
		case "ListId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListId"] = reader.ReadGuid();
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
