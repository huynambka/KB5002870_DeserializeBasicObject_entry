using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Attachment", ServerTypeId = "{abd102de-1731-4be2-ae7e-3515371cc5c7}")]
public sealed class Attachment : ClientObject
{
	[Remote]
	public string FileName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FileName");
			return (string)((ClientObject)this).ObjectData.Properties["FileName"];
		}
	}

	[Remote]
	public ResourcePath FileNameAsPath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FileNameAsPath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["FileNameAsPath"];
		}
	}

	[Remote]
	public ResourcePath ServerRelativePath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRelativePath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["ServerRelativePath"];
		}
	}

	[Remote]
	public string ServerRelativeUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRelativeUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Attachment(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "FileName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FileName"] = reader.ReadString();
			break;
		case "FileNameAsPath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FileNameAsPath"] = reader.Read<ResourcePath>();
			break;
		case "ServerRelativePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativePath"] = reader.Read<ResourcePath>();
			break;
		case "ServerRelativeUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}

	[Remote]
	public void RecycleObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RecycleObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
