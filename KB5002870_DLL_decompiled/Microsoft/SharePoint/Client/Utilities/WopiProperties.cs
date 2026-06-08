using System.ComponentModel;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.WopiProperties", ServerTypeId = "{690c6ecd-195f-4ed8-b282-04dfda883845}")]
public class WopiProperties : ClientObject
{
	[Remote]
	public string AccessToken
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AccessToken");
			return (string)((ClientObject)this).ObjectData.Properties["AccessToken"];
		}
	}

	[Remote]
	public long AccessTokenTtl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AccessTokenTtl");
			return (long)((ClientObject)this).ObjectData.Properties["AccessTokenTtl"];
		}
	}

	[Remote]
	public string AppIconUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppIconUrl");
			return (string)((ClientObject)this).ObjectData.Properties["AppIconUrl"];
		}
	}

	[Remote]
	public string ErrorMessageToDisplay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ErrorMessageToDisplay");
			return (string)((ClientObject)this).ObjectData.Properties["ErrorMessageToDisplay"];
		}
	}

	[Remote]
	public string RedirectUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RedirectUrl");
			return (string)((ClientObject)this).ObjectData.Properties["RedirectUrl"];
		}
	}

	[Remote]
	public string WebApplicationUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebApplicationUrl");
			return (string)((ClientObject)this).ObjectData.Properties["WebApplicationUrl"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WopiProperties(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AccessToken":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AccessToken"] = reader.ReadString();
			break;
		case "AccessTokenTtl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AccessTokenTtl"] = reader.ReadInt64();
			break;
		case "AppIconUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppIconUrl"] = reader.ReadString();
			break;
		case "ErrorMessageToDisplay":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ErrorMessageToDisplay"] = reader.ReadString();
			break;
		case "RedirectUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RedirectUrl"] = reader.ReadString();
			break;
		case "WebApplicationUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebApplicationUrl"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
