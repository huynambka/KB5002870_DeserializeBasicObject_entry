using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Packaging;

[ScriptType("Microsoft.SharePoint.Packaging.AppIconInfo", ServerTypeId = "{a6a203a3-6f7d-4430-b8eb-830d1fde4ae8}")]
public sealed class AppIconInfo : ClientObject
{
	[Remote]
	public byte[] Content
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Content");
			return (byte[])((ClientObject)this).ObjectData.Properties["Content"];
		}
	}

	[Remote]
	public string MimeType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MimeType");
			return (string)((ClientObject)this).ObjectData.Properties["MimeType"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppIconInfo(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Content":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Content"] = reader.ReadByteArray();
			break;
		case "MimeType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MimeType"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
