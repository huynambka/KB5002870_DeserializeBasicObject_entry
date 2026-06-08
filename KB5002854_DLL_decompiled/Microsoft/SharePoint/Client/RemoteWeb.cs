using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RemoteWeb", ServerTypeId = "{e31f488b-8615-4434-87a8-381b3af1ee3b}")]
public class RemoteWeb : ClientObject
{
	[Remote]
	public bool CanSendEmail
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanSendEmail");
			return (bool)((ClientObject)this).ObjectData.Properties["CanSendEmail"];
		}
	}

	[Remote]
	public bool ShareByEmailEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShareByEmailEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ShareByEmailEnabled"];
		}
	}

	[Remote]
	public bool ShareByLinkEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShareByLinkEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ShareByLinkEnabled"];
		}
	}

	[Remote]
	public Web Web
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Web web;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Web", out var value))
			{
				web = (Web)value;
			}
			else
			{
				web = new Web(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Web"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Web"] = web;
			}
			return web;
		}
	}

	public RemoteWeb(ClientRuntimeContext context, string requestUrl)
		: this(context, (ObjectPath)new ObjectPathConstructor(context, "{e31f488b-8615-4434-87a8-381b3af1ee3b}", new object[1] { requestUrl }))
	{
	}//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	//IL_001e: Expected O, but got Unknown


	[EditorBrowsable(EditorBrowsableState.Never)]
	public RemoteWeb(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "CanSendEmail":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanSendEmail"] = reader.ReadBoolean();
			break;
		case "ShareByEmailEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShareByEmailEnabled"] = reader.ReadBoolean();
			break;
		case "ShareByLinkEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShareByLinkEnabled"] = reader.ReadBoolean();
			break;
		case "Web":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Web", (object)Web, reader);
			((ClientObject)Web).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public File GetFileByServerRelativeUrl(string serverRelativeFileUrl)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileByServerRelativeUrl", new object[1] { serverRelativeFileUrl }));
	}

	[Remote]
	public File GetFileByServerRelativePath(ResourcePath serverRelatvieFilePath)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileByServerRelativePath", new object[1] { serverRelatvieFilePath }));
	}

	[Remote]
	public File GetFileByUrl(string fileUrl)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileByUrl", new object[1] { fileUrl }));
	}

	[Remote]
	public List GetListById(Guid listGuid)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetListById", new object[1] { listGuid }));
	}

	[Remote]
	public List GetListByServerRelativeUrl(string serverRelativeUrl)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetListByServerRelativeUrl", new object[1] { serverRelativeUrl }));
	}

	[Remote]
	public Folder GetFolderByServerRelativeUrl(string serverRelativeUrl)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && serverRelativeUrl == null)
		{
			throw ClientUtility.CreateArgumentNullException("serverRelativeUrl");
		}
		Dictionary<string, Folder> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetFolderByServerRelativeUrl", out var value))
		{
			dictionary = (Dictionary<string, Folder>)value;
		}
		else
		{
			dictionary = new Dictionary<string, Folder>(StringComparer.OrdinalIgnoreCase);
			((ClientObject)this).ObjectData.MethodReturnObjects["GetFolderByServerRelativeUrl"] = dictionary;
		}
		Folder value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(serverRelativeUrl, out value2))
		{
			return value2;
		}
		value2 = new Folder(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFolderByServerRelativeUrl", new object[1] { serverRelativeUrl }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[serverRelativeUrl] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public Group GetGroupById(int groupId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new Group(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetGroupById", new object[1] { groupId }));
	}
}
