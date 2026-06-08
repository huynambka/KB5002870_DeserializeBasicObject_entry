using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ThemeInfo", ServerTypeId = "{1e0a65dd-0c5f-4d2c-ab41-a74312709124}")]
public class ThemeInfo : ClientObject
{
	[Remote]
	public string AccessibleDescription
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AccessibleDescription");
			return (string)((ClientObject)this).ObjectData.Properties["AccessibleDescription"];
		}
	}

	[Remote]
	public string ThemeBackgroundImageUri
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ThemeBackgroundImageUri");
			return (string)((ClientObject)this).ObjectData.Properties["ThemeBackgroundImageUri"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ThemeInfo(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AccessibleDescription":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AccessibleDescription"] = reader.ReadString();
			break;
		case "ThemeBackgroundImageUri":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ThemeBackgroundImageUri"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public ClientResult<string> GetThemeShadeByName(string name)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetThemeShadeByName", new object[1] { name });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> GetThemeFontByName(string name, uint lcid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetThemeFontByName", new object[2] { name, lcid });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
