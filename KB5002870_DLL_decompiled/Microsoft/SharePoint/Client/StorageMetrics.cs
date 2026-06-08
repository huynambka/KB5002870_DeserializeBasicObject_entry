using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.StorageMetrics", ServerTypeId = "{33c58b88-4af3-4ef1-a310-6ba3ef255058}")]
public class StorageMetrics : ClientObject
{
	[Remote]
	public DateTime LastModified
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastModified");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastModified"];
		}
	}

	[Remote]
	public long TotalFileCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalFileCount");
			return (long)((ClientObject)this).ObjectData.Properties["TotalFileCount"];
		}
	}

	[Remote]
	public long TotalFileStreamSize
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalFileStreamSize");
			return (long)((ClientObject)this).ObjectData.Properties["TotalFileStreamSize"];
		}
	}

	[Remote]
	public long TotalSize
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TotalSize");
			return (long)((ClientObject)this).ObjectData.Properties["TotalSize"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public StorageMetrics(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "LastModified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastModified"] = reader.ReadDateTime();
			break;
		case "TotalFileCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalFileCount"] = reader.ReadInt64();
			break;
		case "TotalFileStreamSize":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalFileStreamSize"] = reader.ReadInt64();
			break;
		case "TotalSize":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TotalSize"] = reader.ReadInt64();
			break;
		}
		return flag;
	}
}
