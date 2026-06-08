using System.ComponentModel;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.FileHandlerWopiProperties", ServerTypeId = "{d5f6d0c5-4056-4951-b565-f3e558d37289}")]
public class FileHandlerWopiProperties : ClientObject
{
	[Remote]
	public string FileGetUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FileGetUrl");
			return (string)((ClientObject)this).ObjectData.Properties["FileGetUrl"];
		}
	}

	[Remote]
	public string FileId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FileId");
			return (string)((ClientObject)this).ObjectData.Properties["FileId"];
		}
	}

	[Remote]
	public string FilePutUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FilePutUrl");
			return (string)((ClientObject)this).ObjectData.Properties["FilePutUrl"];
		}
	}

	[Remote]
	public string ResourceId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ResourceId");
			return (string)((ClientObject)this).ObjectData.Properties["ResourceId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FileHandlerWopiProperties(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "FileGetUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FileGetUrl"] = reader.ReadString();
			break;
		case "FileId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FileId"] = reader.ReadString();
			break;
		case "FilePutUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FilePutUrl"] = reader.ReadString();
			break;
		case "ResourceId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ResourceId"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
