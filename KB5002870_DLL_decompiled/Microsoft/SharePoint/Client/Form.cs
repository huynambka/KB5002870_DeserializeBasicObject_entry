using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Form", ServerTypeId = "{50aaca3c-fa54-47d2-b946-a2839ee956a9}")]
public class Form : ClientObject
{
	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public ResourcePath ResourcePath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ResourcePath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["ResourcePath"];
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

	[Remote]
	public PageType FormType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FormType");
			return (PageType)((ClientObject)this).ObjectData.Properties["FormType"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Form(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "ResourcePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ResourcePath"] = reader.Read<ResourcePath>();
			break;
		case "ServerRelativeUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"] = reader.ReadString();
			break;
		case "FormType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FormType"] = reader.ReadEnum<PageType>();
			break;
		}
		return flag;
	}
}
